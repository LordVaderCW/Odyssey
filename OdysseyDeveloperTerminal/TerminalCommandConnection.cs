// Odyssey SDK: TerminalCommandConnection.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only

using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Pipes;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using System.Collections.Generic;

namespace OdysseyDeveloperTerminal
{
    /// <summary>
    /// Connects local clients to an interactive terminal's existing SDK session.
    /// Frames are a little-endian Int32 byte length followed by UTF-8 JSON.
    /// Commands and their output remain visible in the owning console.
    /// </summary>
    internal sealed class TerminalCommandConnection : IDisposable
    {
        private const int MaximumCommand = 32768;
        private const int MaximumFrame = 262144;
        private const int TransportTimeout = 10000;
        private readonly TerminalShell shell;
        private readonly object commandGate;
        private readonly InteractivePrompt prompt;
        private readonly object pipeGate = new object();
        private NamedPipeServerStream activePipe;
        private Thread worker;
        private volatile bool stopping;

        internal TerminalCommandConnection(TerminalShell shell, object commandGate, InteractivePrompt prompt)
        {
            this.shell = shell;
            this.commandGate = commandGate;
            this.prompt = prompt;
        }

        private static string Prefix
        {
            get { return "Odyssey.Terminal." + WindowsIdentity.GetCurrent().User.Value + "."; }
        }

        private static string PipeName(int processId)
        {
            return Prefix + processId.ToString(CultureInfo.InvariantCulture);
        }

        private NamedPipeServerStream CreatePipe()
        {
            var security = new PipeSecurity();
            security.SetAccessRuleProtection(true, false);
            security.AddAccessRule(new PipeAccessRule(new SecurityIdentifier(WellKnownSidType.NetworkSid, null),
                PipeAccessRights.FullControl, AccessControlType.Deny));
            security.AddAccessRule(new PipeAccessRule(WindowsIdentity.GetCurrent().User,
                PipeAccessRights.FullControl, AccessControlType.Allow));
            return new NamedPipeServerStream(PipeName(Process.GetCurrentProcess().Id), PipeDirection.InOut, 1,
                PipeTransmissionMode.Byte, PipeOptions.Asynchronous, 4096, 4096, security);
        }

        internal void Start()
        {
            // Create synchronously so failure is reported before the host advertises readiness.
            activePipe = CreatePipe();
            worker = new Thread(Serve) { IsBackground = true, Name = "Odyssey command connection" };
            worker.Start();
            TerminalOutput.Success("Local command connection ready. PID: " + Process.GetCurrentProcess().Id);
            TerminalOutput.Note("--connect <PID> <command> shares this session; --connections lists live endpoints.");
        }

        private void Serve()
        {
            while (!stopping)
            {
                NamedPipeServerStream pipe;
                lock (pipeGate) pipe = activePipe;
                try
                {
                    pipe.WaitForConnection();
                    string request = ReadFrame(pipe, TransportTimeout);
                    var json = new JavaScriptSerializer { MaxJsonLength = MaximumFrame };
                    var values = json.DeserializeObject(request) as Dictionary<string, object>;
                    object commandValue;
                    if (values == null || values.Count != 1 || !values.TryGetValue("command", out commandValue) ||
                        !(commandValue is string) || String.IsNullOrWhiteSpace((string)commandValue) ||
                        ((string)commandValue).Length > MaximumCommand)
                        throw new ArgumentException("Expected one nonempty command string, at most 32768 characters.");
                    Execute(pipe, (string)commandValue);
                }
                catch (Exception error)
                {
                    if (!stopping)
                    {
                        // Bad requests and abandoned clients must not terminate the interactive host.
                        var sink = new FrameSink(pipe);
                        sink.Send(new { type = "stderr", text = "Connection rejected: " + error.Message + Environment.NewLine });
                        sink.Send(new { type = "complete", exitCode = 2 });
                    }
                }
                finally { pipe.Dispose(); }
                lock (pipeGate)
                {
                    if (stopping) break;
                    try { activePipe = CreatePipe(); }
                    catch (Exception error)
                    {
                        stopping = true;
                        Console.Error.WriteLine("Command connection stopped: " + error.Message);
                    }
                }
            }
        }

        private void Execute(Stream pipe, string command)
        {
            lock (commandGate)
            {
                if (stopping || shell.ExitRequested) return;
                var sink = new FrameSink(pipe);
                TextWriter previousOutput = Console.Out, previousError = Console.Error;
                TextReader previousInput = Console.In;
                var output = new StreamingWriter(previousOutput, sink, "stdout");
                var errors = new StreamingWriter(previousError, sink, "stderr");
                int code = 1;
                try
                {
                    prompt.BeginConnection(command);
                    Console.SetOut(output);
                    Console.SetError(errors);
                    Console.SetIn(TextReader.Null);
                    shell.ConnectionCommand = true;
                    using (new TerminalOutput.ConnectionOutputScope(previousOutput, previousError))
                        code = shell.ExecuteLine(command);
                }
                catch (Exception error) { errors.WriteLine(error.Message); }
                finally
                {
                    shell.ConnectionCommand = false;
                    Console.SetOut(previousOutput);
                    Console.SetError(previousError);
                    Console.SetIn(previousInput);
                }
                sink.Send(new { type = "complete", exitCode = code });
                prompt.EndConnection();
            }
        }

        internal static int ListConnections()
        {
            string prefix = Prefix;
            foreach (string path in Directory.GetFiles(@"\\.\pipe\"))
            {
                string name = Path.GetFileName(path);
                if (name.StartsWith(prefix, StringComparison.Ordinal))
                    Console.WriteLine(name.Substring(prefix.Length));
            }
            return 0;
        }

        internal static int RunClient(string[] args)
        {
            int processId;
            if (args.Length != 3 || !Int32.TryParse(args[1], out processId) || processId <= 0 ||
                String.IsNullOrWhiteSpace(args[2]) || args[2].Length > MaximumCommand)
                throw new ArgumentException("Usage: --connect <PID> \"command\" (maximum 32768 characters).");
            bool submitted = false;
            try
            {
                using (var pipe = new NamedPipeClientStream(".", PipeName(processId), PipeDirection.InOut,
                    PipeOptions.Asynchronous, TokenImpersonationLevel.Identification))
                {
                    pipe.Connect(3000);
                    var json = new JavaScriptSerializer { MaxJsonLength = MaximumFrame };
                    // Once transmission starts, a failed response cannot establish whether execution occurred.
                    submitted = true;
                    WriteFrame(pipe, json.Serialize(new { command = args[2] }));
                    while (true)
                    {
                        var frame = json.DeserializeObject(ReadFrame(pipe, Timeout.Infinite)) as Dictionary<string, object>;
                        if (frame == null || !frame.ContainsKey("type")) throw new IOException("Invalid response frame.");
                        string type = Convert.ToString(frame["type"], CultureInfo.InvariantCulture);
                        if (type == "complete") return Convert.ToInt32(frame["exitCode"], CultureInfo.InvariantCulture);
                        if (type != "stdout" && type != "stderr") throw new IOException("Unknown response type.");
                        TextWriter destination = type == "stdout" ? Console.Out : Console.Error;
                        destination.Write((string)frame["text"]);
                        destination.Flush();
                    }
                }
            }
            catch (Exception error)
            {
                Console.Error.WriteLine("Connection failed: " + error.Message);
                Console.Error.WriteLine(submitted
                    ? "Command outcome is unknown. Inspect the host/state before retrying a mutating command."
                    : "No command was sent. The target must be a running terminal with a command connection.");
                return 1;
            }
        }

        private static string ReadFrame(Stream stream, int timeout)
        {
            var elapsed = Stopwatch.StartNew();
            var header = new byte[4];
            ReadExact(stream, header, elapsed, timeout);
            int length = BitConverter.ToInt32(header, 0);
            if (length < 1 || length > MaximumFrame) throw new InvalidDataException("Invalid frame length.");
            var bytes = new byte[length];
            ReadExact(stream, bytes, elapsed, timeout);
            return new UTF8Encoding(false, true).GetString(bytes);
        }

        private static void ReadExact(Stream stream, byte[] bytes, Stopwatch elapsed, int timeout)
        {
            int offset = 0;
            while (offset < bytes.Length)
            {
                int remaining = timeout == Timeout.Infinite ? Timeout.Infinite :
                    Math.Max(0, timeout - (int)Math.Min(Int32.MaxValue, elapsed.ElapsedMilliseconds));
                IAsyncResult read = stream.BeginRead(bytes, offset, bytes.Length - offset, null, null);
                using (WaitHandle ready = read.AsyncWaitHandle)
                {
                    if (!ready.WaitOne(remaining))
                    {
                        stream.Dispose();
                        throw new IOException("Timed out receiving request.");
                    }
                    int count = stream.EndRead(read);
                    if (count == 0) throw new EndOfStreamException("Connection closed before completion.");
                    offset += count;
                }
            }
        }

        private static void WriteFrame(Stream stream, string text)
        {
            byte[] data = Encoding.UTF8.GetBytes(text);
            if (data.Length > MaximumFrame) throw new InvalidDataException("Response frame is too large.");
            var frame = new byte[data.Length + 4];
            Buffer.BlockCopy(BitConverter.GetBytes(data.Length), 0, frame, 0, 4);
            Buffer.BlockCopy(data, 0, frame, 4, data.Length);
            IAsyncResult write = stream.BeginWrite(frame, 0, frame.Length, null, null);
            using (WaitHandle ready = write.AsyncWaitHandle)
            {
                if (!ready.WaitOne(TransportTimeout))
                {
                    stream.Dispose();
                    throw new IOException("Timed out sending output.");
                }
                stream.EndWrite(write);
            }
        }

        public void Dispose()
        {
            stopping = true;
            lock (pipeGate) if (activePipe != null) activePipe.Dispose();
            // Let an already running SDK command finish before its session is disposed.
            if (worker != null) worker.Join();
        }

        private sealed class FrameSink
        {
            private readonly Stream pipe;
            private readonly object sync = new object();
            private bool disconnected;
            internal FrameSink(Stream pipe) { this.pipe = pipe; }
            internal void Send(object frame)
            {
                lock (sync)
                {
                    if (disconnected) return;
                    try { WriteFrame(pipe, new JavaScriptSerializer().Serialize(frame)); }
                    catch (IOException) { disconnected = true; }
                    catch (ObjectDisposedException) { disconnected = true; }
                    // A lost client stops streaming, not the SDK operation already in progress.
                }
            }
        }

        private sealed class StreamingWriter : TextWriter
        {
            private readonly TextWriter local;
            private readonly FrameSink sink;
            private readonly string kind;
            internal StreamingWriter(TextWriter local, FrameSink sink, string kind)
            { this.local = local; this.sink = sink; this.kind = kind; }
            public override Encoding Encoding { get { return Encoding.UTF8; } }
            public override void Write(char value) { Write(value.ToString()); }
            public override void Write(char[] value, int index, int count) { Write(new string(value, index, count)); }
            public override void Write(string value)
            {
                if (value == null) return;
                local.Write(value);
                local.Flush();
                for (int offset = 0; offset < value.Length; )
                {
                    int count = Math.Min(4096, value.Length - offset);
                    if (offset + count < value.Length && Char.IsHighSurrogate(value[offset + count - 1]) &&
                        Char.IsLowSurrogate(value[offset + count])) count--;
                    sink.Send(new { type = kind, text = value.Substring(offset, count) });
                    offset += count;
                }
            }
        }
    }
}

// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Pipes;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;

namespace Odyssey.Classes.Global.Application
{
    /// <summary>Reports transport failure separately from a command's returned exit code.</summary>
    public sealed class TerminalConnectionException : IOException
    {
        /// <summary>True when transmission started, so execution may have occurred. Do not automatically retry writes.</summary>
        public bool OutcomeUnknown { get; private set; }
        internal TerminalConnectionException(bool sent, Exception cause)
            : base(sent ? "The connection ended before a command result was received. The command may still be running; check its outcome before retrying. " + cause.Message
                : "No command was sent. Check that the terminal is running with its command connection enabled. " + cause.Message, cause)
        { OutcomeUnknown = sent; }
    }

    /// <summary>Streams commands to an existing current-user Odyssey terminal, without console or UI dependencies.</summary>
    public static class TerminalCommandClient
    {
        private const int MaximumFrame = 262144;

        /// <summary>Lists currently advertised current-user terminal PIDs without connecting or executing commands. A listed process may exit before use.</summary>
        public static int[] ListConnections()
        {
            string prefix = "Odyssey.Terminal." + WindowsIdentity.GetCurrent().User.Value + ".";
            var ids = new SortedSet<int>();
            foreach (string path in Directory.EnumerateFiles(@"\\.\pipe\")) {
                string name = Path.GetFileName(path); int id;
                if (name.StartsWith(prefix,StringComparison.Ordinal) && Int32.TryParse(name.Substring(prefix.Length),NumberStyles.None,CultureInfo.InvariantCulture,out id) && id > 0) ids.Add(id);
            }
            var result = new int[ids.Count]; ids.CopyTo(result); return result;
        }

        /// <summary>Executes one command, streaming stdout/stderr to the callback; returns the terminal exit code.</summary>
        /// <remarks>Blocking: UI hosts should call this on a worker. Cancellation disconnects the client; it does not stop a submitted command. No commands are retried.</remarks>
        public static int Execute(int processId, string command, Action<string, bool> output, CancellationToken cancellation)
        {
            if (processId <= 0) throw new ArgumentOutOfRangeException("processId");
            if (String.IsNullOrWhiteSpace(command) || command.Length > 32768) throw new ArgumentException("Enter a command of at most 32768 characters.", "command");
            cancellation.ThrowIfCancellationRequested();
            bool sent = false;
            try
            {
                string name = "Odyssey.Terminal." + WindowsIdentity.GetCurrent().User.Value + "." + processId.ToString(CultureInfo.InvariantCulture);
                using (var pipe = new NamedPipeClientStream(".", name, PipeDirection.InOut, PipeOptions.Asynchronous, TokenImpersonationLevel.Identification))
                using (cancellation.Register(delegate { pipe.Dispose(); }))
                {
                    pipe.Connect(3000);
                    var json = new JavaScriptSerializer { MaxJsonLength = MaximumFrame };
                    byte[] data = Encoding.UTF8.GetBytes(json.Serialize(new { command = command }));
                    if (data.Length > MaximumFrame) throw new ArgumentException("Encoded command exceeds the connection frame limit.");
                    cancellation.ThrowIfCancellationRequested();
                    sent = true;
                    byte[] length = BitConverter.GetBytes(data.Length);
                    pipe.Write(length, 0, length.Length); pipe.Write(data, 0, data.Length); pipe.Flush();
                    while (true)
                    {
                        int count = BitConverter.ToInt32(Read(pipe, 4), 0);
                        if (count < 1 || count > MaximumFrame) throw new InvalidDataException("Invalid terminal response length.");
                        var frame = json.DeserializeObject(Encoding.UTF8.GetString(Read(pipe, count))) as Dictionary<string, object>;
                        object kind;
                        if (frame == null || !frame.TryGetValue("type", out kind)) throw new InvalidDataException("Invalid terminal response.");
                        if (Equals(kind, "complete"))
                        {
                            object code;
                            if (!frame.TryGetValue("exitCode", out code) || !(code is int))
                                throw new InvalidDataException("Terminal response did not contain an integer exit code.");
                            return (int)code;
                        }
                        if (!Equals(kind, "stdout") && !Equals(kind, "stderr")) throw new InvalidDataException("Unknown terminal response type.");
                        object value;
                        if (!frame.TryGetValue("text", out value) || !(value is string))
                            throw new InvalidDataException("Terminal response did not contain output text.");
                        if (output != null) output((string)value, Equals(kind, "stderr"));
                    }
                }
            }
            catch (Exception error)
            {
                if (!sent) cancellation.ThrowIfCancellationRequested();
                throw new TerminalConnectionException(sent, error);
            }
        }

        private static byte[] Read(Stream stream, int count)
        {
            var buffer = new byte[count];
            int position = 0;
            while (position < count)
            {
                int read = stream.Read(buffer, position, count - position);
                if (read == 0) throw new EndOfStreamException("Terminal disconnected.");
                position += read;
            }
            return buffer;
        }
    }
}

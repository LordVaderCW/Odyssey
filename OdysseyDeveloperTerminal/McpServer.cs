// Odyssey SDK: McpServer.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;

namespace OdysseyDeveloperTerminal
{
    // MCP stdio host. stdout belongs exclusively to JSON-RPC; the ordinary
    // terminal and SDK share the same command handlers and persistent session.
    /// <summary>Provides mcp server functionality in the OdysseyDeveloperTerminal namespace.</summary>
    internal sealed class McpServer : IDisposable
    {
        /// <summary>Stores the maximum request.</summary>
        private const int MaximumRequest = 1024 * 1024;
        /// <summary>Stores the maximum output.</summary>
        private const int MaximumOutput = 65536;
        /// <summary>Stores the json.</summary>
        private readonly JavaScriptSerializer json = new JavaScriptSerializer {
            MaxJsonLength = 4 * MaximumRequest, RecursionLimit = 64 };
        /// <summary>Stores the shell.</summary>
        private TerminalShell shell = new TerminalShell(false);
        /// <summary>Stores the initialized.</summary>
        private bool initialized;
        /// <summary>Stores the ready.</summary>
        private bool ready;

        /// <summary>Runs the current object.</summary>
        /// <returns>The resulting <c>int</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        internal static int Run()
        {
            TextWriter previousOutput = Console.Out, previousError = Console.Error;
            TextReader previousInput = Console.In;
            var utf8 = new UTF8Encoding(false);
            using (var input = new StreamReader(Console.OpenStandardInput(), utf8))
            using (var output = new StreamWriter(Console.OpenStandardOutput(), utf8) { AutoFlush = true })
            using (var errors = new StreamWriter(Console.OpenStandardError(), utf8) { AutoFlush = true })
            {
                Console.SetOut(errors);
                Console.SetError(errors);
                // A demo calling Console.ReadLine must not consume protocol messages.
                Console.SetIn(TextReader.Null);
                try
                {
                    using (var server = new McpServer()) server.Serve(input, output);
                    return 0;
                }
                catch (Exception error) { errors.WriteLine("MCP server stopped: " + error.Message); return 1; }
                finally
                {
                    Console.SetOut(previousOutput); Console.SetError(previousError); Console.SetIn(previousInput);
                }
            }
        }

        /// <summary>Performs the serve operation.</summary>
        /// <param name="input">The input value.</param>
        /// <param name="output">The output value.</param>
        private void Serve(TextReader input, TextWriter output)
        {
            while (true)
            {
                bool oversized;
                string line = ReadMessage(input, out oversized);
                if (line == null) return;
                object response;
                if (oversized) response = Failure(null, -32600, "Request exceeds the 1 MiB character limit.");
                else
                {
                    object message;
                    try { message = json.DeserializeObject(line); }
                    catch (Exception error)
                    {
                        if (!(error is ArgumentException) && !(error is InvalidOperationException)) throw;
                        output.WriteLine(json.Serialize(Failure(null, -32700, "Invalid JSON.")));
                        continue;
                    }
                    response = Handle(message);
                }
                if (response != null) output.WriteLine(json.Serialize(response));
            }
        }

        /// <summary>Reads message.</summary>
        /// <param name="reader">The reader value.</param>
        /// <param name="oversized">Receives oversized when the operation returns; inspect the result before using this value.</param>
        /// <returns>The value of <c>c == -1 &amp;&amp; buffer.Length == 0 ? null : buffer.ToString()</c>.</returns>
        private static string ReadMessage(TextReader reader, out bool oversized)
        {
            var buffer = new StringBuilder();
            oversized = false;
            int c;
            while ((c = reader.Read()) != -1 && c != '\n')
            {
                if (buffer.Length < MaximumRequest) buffer.Append((char)c);
                else oversized = true; // Drain this line so the next request can recover.
            }
            return c == -1 && buffer.Length == 0 ? null : buffer.ToString();
        }

        /// <summary>Handles the current object.</summary>
        /// <param name="message">The message value.</param>
        /// <returns>The resulting <c>object</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="RpcException">An explicit check fails: Parameters must be an object.; This connection is already initialized.; Initialization requires capabilities and clientInfo objects..</exception>
        private object Handle(object message)
        {
            var request = message as Dictionary<string, object>;
            if (request == null) return Failure(null, -32600, "Expected a JSON-RPC request object.");
            object id;
            bool hasId = request.TryGetValue("id", out id);
            object version, methodValue;
            if (!request.TryGetValue("jsonrpc", out version) || !Object.Equals(version, "2.0") ||
                !request.TryGetValue("method", out methodValue) || !(methodValue is string) ||
                (hasId && !(id is string) && !(id is int) && !(id is long)))
                return Failure(null, -32600, "Invalid JSON-RPC request.");
            string method = (string)methodValue;
            if (!hasId)
            {
                if (method == "notifications/initialized" && initialized) ready = true;
                return null; // Notifications never receive responses or execute tools.
            }
            try
            {
                object rawParameters;
                var parameters = request.TryGetValue("params", out rawParameters)
                    ? rawParameters as Dictionary<string, object> : new Dictionary<string, object>();
                if (parameters == null) throw new RpcException(-32602, "Parameters must be an object.");
                object result;
                if (method == "ping") result = new { };
                else if (method == "initialize")
                {
                    if (initialized) throw new RpcException(-32600, "This connection is already initialized.");
                    string requested = RequiredString(parameters, "protocolVersion");
                    object capabilities, clientInfo;
                    if (!parameters.TryGetValue("capabilities", out capabilities) || !(capabilities is Dictionary<string, object>) ||
                        !parameters.TryGetValue("clientInfo", out clientInfo) || !(clientInfo is Dictionary<string, object>))
                        throw new RpcException(-32602, "Initialization requires capabilities and clientInfo objects.");
                    RequiredString((Dictionary<string, object>)clientInfo, "name");
                    RequiredString((Dictionary<string, object>)clientInfo, "version");
                    initialized = true;
                    result = new {
                        protocolVersion = requested == "2025-06-18" ? requested : "2025-11-25",
                        capabilities = new { tools = new { listChanged = false } },
                        serverInfo = new { name = "odyssey-terminal", version = "1.0.0" },
                        instructions = "Use terminal_help to discover commands. terminal_execute shares one SDK session. " +
                            "Configure games with game set 1 or 2 and an absolute directory. Exports create new files. " +
                            "C# scripts and plugins have normal local file and process access. Close stdin to stop the server."
                    };
                }
                else
                {
                    if (!ready) throw new RpcException(-32002, "Initialize the connection and send notifications/initialized first.");
                    if (method == "tools/list")
                    {
                        if (parameters.ContainsKey("cursor")) throw new RpcException(-32602, "This server returns all tools in one page; omit cursor.");
                        result = new { tools = Tools() };
                    }
                    else if (method == "tools/call") result = Call(parameters);
                    else throw new RpcException(-32601, "Method not found: " + method);
                }
                return new { jsonrpc = "2.0", id = id, result = result };
            }
            catch (RpcException error) { return Failure(id, error.Code, error.Message); }
            catch (Exception error) { return Failure(id, -32603, "Server error: " + error.Message); }
        }

        /// <summary>Performs the tools operation.</summary>
        /// <returns>The resulting <c>object[]</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private object[] Tools()
        {
            return new[] {
                Tool("terminal_help", "Show terminal command help.", "topic", false, true),
                Tool("terminal_execute", "Run one Odyssey terminal command in the persistent session. Supports game data, editors, " +
                    "exports, demos, SDK C# scripts and plugins. Scripts/plugins can modify files or run programs. " +
                    "Use absolute paths. exit, quit, clear and cls are unavailable over MCP.", "command", true, false),
                Tool("terminal_reset", "Dispose the current session and start a fresh one. Unsaved in-memory edits and game paths are discarded.", null, false, false)
            };
        }

        /// <summary>Performs the tool operation.</summary>
        /// <param name="name">The name value.</param>
        /// <param name="description">The description value.</param>
        /// <param name="argument">The argument value.</param>
        /// <param name="required">The required value.</param>
        /// <param name="readOnly">The read only value.</param>
        /// <returns>The resulting <c>object</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        private static object Tool(string name, string description, string argument, bool required, bool readOnly)
        {
            var properties = new Dictionary<string, object>();
            if (argument != null) properties.Add(argument, new { type = "string", maxLength = 32768 });
            return new {
                name = name, description = description,
                inputSchema = new { type = "object", properties = properties,
                    required = required ? new[] { argument } : new string[0], additionalProperties = false },
                outputSchema = new { type = "object", properties = new {
                    exitCode = new { type = "integer" }, stdout = new { type = "string" },
                    stderr = new { type = "string" }, truncated = new { type = "boolean" } },
                    required = new[] { "exitCode", "stdout", "stderr", "truncated" }, additionalProperties = false },
                annotations = new { readOnlyHint = readOnly, destructiveHint = !readOnly,
                    idempotentHint = readOnly, openWorldHint = name == "terminal_execute" }
            };
        }

        /// <summary>Performs the call operation.</summary>
        /// <param name="parameters">The parameters value.</param>
        /// <returns>The resulting <c>object</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        /// <exception cref="RpcException">An explicit check fails: Tool arguments must be an object.; Unexpected tool argument.; Tool input exceeds 32768 characters..</exception>
        private object Call(Dictionary<string, object> parameters)
        {
            string name = RequiredString(parameters, "name");
            object raw;
            var arguments = parameters.TryGetValue("arguments", out raw)
                ? raw as Dictionary<string, object> : new Dictionary<string, object>();
            if (arguments == null) throw new RpcException(-32602, "Tool arguments must be an object.");
            string allowed;
            switch (name)
            {
                case "terminal_help": allowed = "topic"; break;
                case "terminal_execute": allowed = "command"; break;
                case "terminal_reset": allowed = null; break;
                default: throw new RpcException(-32602, "Unknown tool: " + name);
            }
            if (arguments.Keys.Any(key => key != allowed)) throw new RpcException(-32602, "Unexpected tool argument.");
            string value = "";
            if (allowed != null && arguments.ContainsKey(allowed)) value = RequiredString(arguments, allowed);
            if (value.Length > 32768) throw new RpcException(-32602, "Tool input exceeds 32768 characters.");
            if (name == "terminal_execute" && String.IsNullOrWhiteSpace(value))
                throw new RpcException(-32602, "A nonempty command is required.");

            var stdout = new BoundedWriter(MaximumOutput);
            var stderr = new BoundedWriter(MaximumOutput);
            TextWriter previousOutput = Console.Out, previousError = Console.Error;
            int code;
            try
            {
                Console.SetOut(stdout); Console.SetError(stderr);
                if (name == "terminal_reset")
                {
                    // Construct before replacing so failed initialization keeps the old session.
                    var replacement = new TerminalShell(false);
                    shell.Dispose(); shell = replacement;
                    TerminalOutput.Success("Session reset. Game paths and loaded documents have been cleared.");
                    code = 0;
                }
                else if (name == "terminal_help")
                    code = shell.Execute(value.Length == 0 ? new[] { "help" } : new[] { "help", value });
                else code = shell.ExecuteLine(value);
            }
            catch (Exception error) { stderr.WriteLine(error.Message); code = 1; }
            finally { Console.SetOut(previousOutput); Console.SetError(previousError); }
            string normal = stdout.ToString(), errors = stderr.ToString();
            bool truncated = stdout.Truncated || stderr.Truncated;
            string text = normal + (errors.Length == 0 ? "" : "\nErrors:\n" + errors);
            if (text.Length == 0) text = "Command completed.";
            if (truncated) text += "\nOutput was truncated. Use a filter or a smaller result limit.";
            return new {
                content = new[] { new { type = "text", text = text } },
                structuredContent = new { exitCode = code, stdout = normal, stderr = errors, truncated = truncated },
                isError = code != 0
            };
        }

        /// <summary>Performs the required string operation.</summary>
        /// <param name="values">The values value.</param>
        /// <param name="name">The name value.</param>
        /// <returns>The value of <c>(string)value</c>.</returns>
        /// <exception cref="RpcException">An explicit validation or operation check in this member fails.</exception>
        private static string RequiredString(Dictionary<string, object> values, string name)
        {
            object value;
            if (!values.TryGetValue(name, out value) || !(value is string))
                throw new RpcException(-32602, "Expected a string for " + name + ".");
            return (string)value;
        }

        /// <summary>Performs the failure operation.</summary>
        /// <param name="id">The id value.</param>
        /// <param name="code">The code value.</param>
        /// <param name="message">The message value.</param>
        /// <returns>The value of <c>new { jsonrpc = &quot;2.0&quot;, id = id, error = new { code = code, message = message } }</c>.</returns>
        private static object Failure(object id, int code, string message)
        { return new { jsonrpc = "2.0", id = id, error = new { code = code, message = message } }; }
        /// <summary>Releases this object's resources and updates its disposed state.</summary>
        public void Dispose() { shell.Dispose(); }

        /// <summary>Provides rpc exception functionality in the OdysseyDeveloperTerminal namespace.</summary>
        private sealed class RpcException : Exception
        {
            /// <summary>Stores the code.</summary>
            internal readonly int Code;
            /// <summary>Initializes a new instance of <c>RpcException</c>.</summary>
            /// <param name="code">The code value.</param>
            /// <param name="message">The message value.</param>
            internal RpcException(int code, string message) : base(message) { Code = code; }
        }

        /// <summary>Provides bounded writer functionality in the OdysseyDeveloperTerminal namespace.</summary>
        private sealed class BoundedWriter : TextWriter
        {
            /// <summary>Stores the buffer.</summary>
            private readonly StringBuilder buffer = new StringBuilder();
            /// <summary>Stores the limit.</summary>
            private readonly int limit;
            /// <summary>Gets the truncated.</summary>
            internal bool Truncated { get; private set; }
            /// <summary>Gets the encoding.</summary>
            public override Encoding Encoding { get { return Encoding.UTF8; } }
            /// <summary>Initializes a new instance of <c>BoundedWriter</c>.</summary>
            /// <param name="limit">The limit value.</param>
            internal BoundedWriter(int limit) : base(CultureInfo.InvariantCulture) { this.limit = limit; }
            /// <summary>Writes the current object.</summary>
            /// <param name="value">The value value.</param>
            public override void Write(char value) { Write(value.ToString()); }
            /// <summary>Writes the current object.</summary>
            /// <param name="value">The value value.</param>
            public override void Write(string value)
            {
                if (value == null) return;
                lock (buffer)
                {
                    int count = Math.Min(value.Length, limit - buffer.Length);
                    buffer.Append(value, 0, count);
                    if (count < value.Length) Truncated = true;
                }
            }
            /// <summary>Writes the current object.</summary>
            /// <param name="value">The value value.</param>
            /// <param name="index">The index value.</param>
            /// <param name="count">The count value.</param>
            public override void Write(char[] value, int index, int count) { Write(new string(value, index, count)); }
            /// <summary>Returns the text representation of this object.</summary>
            /// <returns>The value of <c>buffer.ToString()</c>.</returns>
            public override string ToString() { lock (buffer) return buffer.ToString(); }
        }
    }
}

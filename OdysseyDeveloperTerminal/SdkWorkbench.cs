using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Microsoft.CSharp;
using Odyssey.Classes.Global.Application;

namespace OdysseyDeveloperTerminal
{
    internal static class SdkWorkbench
    {
        private static readonly Assembly Sdk = typeof(clsMain).Assembly;

        internal static void Types(string filter)
        {
            Type[] matches = Sdk.GetExportedTypes().OrderBy(t => t.FullName)
                .Where(type => type.FullName.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0).ToArray();
            foreach (Type type in matches) TerminalOutput.Line(type.FullName);
            TerminalOutput.Note("Matching types: " + matches.Length);
        }

        internal static void Members(string name, string filter)
        {
            Type[] matches = Sdk.GetExportedTypes().Where(t =>
                String.Equals(t.FullName, name, StringComparison.OrdinalIgnoreCase) ||
                String.Equals(t.Name, name, StringComparison.OrdinalIgnoreCase)).ToArray();
            if (matches.Length != 1)
                throw new ArgumentException(matches.Length == 0 ? "SDK type not found." :
                    "Type name is ambiguous. Use its full namespace.");
            TerminalOutput.KeyValue("Type", matches[0].FullName);
            var rows = new List<string[]>();
            foreach (MemberInfo member in matches[0].GetMembers(
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static)
                .OrderBy(m => m.Name).ThenBy(m => m.ToString()))
            {
                MethodInfo method = member as MethodInfo;
                if (method != null && method.IsSpecialName) continue;
                if (member.Name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0)
                    rows.Add(new[] { member.MemberType.ToString(), member.ToString() });
            }
            TerminalOutput.Table(new[] { "Kind", "Signature" }, rows);
        }

        internal static void Run(DemoSession session, string statements, string[] arguments)
        {
            StringBuilder source = new StringBuilder();
            string[] standard = { "System", "System.IO", "System.Text", "System.Linq",
                "System.Collections.Generic", "System.Data", "OdysseyDeveloperTerminal" };
            foreach (string ns in standard.Concat(Sdk.GetExportedTypes().Select(t => t.Namespace))
                .Where(n => !String.IsNullOrEmpty(n)).Distinct().OrderBy(n => n))
                source.AppendLine("using " + ns + ";");
            source.AppendLine("public static class OdysseyDemoScript {");
            source.AppendLine("public static void Run(DemoSession session, string[] args) {");
            source.AppendLine("#line 1 \"demo\"");
            source.AppendLine(statements);
            source.AppendLine("\n#line default\n} }");

            using (CSharpCodeProvider provider = new CSharpCodeProvider(
                new Dictionary<string, string> { { "CompilerVersion", "v4.0" } }))
            using (TempFileCollection temporary = new TempFileCollection())
            {
                CompilerParameters parameters = new CompilerParameters();
                parameters.GenerateInMemory = true;
                parameters.GenerateExecutable = false;
                parameters.CompilerOptions = "/langversion:4 /platform:x86";
                parameters.TempFiles = temporary;
                HashSet<string> references = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                references.Add(Sdk.Location);
                references.Add(typeof(DemoSession).Assembly.Location);
                references.Add(typeof(Enumerable).Assembly.Location);
                foreach (AssemblyName reference in Sdk.GetReferencedAssemblies())
                    references.Add(Assembly.Load(reference).Location);
                foreach (string reference in references) parameters.ReferencedAssemblies.Add(reference);

                CompilerResults result = provider.CompileAssemblyFromSource(parameters, source.ToString());
                foreach (CompilerError diagnostic in result.Errors)
                    TerminalOutput.Diagnostic(diagnostic.ToString(), diagnostic.IsWarning);
                if (result.Errors.HasErrors) throw new ArgumentException("Demo compilation failed.");
                result.CompiledAssembly.GetType("OdysseyDemoScript").GetMethod("Run")
                    .Invoke(null, new object[] { session, arguments });
            }
        }
    }
}

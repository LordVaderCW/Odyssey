// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Xml;
using System.Xml.Linq;
using Odyssey.Classes.Systems.Resources;
namespace Odyssey.Classes.Systems.Documentation
{
    /// <summary>Serializable API parameter metadata; no parameter values are evaluated.</summary>
    [Serializable] public sealed class SdkReferenceParameter
    {
        /// <summary>Parameter name.</summary>
        public string Name { get; internal set; }
        /// <summary>Reflected parameter type.</summary>
        public string TypeName { get; internal set; }
        /// <summary>ref, out, params, optional, or empty.</summary>
        public string Modifier { get; internal set; }
        /// <summary>Metadata default value, never a getter result.</summary>
        public string DefaultValue { get; internal set; }
        /// <summary>XML parameter documentation.</summary>
        public string Description { get; internal set; }
    }
    /// <summary>Serializable metadata and XML documentation for a type or member.</summary>
    [Serializable] public sealed class SdkReferenceEntry
    {
        /// <summary>C# XML documentation ID.</summary>
        public string Id { get; internal set; }
        /// <summary>Short member/type name.</summary>
        public string Name { get; internal set; }
        /// <summary>Namespace of the declaring type.</summary>
        public string Namespace { get; internal set; }
        /// <summary>Full type name used for grouping.</summary>
        public string TypeName { get; internal set; }
        /// <summary>Type or reflected member kind.</summary>
        public string Kind { get; internal set; }
        /// <summary>Reflected access level.</summary>
        public string Access { get; internal set; }
        /// <summary>Metadata declaration, not a complete compilable source file.</summary>
        public string Signature { get; internal set; }
        /// <summary>Return/property/field type.</summary>
        public string ReturnType { get; internal set; }
        /// <summary>XML summary, or an explicit missing-documentation notice.</summary>
        public string Summary { get; internal set; }
        /// <summary>XML remarks.</summary>
        public string Remarks { get; internal set; }
        /// <summary>XML return/value description.</summary>
        public string Returns { get; internal set; }
        /// <summary>Declared exceptions as type/condition pairs; not an exhaustive runtime guarantee.</summary>
        public string[][] Exceptions { get; internal set; }
        /// <summary>Actual XML example text, without executing it.</summary>
        public string[] Examples { get; internal set; }
        /// <summary>Declared parameters.</summary>
        public SdkReferenceParameter[] Parameters { get; internal set; }
        /// <summary>Base types from direct parent to root.</summary>
        public string[] BaseTypes { get; internal set; }
        /// <summary>Implemented interface names.</summary>
        public string[] Interfaces { get; internal set; }
        /// <summary>Whether the metadata marks the entry obsolete.</summary>
        public bool Obsolete { get; internal set; }
        /// <summary>Whether this member was inherited by the containing type.</summary>
        public bool Inherited { get; internal set; }
        /// <summary>Actual metadata declaring type.</summary>
        public string DeclaredIn { get; internal set; }
    }
    /// <summary>Detached reflection-only snapshot. Source assemblies can be replaced after collection.</summary>
    [Serializable] public sealed class SdkReferenceSnapshot
    {
        /// <summary>Assembly identity from metadata.</summary>
        public string AssemblyName { get; internal set; }
        /// <summary>Canonical inspected assembly path.</summary>
        public string AssemblyPath { get; internal set; }
        /// <summary>Metadata module version ID.</summary>
        public string ModuleVersionId { get; internal set; }
        /// <summary>Captured type and member entries.</summary>
        public SdkReferenceEntry[] Entries { get; internal set; }
        /// <summary>Missing dependencies/documentation and coverage limitations.</summary>
        public string[] Problems { get; internal set; }
    }
    /// <summary>Reflection-only reference generation in a temporary AppDomain. Inspected constructors, getters, attributes and examples are never executed.</summary>
    public static class SdkReferenceCatalog
    {
        /// <summary>Inspects a managed assembly of at most 64 MiB and optional XML of at most 16 MiB; unloads the reflection-only domain before returning.</summary>
        public static SdkReferenceSnapshot Load(string assemblyPath,string xmlPath,bool nonPublic,bool inherited,bool obsolete,CancellationToken cancellation)
        {
            cancellation.ThrowIfCancellationRequested(); string full = Path.GetFullPath(assemblyPath); ResourceImportService.NoLinks(full); if (!File.Exists(full) || new FileInfo(full).Length > 64L*1024*1024) throw new IOException("Choose a managed assembly of at most 64 MiB.");
            var domain = AppDomain.CreateDomain("Odyssey metadata "+Guid.NewGuid().ToString("N"),null,new AppDomainSetup { ApplicationBase = Path.GetDirectoryName(typeof(SdkReferenceCatalog).Assembly.Location) });
            try { var reader = (SdkReferenceWorker)domain.CreateInstanceFromAndUnwrap(typeof(SdkReferenceWorker).Assembly.Location,typeof(SdkReferenceWorker).FullName); using (cancellation.Register(reader.Cancel)) { var snapshot = reader.Read(full,xmlPath,nonPublic,inherited,obsolete); cancellation.ThrowIfCancellationRequested(); return snapshot; } }
            finally { AppDomain.Unload(domain); }
        }
        /// <summary>Produces the C# XML documentation identifier for a reflected member, including overloads, arrays and generic parameters.</summary>
        public static string DocumentationId(MemberInfo member)
        {
            var type = member as Type; if (type != null) { if (type.IsGenericType && !type.IsGenericTypeDefinition) type = type.GetGenericTypeDefinition(); return "T:"+(type.FullName ?? type.Name).Replace('+','.'); }
            if (member.DeclaringType.IsGenericType && !member.DeclaringType.IsGenericTypeDefinition) { var definition = member.DeclaringType.GetGenericTypeDefinition(); var original = definition.GetMembers(BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static).FirstOrDefault(m => m.MetadataToken == member.MetadataToken); if (original != null) return DocumentationId(original); }
            string prefix = member is MethodBase ? "M:" : member is PropertyInfo ? "P:" : member is FieldInfo ? "F:" : member is EventInfo ? "E:" : "?:";
            string id = prefix+member.DeclaringType.FullName.Replace('+','.')+"."+member.Name.Replace('.','#'); var method = member as MethodInfo;
            if (method != null && method.IsGenericMethodDefinition) id += "``"+method.GetGenericArguments().Length;
            var methodBase = member as MethodBase; var property = member as PropertyInfo; var parameters = methodBase != null ? methodBase.GetParameters() : property != null ? property.GetIndexParameters() : new ParameterInfo[0];
            if (parameters.Length > 0) id += "("+String.Join(",",parameters.Select(p => XmlType(p.ParameterType)).ToArray())+")";
            if (method != null && (method.Name == "op_Implicit" || method.Name == "op_Explicit")) id += "~"+XmlType(method.ReturnType); return id;
        }
        private static string XmlType(Type type)
        {
            if (type.IsByRef) return XmlType(type.GetElementType())+"@"; if (type.IsPointer) return XmlType(type.GetElementType())+"*";
            if (type.IsArray) return XmlType(type.GetElementType())+(type.GetArrayRank() == 1 ? "[]" : "["+String.Join(",",Enumerable.Repeat("0:",type.GetArrayRank()).ToArray())+"]");
            if (type.IsGenericParameter) return (type.DeclaringMethod == null ? "`" : "``")+type.GenericParameterPosition;
            if (!type.IsGenericType) return (type.FullName ?? type.Name).Replace('+','.');
            string name = type.GetGenericTypeDefinition().FullName.Replace('+','.'); var arguments = type.GetGenericArguments(); int argument = 0; var result = new StringBuilder();
            for (int i = 0; i < name.Length; i++) { if (name[i] != '`') { result.Append(name[i]); continue; } int start = ++i; while (i < name.Length && Char.IsDigit(name[i])) i++; int count = Int32.Parse(name.Substring(start,i-start)); i--; result.Append('{'); for (int n = 0; n < count; n++) { if (n > 0) result.Append(','); result.Append(XmlType(arguments[argument++])); } result.Append('}'); } return result.ToString();
        }
        /// <summary>Exports the captured reference as XML, JSON, Markdown/text, or escaped standalone HTML. No code or remote content is embedded.</summary>
        public static string Export(SdkReferenceSnapshot snapshot,string format)
        {
            if (snapshot == null) throw new ArgumentNullException("snapshot"); format = (format ?? "xml").TrimStart('.').ToLowerInvariant();
            if (format == "json") return new System.Web.Script.Serialization.JavaScriptSerializer { MaxJsonLength = 32*1024*1024 }.Serialize(snapshot);
            if (format == "xml") { var root = new XElement("SdkReference",new XAttribute("assembly",snapshot.AssemblyName),new XAttribute("moduleVersionId",snapshot.ModuleVersionId),snapshot.Problems.Select(p => new XElement("Coverage",p)),snapshot.Entries.Select(e => new XElement("Entry",new XAttribute("id",e.Id),new XAttribute("owner",e.TypeName),new XAttribute("kind",e.Kind),new XAttribute("access",e.Access),new XAttribute("obsolete",e.Obsolete),new XAttribute("inherited",e.Inherited),new XElement("Signature",e.Signature),new XElement("Summary",e.Summary),new XElement("Remarks",e.Remarks),new XElement("Returns",e.Returns),e.Examples.Select(x => new XElement("Example",x)),e.BaseTypes.Select(x => new XElement("BaseType",x)),e.Interfaces.Select(x => new XElement("Interface",x)),e.Parameters.Select(p => new XElement("Parameter",new XAttribute("name",p.Name),new XAttribute("type",p.TypeName),p.Description)),e.Exceptions.Select(x => new XElement("Exception",new XAttribute("type",x[0]),x[1]))))); using (var writer = new ReferenceTextWriter()) { root.Save(writer); return writer.ToString(); } }
            if (format != "txt" && format != "md" && format != "html" && format != "htm") throw new ArgumentException("Export XML, JSON, Markdown, text or HTML.");
            var text = new StringBuilder(snapshot.AssemblyName+"\nMetadata snapshot; declarations are not executed. XML comments may be incomplete.\n"+String.Join("\n",snapshot.Problems)+"\n\n"); foreach (var entry in snapshot.Entries) { if (text.Length > 32*1024*1024) throw new InvalidDataException("Reference text exceeds 32 MiB characters."); text.AppendLine(entry.Id).AppendLine(entry.Signature).AppendLine(entry.Summary).AppendLine(entry.Remarks).AppendLine(entry.Returns); foreach (var parameter in entry.Parameters) text.AppendLine(parameter.Name+": "+parameter.TypeName+" — "+parameter.Description); foreach (var exception in entry.Exceptions) text.AppendLine("Documented exception "+exception[0]+": "+exception[1]); text.AppendLine(); }
            return format == "html" || format == "htm" ? "<!doctype html><meta charset=\"utf-8\"><title>SDK Reference</title><pre>"+System.Security.SecurityElement.Escape(text.ToString())+"</pre>" : text.ToString();
        }
    }
    internal sealed class ReferenceTextWriter : StringWriter
    {
        private void Check(int count) { if (GetStringBuilder().Length > 32*1024*1024-count) throw new InvalidDataException("Reference XML exceeds 32 MiB characters."); }
        public override void Write(char value) { Check(1); base.Write(value); }
        public override void Write(string value) { if (value == null) return; Check(value.Length); base.Write(value); }
        public override void Write(char[] buffer,int index,int count) { Check(count); base.Write(buffer,index,count); }
    }
    /// <summary>Metadata worker hosted only in a temporary AppDomain by SdkReferenceCatalog.</summary>
    public sealed class SdkReferenceWorker : MarshalByRefObject
    {
        private volatile bool cancelled;
        /// <summary>Stops the next bounded metadata iteration.</summary>
        public void Cancel() { cancelled = true; }
        /// <summary>Keeps this isolated worker alive until its owning AppDomain is unloaded.</summary>
        public override object InitializeLifetimeService() { return null; }
        /// <summary>Reads reflection-only metadata. Prefer SdkReferenceCatalog.Load to ensure domain disposal.</summary>
        public SdkReferenceSnapshot Read(string path,string xmlPath,bool nonPublic,bool inherited,bool obsolete)
        {
            var problems = new List<string>(); var docs = new Dictionary<string,XElement>(StringComparer.Ordinal);
            if (!String.IsNullOrWhiteSpace(xmlPath) && File.Exists(xmlPath)) { try { ResourceImportService.NoLinks(xmlPath); using (var bytes = new MemoryStream(ResourceImportService.Read(xmlPath,16*1024*1024),false)) using (var reader = XmlReader.Create(bytes,new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit,XmlResolver = null,MaxCharactersInDocument = 16*1024*1024 })) foreach (var node in XDocument.Load(reader).Descendants("member").Take(100001)) { if (docs.Count >= 100000) { problems.Add("XML member limit reached."); break; } string id = (string)node.Attribute("name"); if (!String.IsNullOrEmpty(id) && !docs.ContainsKey(id)) docs.Add(id,node); } } catch (Exception e) { if (!(e is IOException || e is XmlException || e is UnauthorizedAccessException)) throw; problems.Add("XML comments unavailable: "+e.Message); } } else problems.Add("XML comments were not found; metadata remains available.");
            ResolveEventHandler resolve = delegate(object sender,ResolveEventArgs args) { try { return Assembly.ReflectionOnlyLoad(args.Name); } catch (FileNotFoundException) { string dependency = Path.Combine(Path.GetDirectoryName(path),new AssemblyName(args.Name).Name+".dll"); ResourceImportService.NoLinks(dependency); return File.Exists(dependency) ? Assembly.ReflectionOnlyLoad(ResourceImportService.Read(dependency,64*1024*1024)) : null; } };
            AppDomain.CurrentDomain.ReflectionOnlyAssemblyResolve += resolve;
            try {
                var assembly = Assembly.ReflectionOnlyLoad(ResourceImportService.Read(path,64*1024*1024)); Type[] types; try { types = assembly.GetTypes(); } catch (ReflectionTypeLoadException e) { types = e.Types.Where(t => t != null).ToArray(); problems.AddRange(e.LoaderExceptions.Select(x => "Type unavailable: "+x.Message).Take(50)); }
                var entries = new List<SdkReferenceEntry>(); var flags = BindingFlags.Public|BindingFlags.Instance|BindingFlags.Static|(nonPublic ? BindingFlags.NonPublic : 0)|(inherited ? BindingFlags.FlattenHierarchy : BindingFlags.DeclaredOnly);
                foreach (var type in types.Where(t => nonPublic || t.IsVisible).OrderBy(t => t.FullName).Take(5000)) {
                    if (cancelled) throw new OperationCanceledException(); if (entries.Count >= 60000) { problems.Add("Member limit reached; reference is incomplete."); break; }
                    try { if (!obsolete && IsObsolete(type)) continue; entries.Add(Create(type,type,docs)); foreach (var member in type.GetMembers(flags).Where(m => !(m is MethodInfo) || !((MethodInfo)m).IsSpecialName).OrderBy(m => m.Name).ThenBy(m => m.ToString())) { if (cancelled) throw new OperationCanceledException(); if (entries.Count >= 60000) { problems.Add("Member limit reached; reference is incomplete."); break; } if (!obsolete && IsObsolete(member)) continue; entries.Add(Create(member,type,docs)); } }
                    catch (Exception e) { if (!(e is TypeLoadException || e is FileNotFoundException || e is NotSupportedException || e is BadImageFormatException)) throw; problems.Add(type.FullName+": "+e.Message); }
                }
                if (types.Count(t => nonPublic || t.IsVisible) > 5000) problems.Add("Type limit reached; at most 5000 types are inspected.");
                return new SdkReferenceSnapshot { AssemblyName = assembly.FullName,AssemblyPath = path,ModuleVersionId = assembly.ManifestModule.ModuleVersionId.ToString(),Entries = entries.ToArray(),Problems = problems.ToArray() };
            } finally { AppDomain.CurrentDomain.ReflectionOnlyAssemblyResolve -= resolve; }
        }
        private static bool IsObsolete(MemberInfo member) { return CustomAttributeData.GetCustomAttributes(member).Any(a => a.Constructor.DeclaringType.FullName == "System.ObsoleteAttribute"); }
        private static string Name(Type type) { if (type == null) return ""; if (type.IsByRef) return Name(type.GetElementType()); if (type.IsGenericParameter) return type.Name; if (type.IsArray) return Name(type.GetElementType())+"["+new string(',',type.GetArrayRank()-1)+"]"; if (type.IsGenericType) { string name = (type.GetGenericTypeDefinition().FullName ?? type.Name).Replace('+','.'); var arguments = type.GetGenericArguments(); int argument = 0; var display = new StringBuilder(); for (int i = 0; i < name.Length; i++) { if (name[i] != '`') { display.Append(name[i]); continue; } int start = ++i; while (i < name.Length && Char.IsDigit(name[i])) i++; int count = Int32.Parse(name.Substring(start,i-start)); i--; display.Append('<'); for (int n = 0; n < count; n++) { if (n > 0) display.Append(", "); display.Append(Name(arguments[argument++])); } display.Append('>'); } return display.ToString(); } return type.FullName ?? type.Name; }
        private static string Access(MethodBase member) { return member.IsPublic ? "public" : member.IsFamilyOrAssembly ? "protected internal" : member.IsFamily ? "protected" : member.IsAssembly ? "internal" : "private"; }
        private static string Access(MemberInfo member) { var type = member as Type; if (type != null) return type.IsVisible ? "public" : type.IsNestedPrivate ? "private" : type.IsNestedFamily ? "protected" : "internal"; var method = member as MethodBase; if (method != null) return Access(method); var field = member as FieldInfo; if (field != null) return field.IsPublic ? "public" : field.IsFamily ? "protected" : field.IsAssembly ? "internal" : "private"; var property = member as PropertyInfo; var evt = member as EventInfo; var accessors = property != null ? property.GetAccessors(true) : evt != null ? new[] { evt.GetAddMethod(true),evt.GetRemoveMethod(true) }.Where(m => m != null).ToArray() : new MethodInfo[0]; return accessors.Any(m => m.IsPublic) ? "public" : accessors.Length > 0 ? Access(accessors[0]) : "unknown"; }
        private static string Doc(XElement node,string name) { return node == null || node.Element(name) == null ? "" : Render(node.Element(name)).Trim(); }
        private static string Render(XElement element) { var text = new StringBuilder(); foreach (var node in element.Nodes()) { var value = node as XText; var child = node as XElement; if (value != null) text.Append(value.Value); else if (child != null) text.Append(child.Name.LocalName == "see" || child.Name.LocalName == "seealso" ? ((string)child.Attribute("cref") ?? (string)child.Attribute("href") ?? child.Value) : child.Name.LocalName == "paramref" || child.Name.LocalName == "typeparamref" ? (string)child.Attribute("name") : Render(child)); } return text.ToString(); }
        private static string Accessor(MethodInfo method,string access,string action) { return method == null ? "" : (Access(method) == access ? "" : Access(method)+" ")+action+"; "; }
        private static SdkReferenceEntry Create(MemberInfo member,Type owner,Dictionary<string,XElement> docs)
        {
            string id = SdkReferenceCatalog.DocumentationId(member); XElement xml; docs.TryGetValue(id,out xml); var type = member as Type; var method = member as MethodInfo; var methodBase = member as MethodBase; var property = member as PropertyInfo; var field = member as FieldInfo; var evt = member as EventInfo;
            var parameters = methodBase != null ? methodBase.GetParameters() : property != null ? property.GetIndexParameters() : new ParameterInfo[0];
            var data = parameters.Select(p => new SdkReferenceParameter { Name = p.Name,TypeName = Name(p.ParameterType),Modifier = p.IsOut ? "out" : p.ParameterType.IsByRef ? "ref" : CustomAttributeData.GetCustomAttributes(p).Any(a => a.Constructor.DeclaringType.FullName == "System.ParamArrayAttribute") ? "params" : p.IsOptional ? "optional" : "",DefaultValue = p.IsOptional ? Convert.ToString(p.RawDefaultValue,System.Globalization.CultureInfo.InvariantCulture) : "",Description = xml == null ? "" : String.Join(" ",xml.Elements("param").Where(e => (string)e.Attribute("name") == p.Name).Select(Render).ToArray()).Trim() }).ToArray();
            string result = Name(method != null ? method.ReturnType : property != null ? property.PropertyType : field != null ? field.FieldType : evt != null ? evt.EventHandlerType : null),access = Access(member);
            string signature = access+" "+(field != null && field.IsLiteral ? "const " : methodBase != null && methodBase.IsStatic || field != null && field.IsStatic || property != null && property.GetAccessors(true).Any(m => m.IsStatic) ? "static " : "")+(field != null && field.IsInitOnly ? "readonly " : "")+(type != null ? (type.IsEnum ? "enum " : type.IsInterface ? "interface " : type.IsValueType ? "struct " : "class ")+Name(type) : (member is ConstructorInfo ? Name(owner) : result+" "+member.Name)+(method != null && method.IsGenericMethod ? "<"+String.Join(", ",method.GetGenericArguments().Select(t => t.Name).ToArray())+">" : "")+(methodBase != null || property != null && data.Length > 0 ? (property != null ? "[" : "(")+String.Join(", ",data.Select(p => (p.Modifier == "ref" || p.Modifier == "out" || p.Modifier == "params" ? p.Modifier+" " : "")+p.TypeName+" "+p.Name+(p.Modifier == "optional" ? " = "+p.DefaultValue : "")).ToArray())+(property != null ? "]" : ")") : "")+(property == null ? "" : " { "+Accessor(property.GetGetMethod(true),access,"get")+Accessor(property.GetSetMethod(true),access,"set")+"}"));
            var bases = new List<string>(); for (var parent = owner.BaseType; parent != null; parent = parent.BaseType) bases.Add(Name(parent));
            return new SdkReferenceEntry { Id = id,Name = member.Name,Namespace = owner.Namespace ?? "",TypeName = owner.FullName,Kind = type != null ? (ReferenceEquals(type,owner) ? "Type" : "NestedType") : member.MemberType.ToString(),Access = access,Signature = signature,ReturnType = result,Summary = xml == null ? "No XML documentation was found for this declaration." : Doc(xml,"summary"),Remarks = Doc(xml,"remarks"),Returns = Doc(xml,"returns")+Doc(xml,"value"),Exceptions = xml == null ? new string[0][] : xml.Elements("exception").Select(e => new[] { (string)e.Attribute("cref") ?? "",Render(e).Trim() }).ToArray(),Examples = xml == null ? new string[0] : xml.Elements("example").Select(Render).ToArray(),Parameters = data,BaseTypes = bases.ToArray(),Interfaces = owner.GetInterfaces().Select(Name).ToArray(),Obsolete = IsObsolete(member),Inherited = type == null && member.DeclaringType != owner,DeclaredIn = member.DeclaringType == null ? owner.FullName : member.DeclaringType.FullName };
        }
    }
}

#include "OdysseyUI.h"
using namespace System::IO;
using namespace System::Xml;
using namespace System::Text;
using namespace System::Reflection;
using namespace System::Globalization;
namespace OdysseyLipSync { namespace UI {
namespace {
    const int MaximumThemeBytes=65536;
    Dictionary<String^,Tuple<FieldInfo^,int>^>^ Roles()
    {
        auto roles=gcnew Dictionary<String^,Tuple<FieldInfo^,int>^>(StringComparer::Ordinal);
        for each(auto field in OdysseyPalette::typeid->GetFields(BindingFlags::Public|BindingFlags::Instance))
        {
            if(field->FieldType==Color::typeid)roles->Add(field->Name,gcnew Tuple<FieldInfo^,int>(field,-1));
            else if(field->FieldType==array<Color>::typeid)
                for(int i=0;i<6;++i)roles->Add(field->Name+"["+i.ToString(CultureInfo::InvariantCulture)+"]",gcnew Tuple<FieldInfo^,int>(field,i));
        }
        return roles;
    }
    String^ Hex(Color color){return "#"+color.R.ToString("X2")+color.G.ToString("X2")+color.B.ToString("X2");}
    Color ParseColor(String^ text)
    {
        unsigned int rgb;
        if(text==nullptr||text->Length!=7||text[0]!='#'||
            !UInt32::TryParse(text->Substring(1),NumberStyles::AllowHexSpecifier,CultureInfo::InvariantCulture,rgb))
            throw gcnew FormatException("Theme colors must use opaque #RRGGBB hexadecimal values.");
        return Color::FromArgb((int)((rgb>>16)&255),(int)((rgb>>8)&255),(int)(rgb&255));
    }
    bool Reserved(String^ name)
    {
        return String::Equals(name,"Light",StringComparison::OrdinalIgnoreCase)||String::Equals(name,"Dark",StringComparison::OrdinalIgnoreCase)||String::Equals(name,"Slate",StringComparison::OrdinalIgnoreCase);
    }
    OdysseyThemeDefinition^ Validated(OdysseyThemeDefinition^ source)
    {
        if(source==nullptr||source->Version!=1)throw gcnew FormatException("Unsupported Odyssey theme version.");
        if(String::IsNullOrWhiteSpace(source->Name)||source->Name->Trim()->Length>80)throw gcnew FormatException("Theme names must contain 1 to 80 characters.");
        for each(wchar_t character in source->Name)if(Char::IsControl(character))throw gcnew FormatException("Theme names cannot contain control characters.");
        XmlConvert::VerifyXmlChars(source->Name);
        if(source->BasePreset!="Light"&&source->BasePreset!="Dark")throw gcnew FormatException("The theme base must be Light or Dark.");
        auto roles=Roles();
        if(source->Colors==nullptr||source->Colors->Count>roles->Count)throw gcnew FormatException("Invalid theme color roles.");
        auto result=gcnew OdysseyThemeDefinition();result->Name=source->Name->Trim();result->BasePreset=source->BasePreset;
        for each(auto pair in source->Colors)
        {
            if(!roles->ContainsKey(pair.Key))throw gcnew FormatException("Unknown theme color role: "+pair.Key);
            result->Colors->Add(pair.Key,Hex(ParseColor(pair.Value)));
        }
        return result;
    }
    String^ ThemePath(String^ path)
    {
        if(String::IsNullOrWhiteSpace(path)||!String::Equals(Path::GetExtension(path),".odml",StringComparison::OrdinalIgnoreCase))
            throw gcnew ArgumentException("Theme files must have the .odml extension.");
        return Path::GetFullPath(path);
    }
    void Attributes(XmlElement^ element,array<String^>^ names)
    {
        if(element->NamespaceURI->Length!=0||element->Attributes->Count!=names->Length)throw gcnew FormatException("Unexpected Odyssey theme attributes.");
        for each(String^ name in names)if(!element->HasAttribute(name))throw gcnew FormatException("Missing Odyssey theme attribute: "+name);
    }
    array<String^>^ LibraryFiles(String^ directory)
    {
        if(!Directory::Exists(directory))return gcnew array<String^>(0);
        auto paths=Directory::GetFiles(directory,"*.odml",SearchOption::TopDirectoryOnly);
        Array::Sort(paths,StringComparer::OrdinalIgnoreCase);return paths;
    }
}
OdysseyThemeDefinition^ OdysseyThemeDefinition::Copy()
{
    auto copy=gcnew OdysseyThemeDefinition();copy->Version=Version;copy->Name=Name;copy->BasePreset=BasePreset;
    copy->Colors=Colors==nullptr?nullptr:gcnew Dictionary<String^,String^>(Colors,StringComparer::Ordinal);return copy;
}
String^ OdysseyThemeManager::ThemeDirectory()
{
    return String::IsNullOrWhiteSpace(ThemeStorageDirectory)?Path::Combine(Environment::GetFolderPath(Environment::SpecialFolder::LocalApplicationData),"OdysseyLipSync/Themes"):Path::GetFullPath(ThemeStorageDirectory);
}
String^ OdysseyThemeManager::SelectionPath()
{
    return String::IsNullOrWhiteSpace(ThemeStorageDirectory)?Path::Combine(Environment::GetFolderPath(Environment::SpecialFolder::LocalApplicationData),"OdysseyLipSync/theme.txt"):Path::Combine(ThemeDirectory(),"theme.txt");
}
OdysseyThemeDefinition^ OdysseyThemeManager::CaptureTheme()
{
    auto definition=gcnew OdysseyThemeDefinition();definition->Name=Preset;definition->BasePreset=BasePreset;auto palette=Palette;
    for each(auto pair in Roles())
    {
        auto role=pair.Value;Color color=role->Item2<0?safe_cast<Color>(role->Item1->GetValue(palette)):safe_cast<array<Color>^>(role->Item1->GetValue(palette))[role->Item2];
        definition->Colors->Add(pair.Key,Hex(color));
    }
    return definition;
}
void OdysseyThemeManager::ApplyTheme(OdysseyThemeDefinition^ definition)
{
    auto valid=Validated(definition);auto replacement=CreatePalette(valid->BasePreset);auto roles=Roles();
    for each(auto pair in valid->Colors)
    {
        auto role=roles[pair.Key];auto color=ParseColor(pair.Value);
        if(role->Item2<0)role->Item1->SetValue(replacement,color);
        else safe_cast<array<Color>^>(role->Item1->GetValue(replacement))[role->Item2]=color;
    }
    // Compare the expanded palette, so partial definitions and normalized hex
    // values do not invalidate artwork when their visible result is unchanged.
    if(Preset==valid->Name&&BasePreset==valid->BasePreset)
    {
        auto current=Palette;bool same=true;
        for each(auto pair in roles)
        {
            auto role=pair.Value;
            Color before=role->Item2<0?safe_cast<Color>(role->Item1->GetValue(current)):safe_cast<array<Color>^>(role->Item1->GetValue(current))[role->Item2];
            Color after=role->Item2<0?safe_cast<Color>(role->Item1->GetValue(replacement)):safe_cast<array<Color>^>(role->Item1->GetValue(replacement))[role->Item2];
            if(before.ToArgb()!=after.ToArgb()){same=false;break;}
        }
        if(same)return;
    }
    // Build and validate the entire replacement before publishing any state.
    palette_=replacement;preset_=valid->Name;basePreset_=valid->BasePreset;++revision_;
}
OdysseyThemeDefinition^ OdysseyThemeManager::LoadTheme(String^ path)
{
    path=ThemePath(path);auto stream=gcnew FileStream(path,FileMode::Open,FileAccess::Read,FileShare::Read);
    XmlReader^ reader=nullptr;auto document=gcnew XmlDocument();document->XmlResolver=nullptr;
    try
    {
        if(stream->Length>MaximumThemeBytes)throw gcnew FormatException("Odyssey theme files cannot exceed 64 KiB.");
        auto settings=gcnew XmlReaderSettings();settings->DtdProcessing=System::Xml::DtdProcessing::Prohibit;settings->XmlResolver=nullptr;
        settings->MaxCharactersInDocument=MaximumThemeBytes;settings->IgnoreComments=true;settings->IgnoreWhitespace=true;
        reader=XmlReader::Create(stream,settings);document->Load(reader);
    }
    finally{if(reader!=nullptr)delete reader;delete stream;}
    auto root=document->DocumentElement;
    if(root==nullptr||root->Name!="OdysseyTheme")throw gcnew FormatException("Expected an OdysseyTheme document.");
    Attributes(root,gcnew array<String^>{"version","name","base"});
    if(root->GetAttribute("version")!="1")throw gcnew FormatException("Unsupported Odyssey theme version.");
    if(root->ChildNodes->Count!=1)throw gcnew FormatException("An Odyssey theme requires one Colors element.");
    auto colors=dynamic_cast<XmlElement^>(root->FirstChild);
    if(colors==nullptr||colors->Name!="Colors")throw gcnew FormatException("Expected Odyssey theme Colors.");
    Attributes(colors,gcnew array<String^>(0));
    auto definition=gcnew OdysseyThemeDefinition();definition->Name=root->GetAttribute("name");definition->BasePreset=root->GetAttribute("base");
    for each(XmlNode^ node in colors->ChildNodes)
    {
        auto color=dynamic_cast<XmlElement^>(node);
        if(color==nullptr||color->Name!="Color"||color->HasChildNodes)throw gcnew FormatException("Unexpected Odyssey theme color element.");
        Attributes(color,gcnew array<String^>{"role","value"});String^ role=color->GetAttribute("role");
        if(definition->Colors->ContainsKey(role))throw gcnew FormatException("Duplicate theme color role: "+role);
        definition->Colors->Add(role,color->GetAttribute("value"));
    }
    return Validated(definition);
}
void OdysseyThemeManager::SaveTheme(String^ path,OdysseyThemeDefinition^ definition)
{
    auto valid=Validated(definition);path=ThemePath(path);auto text=gcnew StringBuilder();
    auto settings=gcnew XmlWriterSettings();settings->Indent=true;settings->OmitXmlDeclaration=true;
    auto writer=XmlWriter::Create(text,settings);
    try
    {
        writer->WriteStartElement("OdysseyTheme");writer->WriteAttributeString("version","1");writer->WriteAttributeString("name",valid->Name);writer->WriteAttributeString("base",valid->BasePreset);
        writer->WriteStartElement("Colors");auto keys=gcnew array<String^>(valid->Colors->Count);valid->Colors->Keys->CopyTo(keys,0);Array::Sort(keys,StringComparer::Ordinal);
        for each(String^ role in keys){writer->WriteStartElement("Color");writer->WriteAttributeString("role",role);writer->WriteAttributeString("value",valid->Colors[role]);writer->WriteEndElement();}
        writer->WriteEndElement();writer->WriteEndElement();writer->Flush();
    }
    finally{delete writer;}
    String^ xml="<?xml version=\"1.0\" encoding=\"utf-8\"?>\n"+text->ToString();
    if(Encoding::UTF8->GetByteCount(xml)>MaximumThemeBytes)throw gcnew FormatException("Odyssey theme files cannot exceed 64 KiB.");
    Directory::CreateDirectory(Path::GetDirectoryName(path));
    Odyssey::Classes::Systems::Dialogue::Serialization::DialogueProjectSerializer::WriteAtomic(path,xml);
}
void OdysseyThemeManager::SaveCustomTheme(OdysseyThemeDefinition^ definition)
{
    auto valid=Validated(definition);if(Reserved(valid->Name))throw gcnew ArgumentException("Choose a new name to save a custom theme; built-in themes are reserved.");
    String^ target=nullptr;
    for each(String^ path in LibraryFiles(ThemeDirectory()))
    {
        try{auto candidate=LoadTheme(path);if(String::Equals(candidate->Name,valid->Name,StringComparison::OrdinalIgnoreCase)){target=path;break;}}
        catch(FormatException^){}catch(XmlException^){}catch(IOException^){}catch(UnauthorizedAccessException^){}
    }
    if(target==nullptr)target=Path::Combine(ThemeDirectory(),Guid::NewGuid().ToString("N")+".odml");
    SaveTheme(target,valid);
}
array<String^>^ OdysseyThemeManager::ThemeNames()
{
    auto names=gcnew SortedSet<String^>(StringComparer::OrdinalIgnoreCase);
    for each(String^ path in LibraryFiles(ThemeDirectory()))
    {
        try{auto theme=LoadTheme(path);if(!Reserved(theme->Name))names->Add(theme->Name);}
        catch(FormatException^){}catch(XmlException^){}catch(IOException^){}catch(UnauthorizedAccessException^){}
    }
    auto result=gcnew array<String^>(names->Count+2);result[0]="Light";result[1]="Dark";names->CopyTo(result,2);return result;
}
OdysseyThemeDefinition^ OdysseyThemeManager::FindTheme(String^ name)
{
    if(name=="Slate")name="Dark";
    if(name=="Light"||name=="Dark"){auto builtIn=gcnew OdysseyThemeDefinition();builtIn->Name=name;builtIn->BasePreset=name;return builtIn;}
    for each(String^ path in LibraryFiles(ThemeDirectory()))
    {
        try{auto theme=LoadTheme(path);if(!Reserved(theme->Name)&&String::Equals(theme->Name,name,StringComparison::OrdinalIgnoreCase))return theme;}
        catch(FormatException^){}catch(XmlException^){}catch(IOException^){}catch(UnauthorizedAccessException^){}
    }
    throw gcnew ArgumentException("Unknown theme: "+name);
}
void OdysseyThemeManager::SetPreset(String^ name){ApplyTheme(FindTheme(name));}
void OdysseyThemeManager::LoadSettings()
{
    try
    {
        String^ path=SelectionPath();
        if(File::Exists(path)){if((gcnew FileInfo(path))->Length>1024)throw gcnew FormatException("Invalid startup theme selection.");SetPreset(File::ReadAllText(path)->Trim());}
        else SetPreset("Light");
    }
    catch(Exception^){SetPreset("Light");}
}
void OdysseyThemeManager::SavePreset(String^ name)
{
    auto valid=FindTheme(name);auto path=SelectionPath();Directory::CreateDirectory(Path::GetDirectoryName(path));
    Odyssey::Classes::Systems::Dialogue::Serialization::DialogueProjectSerializer::WriteAtomic(path,valid->Name);
}
}}

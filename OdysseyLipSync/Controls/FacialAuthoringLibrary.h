// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
using namespace System;
using namespace System::Collections::Generic;
namespace OdysseyLipSync { namespace Controls {
    public ref class FacialPoseGroups abstract sealed {
    public:
        static array<String^>^ Members(String^ group){
            if(group=="Lower Face")return gcnew array<String^>{"Cheek","Mouth","Jaw"};
            if(group=="Brows & Forehead")return gcnew array<String^>{"Forehead","Brows"};
            if(group=="Eyes & Eyelids")return gcnew array<String^>{"Eyes","Eyelids"};
            if(group=="Head Direction & Tilt")return gcnew array<String^>{"Head Direction","Head Angle"};
            return gcnew array<String^>{group};
        }
        static bool Contains(String^ group,String^ member){for each(auto part in Members(group))if(part==member)return true;return false;}
    };
    public ref class FacialPoseValue sealed {
    public: property int Position; property bool Enabled;
    };
    public ref class FacialAuthoringPreset sealed {
    public:
        FacialAuthoringPreset(){Values=gcnew Dictionary<String^,FacialPoseValue^>();Amounts=gcnew Dictionary<String^,double>();}
        property String^ Name; property String^ Group;
        property Dictionary<String^,FacialPoseValue^>^ Values;
        property Dictionary<String^,double>^ Amounts;
    };
    public ref class FacialAuthoringLibrary sealed {
    public:
        FacialAuthoringLibrary(){Schema=1;Sections=gcnew Dictionary<String^,bool>();Poses=gcnew List<FacialAuthoringPreset^>();Influences=gcnew List<FacialAuthoringPreset^>();}
        property int Schema;
        property int SnapPercent;
        property bool LowerFacePresetsMigrated;
        property bool TopologyPresetsMigrated;
        property Dictionary<String^,bool>^ Sections;
        property List<FacialAuthoringPreset^>^ Poses;
        property List<FacialAuthoringPreset^>^ Influences;
        static String^ Path(){auto path=Environment::GetEnvironmentVariable("ODYSSEY_AUTHORING_SETTINGS_PATH");return String::IsNullOrWhiteSpace(path)?System::IO::Path::Combine(Environment::GetFolderPath(Environment::SpecialFolder::LocalApplicationData),"OdysseyLipSync/facial-authoring.json"):path;}
        static FacialAuthoringLibrary^ Load(){auto path=Path();if(!System::IO::File::Exists(path))return gcnew FacialAuthoringLibrary();auto value=(gcnew System::Web::Script::Serialization::JavaScriptSerializer())->Deserialize<FacialAuthoringLibrary^>(System::IO::File::ReadAllText(path));if(value==nullptr||value->Schema!=1||value->Sections==nullptr||value->Poses==nullptr||value->Influences==nullptr)throw gcnew FormatException("Invalid facial authoring library; the existing file has been preserved.");return value;}
        void Save(){System::IO::Directory::CreateDirectory(System::IO::Path::GetDirectoryName(System::IO::Path::GetFullPath(Path())));Odyssey::Classes::Systems::Dialogue::Serialization::DialogueProjectSerializer::WriteAtomic(Path(),(gcnew System::Web::Script::Serialization::JavaScriptSerializer())->Serialize(this));}
    };
}}

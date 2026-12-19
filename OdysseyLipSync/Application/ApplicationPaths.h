#pragma once
namespace OdysseyLipSync { namespace Application {
    // Tools and Unreal hosts are shared by architecture/configuration outputs.
    public ref class ApplicationPaths abstract sealed
    {
    public:
        static System::String^ SharedPath(System::String^ applicationDirectory,System::String^ relativePath)
        {
            using namespace System;
            using namespace System::IO;
            auto directory=gcnew DirectoryInfo(Path::GetFullPath(applicationDirectory));
            auto parent=directory->Parent;
            bool configuration=String::Equals(directory->Name,"Release",StringComparison::OrdinalIgnoreCase)||String::Equals(directory->Name,"Debug",StringComparison::OrdinalIgnoreCase);
            bool architecture=parent!=nullptr&&(String::Equals(parent->Name,"x86",StringComparison::OrdinalIgnoreCase)||String::Equals(parent->Name,"x64",StringComparison::OrdinalIgnoreCase)||String::Equals(parent->Name,"Win32",StringComparison::OrdinalIgnoreCase));
            if(configuration&&architecture)directory=parent;
            return Path::GetFullPath(Path::Combine(directory->FullName,"../"+relativePath));
        }
        static System::String^ SharedPath(System::String^ relativePath)
        {return SharedPath(System::AppDomain::CurrentDomain->BaseDirectory,relativePath);}
    };
}}

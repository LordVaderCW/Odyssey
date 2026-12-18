#pragma once
// Per-user project history. Stores paths only; never changes project resources.
using namespace System;
using namespace System::IO;
using namespace System::Collections::Generic;
namespace OdysseyLipSync { namespace Application {
    public ref class RecentProjects sealed
    {
    public:
        RecentProjects(String^ storagePath) : storagePath_(storagePath), paths_(gcnew List<String^>())
        {
            if(!File::Exists(storagePath_))return;
            try
            {
                auto codec=gcnew System::Web::Script::Serialization::JavaScriptSerializer();
                auto saved=codec->Deserialize<array<String^>^>(File::ReadAllText(storagePath_));
                if(saved!=nullptr)for each(String^ path in saved)
                {
                    if(String::IsNullOrWhiteSpace(path)||!Path::IsPathRooted(path))continue;
                    String^ full=Path::GetFullPath(path);bool duplicate=false;
                    for each(String^ existing in paths_)if(String::Equals(existing,full,StringComparison::OrdinalIgnoreCase))duplicate=true;
                    if(!duplicate)paths_->Add(full);
                    if(paths_->Count==12)break;
                }
            }
            catch(Exception^ error)
            {
                if(dynamic_cast<ArgumentException^>(error)==nullptr&&dynamic_cast<InvalidOperationException^>(error)==nullptr&&
                   dynamic_cast<IOException^>(error)==nullptr&&dynamic_cast<UnauthorizedAccessException^>(error)==nullptr)throw;
                paths_->Clear();
            }
        }
        property System::Collections::ObjectModel::ReadOnlyCollection<String^>^ Paths
        { System::Collections::ObjectModel::ReadOnlyCollection<String^>^ get(){return paths_->AsReadOnly();} }
        void Remember(String^ path)
        {
            String^ full=Path::GetFullPath(path);
            for(int i=paths_->Count-1;i>=0;--i)if(String::Equals(paths_[i],full,StringComparison::OrdinalIgnoreCase))paths_->RemoveAt(i);
            paths_->Insert(0,full);while(paths_->Count>12)paths_->RemoveAt(paths_->Count-1);Save();
        }
        void Clear(){paths_->Clear();Save();}
    private:
        String^ storagePath_;
        List<String^>^ paths_;
        void Save()
        {
            Directory::CreateDirectory(Path::GetDirectoryName(storagePath_));
            String^ temporary=storagePath_+"."+Guid::NewGuid().ToString("N")+".tmp";
            try
            {
                auto codec=gcnew System::Web::Script::Serialization::JavaScriptSerializer();
                File::WriteAllText(temporary,codec->Serialize(paths_));
                if(File::Exists(storagePath_))File::Replace(temporary,storagePath_,nullptr);else File::Move(temporary,storagePath_);
            }
            finally {if(File::Exists(temporary))File::Delete(temporary);}
        }
    };
}}

#pragma once
#include "SchematicViewport.h"
#include "../UI/OdysseyUI.h"
using namespace System;
using namespace System::IO;
using namespace System::Text;

using namespace System::Runtime::InteropServices;
using namespace System::Drawing;
using namespace System::Windows::Forms;
using namespace System::Collections::Generic;
namespace OdysseyLipSync { namespace Rendering {
    ref class MetaHumanNative abstract sealed
    {
    public:
        [DllImport("OdysseyMetaHuman.dll",CallingConvention=CallingConvention::Cdecl,CharSet=CharSet::Ansi)]
        static IntPtr odmh_open([MarshalAs(UnmanagedType::LPWStr)] String^ path,StringBuilder^ error,int capacity);
        [DllImport("OdysseyMetaHuman.dll",CallingConvention=CallingConvention::Cdecl)] static void odmh_close(IntPtr model);
        [DllImport("OdysseyMetaHuman.dll",CallingConvention=CallingConvention::Cdecl,CharSet=CharSet::Ansi)] static int odmh_set_palette(IntPtr model,array<int>^ colors,int count,StringBuilder^ error,int capacity);
        [DllImport("OdysseyMetaHuman.dll",CallingConvention=CallingConvention::Cdecl)] static int odmh_control_count(IntPtr model);
        [DllImport("OdysseyMetaHuman.dll",CallingConvention=CallingConvention::Cdecl)] static int odmh_lod_count(IntPtr model);
        [DllImport("OdysseyMetaHuman.dll",CallingConvention=CallingConvention::Cdecl)] static int odmh_set_lod(IntPtr model,int lod,StringBuilder^ error,int capacity);
        [DllImport("OdysseyMetaHuman.dll",CallingConvention=CallingConvention::Cdecl,CharSet=CharSet::Ansi)] static int odmh_control_name(IntPtr model,int index,StringBuilder^ name,int capacity);
        [DllImport("OdysseyMetaHuman.dll",CallingConvention=CallingConvention::Cdecl,CharSet=CharSet::Ansi)] static int odmh_evaluate_chain(IntPtr model,array<float>^ values,int count,array<float>^ head,array<float>^ bones,int size,StringBuilder^ error,int capacity);
        [DllImport("OdysseyMetaHuman.dll",CallingConvention=CallingConvention::Cdecl,CharSet=CharSet::Ansi)] static int odmh_evaluate(IntPtr model,array<float>^ values,int count,array<float>^ head,StringBuilder^ error,int capacity);
        [DllImport("OdysseyMetaHuman.dll",CallingConvention=CallingConvention::Cdecl,CharSet=CharSet::Ansi)] static int odmh_capture(IntPtr model,IntPtr window,int width,int height,array<float>^ camera,int topology,int points,array<Byte>^ pixels,int length,StringBuilder^ error,int capacity);
        [DllImport("OdysseyMetaHuman.dll",CallingConvention=CallingConvention::Cdecl,CharSet=CharSet::Ansi)] static int odmh_capture_layers(IntPtr model,IntPtr window,int width,int height,array<float>^ camera,int mesh,int topology,int points,array<Byte>^ pixels,int length,StringBuilder^ error,int capacity);
        [DllImport("OdysseyMetaHuman.dll",CallingConvention=CallingConvention::Cdecl,CharSet=CharSet::Ansi)] static int odmh_present(IntPtr model,IntPtr window,int width,int height,array<float>^ camera,int mesh,int topology,int points,int lashes,StringBuilder^ error,int capacity);
        [DllImport("user32.dll")] static bool SetWindowPos(IntPtr window,IntPtr after,int x,int y,int width,int height,UInt32 flags);
        [DllImport("OdysseyMetaHuman.dll",CallingConvention=CallingConvention::Cdecl,CharSet=CharSet::Ansi)] static int odmh_capture_options(IntPtr model,IntPtr window,int width,int height,array<float>^ camera,int mesh,int topology,int points,int lashes,float pixelScale,array<Byte>^ pixels,int length,StringBuilder^ error,int capacity);
    };
    /// <summary>Owns a local DNA rig and a hidden hardware-rendering surface. Evaluation runs on the preview worker.</summary>
    public ref class MetaHumanModel sealed
    {
    public:
        MetaHumanModel(){gate_=gcnew Object();paletteRevision_=-1;DetailLevel=1;Status="Loading local MetaHuman DNA…";}
        ~MetaHumanModel(){System::Threading::Monitor::Enter(gate_);try{Close();if(surface_!=nullptr){surface_->DestroyHandle();surface_=nullptr;}}finally{System::Threading::Monitor::Exit(gate_);}}
        property String^ Status;
        property String^ RendererStatus;
        property bool HardwareRendering;
        property long long PresentedFrames;
        property long long PresentedPoses;
    private:
        int presentedRevision_;
    public:
        property bool Ready;
        property int Revision;
        property int DetailLevel;
        property int DetailLevelCount;
        property String^ DnaPath {String^ get(){return path_;}}
        static String^ DefaultPath(){return Path::Combine(AppDomain::CurrentDomain->BaseDirectory,"Resources/MetaHuman/face.dna");}
        static String^ Import(String^ path)
        {
            auto info=gcnew FileInfo(path);if(!info->Exists||info->Length<128||info->Length>256LL*1024*1024)throw gcnew ArgumentException("Choose a head DNA file smaller than 256 MB.");
            auto message=gcnew StringBuilder(2048);IntPtr validation=MetaHumanNative::odmh_open(path,message,message->Capacity);
            if(validation==IntPtr::Zero)throw gcnew FormatException(message->ToString());MetaHumanNative::odmh_close(validation);
            String^ folder=Path::Combine(Environment::GetFolderPath(Environment::SpecialFolder::LocalApplicationData),"OdysseyLipSync/Characters");Directory::CreateDirectory(folder);
            String^ destination=Path::Combine(folder,Path::GetFileNameWithoutExtension(path)+"-"+Guid::NewGuid().ToString("N")->Substring(0,8)+".dna");
            File::Copy(path,destination,false);return destination;
        }
        void Evaluate(String^ path,Dictionary<String^,double>^ controls){EvaluatePose(path,controls,nullptr);}
        void EvaluatePose(String^ path,Dictionary<String^,double>^ controls,array<float>^ chain)
        {
            System::Threading::Monitor::Enter(gate_);
            try
            {
                if(String::IsNullOrWhiteSpace(path))path=DefaultPath();
                if(path!=path_)
                {
                    Close();path_=path;Status="Loading local MetaHuman DNA…";
                    auto file=gcnew FileInfo(path);if(!file->Exists)throw gcnew FileNotFoundException("Local DNA is missing. Import a head DNA in Settings > LipSync Settings > Character Preview.");
                    if(file->Length<128||file->Length>256LL*1024*1024)throw gcnew FormatException("DNA file size is outside the supported range.");
                    auto message=gcnew StringBuilder(2048);native_=MetaHumanNative::odmh_open(path,message,message->Capacity);
                    if(native_==IntPtr::Zero)throw gcnew InvalidOperationException(message->ToString());
                    names_=gcnew array<String^>(MetaHumanNative::odmh_control_count(native_));
                    for(int i=0;i<names_->Length;++i){message->Clear();MetaHumanNative::odmh_control_name(native_,i,message,message->Capacity);names_[i]=message->ToString();}
                    DetailLevelCount=MetaHumanNative::odmh_lod_count(native_);
                }
                if(native_==IntPtr::Zero)return;
                auto values=gcnew array<float>(names_->Length);for(int i=0;i<names_->Length;++i)values[i]=static_cast<float>(SchematicGeometry::Value(controls,names_[i]));
                auto head=gcnew array<float>{
                    static_cast<float>(SchematicGeometry::Head(controls,"HeadDirection_Lookleft","HeadDirection_Lookright")),
                    static_cast<float>(SchematicGeometry::Head(controls,"HeadDirection_Lookdown","HeadDirection_Lookup")),
                    static_cast<float>(SchematicGeometry::Head(controls,"HeadAngle_Tiltright","HeadAngle_Tiltleft")),
                    static_cast<float>(SchematicGeometry::Head(controls,"HeadPosition_Left","HeadPosition_Right")),
                    static_cast<float>(SchematicGeometry::Head(controls,"HeadPosition_Up","HeadPosition_Down")),
                    static_cast<float>(SchematicGeometry::Head(controls,"HeadPosition_Forward","HeadPosition_Back"))};
                auto error=gcnew StringBuilder(2048);int level=Math::Max(1,Math::Min(DetailLevel,DetailLevelCount));
                if(!MetaHumanNative::odmh_set_lod(native_,level-1,error,error->Capacity))throw gcnew InvalidOperationException(error->ToString());
                int evaluated=chain==nullptr?MetaHumanNative::odmh_evaluate(native_,values,values->Length,head,error,error->Capacity):
                    MetaHumanNative::odmh_evaluate_chain(native_,values,values->Length,head,chain,chain->Length,error,error->Capacity);
                if(!evaluated)throw gcnew InvalidOperationException(error->ToString());
                Status=(String::Equals(Path::GetFullPath(path),Path::GetFullPath(DefaultPath()),StringComparison::OrdinalIgnoreCase)?"MetaHuman template":Path::GetFileNameWithoutExtension(path))+" • local DNA / RigLogic • LOD "+level.ToString();
                Ready=true;++Revision;
            }
            catch(Exception^ error){Ready=false;Status="MetaHuman preview: "+error->Message;}
            finally{System::Threading::Monitor::Exit(gate_);}
        }
        // No per-frame pixel readback: the native device owns mesh, skinning,
        // normals, depth and the swap chain. RigLogic evaluation stays on worker_.
        bool Present(IntPtr window,int width,int height,SchematicCamera^ camera,bool mesh,bool topology,bool points,bool eyelashes)
        {
            if(!Ready||width<1||height<1)return false;
            if(!System::Threading::Monitor::TryEnter(gate_))return HardwareRendering;
            try
            {
                if(!Ready)return false;
                if(!UpdatePalette())return false;
                if(DateTime::UtcNow<gpuRetryAt_)return false;
                auto view=gcnew array<float>{static_cast<float>(camera->Yaw),static_cast<float>(camera->Pitch),static_cast<float>(camera->PanX),static_cast<float>(-camera->PanY),static_cast<float>(camera->FieldOfView),static_cast<float>(camera->Zoom)};
                auto message=gcnew StringBuilder(2048);
                if(!MetaHumanNative::odmh_present(native_,window,width,height,view,mesh?1:0,topology?1:0,points?1:0,eyelashes?1:0,message,message->Capacity))
                {HardwareRendering=false;RendererStatus="CPU readback fallback: "+message->ToString();gpuRetryAt_=DateTime::UtcNow.AddSeconds(5);return false;}
                HardwareRendering=true;RendererStatus=message->ToString();++PresentedFrames;
                if(presentedRevision_!=Revision){presentedRevision_=Revision;++PresentedPoses;}
                return true;
            }
            finally{System::Threading::Monitor::Exit(gate_);}
        }
        Bitmap^ Capture(int width,int height,SchematicCamera^ camera,bool topology,bool points)
        {return Capture(width,height,camera,true,topology,points);}
        Bitmap^ Capture(int width,int height,SchematicCamera^ camera,bool mesh,bool topology,bool points)
        {return Capture(width,height,camera,mesh,topology,points,true);}
        Bitmap^ Capture(int width,int height,SchematicCamera^ camera,bool mesh,bool topology,bool points,bool eyelashes)
        {
            if(!Ready||width<1||height<1||width>4096||height>4096||!System::Threading::Monitor::TryEnter(gate_))return nullptr;
            try
            {
                if(!Ready)return nullptr;
                if(!UpdatePalette())return nullptr;
                int scale=width<=2048&&height<=2048?2:1,rw=width*scale,rh=height*scale;
                if(surface_==nullptr){surface_=gcnew NativeWindow();auto p=gcnew CreateParams();p->Caption="Odyssey local DNA render surface";p->X=-30000;p->Y=-30000;p->Width=width;p->Height=height;p->Style=static_cast<int>(0x80000000);p->ExStyle=0x80;surface_->CreateHandle(p);}
                MetaHumanNative::SetWindowPos(surface_->Handle,IntPtr::Zero,-30000,-30000,rw,rh,0x14);
                auto pixels=gcnew array<Byte>(rw*rh*4);auto view=gcnew array<float>{static_cast<float>(camera->Yaw),static_cast<float>(camera->Pitch),static_cast<float>(camera->PanX),static_cast<float>(-camera->PanY),static_cast<float>(camera->FieldOfView),static_cast<float>(camera->Zoom)};
                auto error=gcnew StringBuilder(2048);if(!MetaHumanNative::odmh_capture_options(native_,surface_->Handle,rw,rh,view,mesh?1:0,topology?1:0,points?1:0,eyelashes?1:0,static_cast<float>(scale),pixels,pixels->Length,error,error->Capacity))throw gcnew InvalidOperationException(error->ToString());
                auto bitmap=gcnew Bitmap(rw,rh,Imaging::PixelFormat::Format32bppArgb);auto data=bitmap->LockBits(Rectangle(0,0,rw,rh),Imaging::ImageLockMode::WriteOnly,bitmap->PixelFormat);
                try{Marshal::Copy(pixels,0,data->Scan0,pixels->Length);}finally{bitmap->UnlockBits(data);}
                if(scale==1)return bitmap;
                auto result=gcnew Bitmap(width,height,Imaging::PixelFormat::Format32bppArgb);auto graphics=Graphics::FromImage(result);
                try{graphics->CompositingMode=Drawing2D::CompositingMode::SourceCopy;graphics->InterpolationMode=Drawing2D::InterpolationMode::HighQualityBicubic;graphics->PixelOffsetMode=Drawing2D::PixelOffsetMode::HighQuality;graphics->DrawImage(bitmap,Rectangle(0,0,width,height),0,0,rw,rh,GraphicsUnit::Pixel);}
                finally{delete graphics;delete bitmap;}return result;
            }
            catch(Exception^ error){Status="MetaHuman renderer: "+error->Message;return nullptr;}
            finally{System::Threading::Monitor::Exit(gate_);}
        }
    private:
        DateTime gpuRetryAt_;Object^ gate_;IntPtr native_;String^ path_;array<String^>^ names_;NativeWindow^ surface_;int paletteRevision_;
        bool UpdatePalette()
        {
            int revision=UI::OdysseyThemeManager::Revision;if(paletteRevision_==revision)return true;
            auto p=UI::OdysseyThemeManager::Palette;
            auto colors=gcnew array<int>{p->Viewport.ToArgb(),p->Wireframe.ToArgb(),p->Geometry.ToArgb(),p->MeshSurface.ToArgb(),p->MeshTeeth.ToArgb(),p->MeshIris.ToArgb(),p->MeshPupil.ToArgb(),p->MeshHighlight.ToArgb(),p->MeshTongue.ToArgb(),p->Playhead.ToArgb(),p->MeshLips.ToArgb()};
            auto error=gcnew StringBuilder(256);
            if(!MetaHumanNative::odmh_set_palette(native_,colors,colors->Length,error,error->Capacity)){HardwareRendering=false;RendererStatus="Viewport palette: "+error->ToString();return false;}
            paletteRevision_=revision;return true;
        }
        void Close(){Ready=false;HardwareRendering=false;paletteRevision_=-1;gpuRetryAt_=DateTime::MinValue;DetailLevelCount=0;if(native_!=IntPtr::Zero){MetaHumanNative::odmh_close(native_);native_=IntPtr::Zero;}}
    };
}}

#define NOMINMAX
#define WIN32_LEAN_AND_MEAN
#pragma managed(push, off)
#include <windows.h>
#include <d3d11.h>
#include <d2d1_1.h>
#include <dxgi.h>
#include <map>
#include <deque>
#include <cstdint>
#include <cstring>
#pragma comment(lib,"d3d11.lib")
#pragma comment(lib,"d2d1.lib")

namespace {
template<class T> void ReleaseArtworkInterface(T*& value){if(value){value->Release();value=nullptr;}}
struct ArtworkSource
{
    ID2D1Bitmap1* bitmap;
    uint64_t bytes;
};
// Access is serialized by the managed cache lock. D2D resources never cross
// devices, and no window DC is acquired or painted behind a control's paint pass.
class ArtworkDevice
{
    ID3D11Device* d3d_=nullptr;
    ID2D1Factory1* factory_=nullptr;
    ID2D1Device* device_=nullptr;
    ID2D1DeviceContext* context_=nullptr;
    std::map<int,ArtworkSource> sources_;
    std::deque<int> order_;
    uint64_t bytes_=0,renderCount_=0,retryAt_=0;
    static const uint64_t SourceLimit=32ULL*1024*1024;
    void Reset()
    {
        if(context_)context_->SetTarget(nullptr);
        for(auto& entry:sources_)ReleaseArtworkInterface(entry.second.bitmap);
        sources_.clear();order_.clear();bytes_=0;
        ReleaseArtworkInterface(context_);ReleaseArtworkInterface(device_);
        ReleaseArtworkInterface(factory_);ReleaseArtworkInterface(d3d_);
    }
public:
    ~ArtworkDevice(){Reset();}
    bool Ready()
    {
        if(context_)return true;
        if(GetTickCount64()<retryAt_)return false;
        retryAt_=GetTickCount64()+5000;
        HRESULT hr=D3D11CreateDevice(nullptr,D3D_DRIVER_TYPE_HARDWARE,nullptr,D3D11_CREATE_DEVICE_BGRA_SUPPORT,
            nullptr,0,D3D11_SDK_VERSION,&d3d_,nullptr,nullptr);
        if(FAILED(hr)){Reset();return false;}
        D2D1_FACTORY_OPTIONS options={};
        hr=D2D1CreateFactory(D2D1_FACTORY_TYPE_SINGLE_THREADED,__uuidof(ID2D1Factory1),&options,reinterpret_cast<void**>(&factory_));
        IDXGIDevice* dxgi=nullptr;
        if(SUCCEEDED(hr))hr=d3d_->QueryInterface(__uuidof(IDXGIDevice),reinterpret_cast<void**>(&dxgi));
        if(SUCCEEDED(hr))hr=factory_->CreateDevice(dxgi,&device_);
        ReleaseArtworkInterface(dxgi);
        if(SUCCEEDED(hr))hr=device_->CreateDeviceContext(D2D1_DEVICE_CONTEXT_OPTIONS_NONE,&context_);
        if(FAILED(hr)){Reset();return false;}
        context_->SetDpi(96,96);
        return true;
    }
    bool HasSource(int id){return sources_.find(id)!=sources_.end();}
    uint64_t Bytes()const{return bytes_;}
    uint64_t RenderCount()const{return renderCount_;}
    bool Render(int id,const void* pixels,unsigned int width,unsigned int height,unsigned int stride,
        int x,int y,int cropWidth,int cropHeight,int targetWidth,int targetHeight,int interpolation,void* output,int outputStride)
    {
        if(!Ready())return false;
        ID2D1Bitmap1* target=nullptr;
        ID2D1Bitmap1* readback=nullptr;
        ID2D1Bitmap1* pendingSource=nullptr;
        HRESULT hr=S_OK;
        try
        {
            auto found=sources_.find(id);
            if(found==sources_.end())
            {
                uint64_t sourceBytes=static_cast<uint64_t>(width)*height*4;
                if(!pixels||!width||!height||sourceBytes>SourceLimit)return false;
                while((bytes_+sourceBytes>SourceLimit||sources_.size()>=512)&&!order_.empty())
                {
                    auto oldest=sources_.find(order_.front());order_.pop_front();
                    if(oldest!=sources_.end()){bytes_-=oldest->second.bytes;ReleaseArtworkInterface(oldest->second.bitmap);sources_.erase(oldest);}
                }
                D2D1_BITMAP_PROPERTIES1 properties={};
                properties.pixelFormat={DXGI_FORMAT_B8G8R8A8_UNORM,D2D1_ALPHA_MODE_PREMULTIPLIED};
                properties.dpiX=96;properties.dpiY=96;properties.bitmapOptions=D2D1_BITMAP_OPTIONS_NONE;
                hr=context_->CreateBitmap(D2D1::SizeU(width,height),pixels,stride,&properties,&pendingSource);
                if(SUCCEEDED(hr))
                {
                    sources_[id]={pendingSource,sourceBytes};pendingSource=nullptr;
                    order_.push_back(id);bytes_+=sourceBytes;found=sources_.find(id);
                }
            }
            D2D1_BITMAP_PROPERTIES1 properties={};
            properties.pixelFormat={DXGI_FORMAT_B8G8R8A8_UNORM,D2D1_ALPHA_MODE_PREMULTIPLIED};
            properties.dpiX=96;properties.dpiY=96;
            properties.bitmapOptions=D2D1_BITMAP_OPTIONS_TARGET|D2D1_BITMAP_OPTIONS_CANNOT_DRAW;
            if(SUCCEEDED(hr))hr=context_->CreateBitmap(D2D1::SizeU(targetWidth,targetHeight),nullptr,0,&properties,&target);
            if(SUCCEEDED(hr))
            {
                context_->SetTarget(target);context_->SetTransform(D2D1::Matrix3x2F::Identity());
                context_->BeginDraw();context_->Clear(D2D1::ColorF(0,0,0,0));
                D2D1_RECT_F destination=D2D1::RectF(0,0,static_cast<float>(targetWidth),static_cast<float>(targetHeight));
                D2D1_RECT_F source=D2D1::RectF(static_cast<float>(x),static_cast<float>(y),static_cast<float>(x+cropWidth),static_cast<float>(y+cropHeight));
                D2D1_INTERPOLATION_MODE mode=interpolation==0?D2D1_INTERPOLATION_MODE_NEAREST_NEIGHBOR:
                    interpolation==1?D2D1_INTERPOLATION_MODE_LINEAR:D2D1_INTERPOLATION_MODE_HIGH_QUALITY_CUBIC;
                context_->DrawBitmap(found->second.bitmap,&destination,1,mode,&source,nullptr);
                hr=context_->EndDraw();context_->SetTarget(nullptr);
            }
            properties.bitmapOptions=D2D1_BITMAP_OPTIONS_CPU_READ|D2D1_BITMAP_OPTIONS_CANNOT_DRAW;
            if(SUCCEEDED(hr))hr=context_->CreateBitmap(D2D1::SizeU(targetWidth,targetHeight),nullptr,0,&properties,&readback);
            if(SUCCEEDED(hr))hr=readback->CopyFromBitmap(nullptr,target,nullptr);
            if(SUCCEEDED(hr))
            {
                D2D1_MAPPED_RECT mapped={};hr=readback->Map(D2D1_MAP_OPTIONS_READ,&mapped);
                if(SUCCEEDED(hr))
                {
                    for(int row=0;row<targetHeight;++row)
                        std::memcpy(static_cast<unsigned char*>(output)+static_cast<ptrdiff_t>(row)*outputStride,
                            mapped.bits+static_cast<size_t>(row)*mapped.pitch,static_cast<size_t>(targetWidth)*4);
                    hr=readback->Unmap();
                }
            }
        }
        catch(...){hr=E_FAIL;}
        ReleaseArtworkInterface(pendingSource);ReleaseArtworkInterface(readback);ReleaseArtworkInterface(target);
        if(FAILED(hr)){Reset();retryAt_=GetTickCount64()+5000;return false;}
        ++renderCount_;return true;
    }
};
// This mixed-mode executable enters through the CLR. Do not register a native
// function-static destructor with the executable CRT's on-exit table; the
// managed application lifetime below explicitly owns and releases the device.
ArtworkDevice* artworkDevice=nullptr;
ArtworkDevice& HardwareArtwork(){if(!artworkDevice)artworkDevice=new ArtworkDevice();return *artworkDevice;}
void ReleaseHardwareArtwork(){delete artworkDevice;artworkDevice=nullptr;}
}
#pragma managed(pop)

// Windows headers define names that collide with managed drawing/control APIs.
#undef DrawText
#undef GetObject
#undef CreateWindow
#undef GetCurrentTime
#undef MessageBox
#undef DeleteFile
#undef MoveFile
#undef CopyFile
#undef CreateFont
#undef GetClassName
#undef LoadImage
#undef GetMessage
#undef DispatchMessage
#include "OdysseyArtworkRenderer.h"
using namespace System::Collections::Generic;
using namespace System::Drawing::Drawing2D;
using namespace System::Drawing::Imaging;
using namespace System::Runtime::CompilerServices;
using namespace System::Threading;
namespace OdysseyLipSync { namespace UI {
ref class ArtworkIdentity sealed
{
public:
    ArtworkIdentity(int value){Value=value;}
    int Value;
};
ref class ArtworkCache abstract sealed
{
private:
    static ArtworkCache()
    {
        AppDomain::CurrentDomain->ProcessExit+=gcnew EventHandler(&ArtworkCache::Shutdown);
        AppDomain::CurrentDomain->DomainUnload+=gcnew EventHandler(&ArtworkCache::Shutdown);
    }
public:
    static Object^ Gate=gcnew Object();
    static ConditionalWeakTable<Image^,ArtworkIdentity^>^ Identities=gcnew ConditionalWeakTable<Image^,ArtworkIdentity^>();
    static Dictionary<String^,Bitmap^>^ Results=gcnew Dictionary<String^,Bitmap^>();
    static Queue<String^>^ Order=gcnew Queue<String^>();
    static int NextIdentity=0;
    static Int64 Bytes=0;
    literal Int64 Limit=32LL*1024*1024;
private:
    static void Shutdown(Object^,EventArgs^)
    {
        Monitor::Enter(Gate);
        try
        {
            for each(Bitmap^ bitmap in Results->Values)delete bitmap;
            Results->Clear();Order->Clear();Bytes=0;ReleaseHardwareArtwork();
        }
        finally{Monitor::Exit(Gate);}
    }
};
static Bitmap^ ArtworkPremultiplied(Image^ image)
{
    auto bitmap=gcnew Bitmap(image->Width,image->Height,PixelFormat::Format32bppPArgb);
    auto graphics=Graphics::FromImage(bitmap);
    try
    {
        graphics->CompositingMode=CompositingMode::SourceCopy;
        graphics->DrawImage(image,System::Drawing::Rectangle(0,0,image->Width,image->Height),System::Drawing::Rectangle(0,0,image->Width,image->Height),GraphicsUnit::Pixel);
    }
    finally{delete graphics;}
    return bitmap;
}
static bool ArtworkHardware(Bitmap^ result,Image^ image,int id,System::Drawing::Rectangle source,int interpolation)
{
    if(static_cast<Int64>(image->Width)*image->Height*4>32LL*1024*1024)return false;
    if(!HardwareArtwork().Ready())return false;
    Bitmap^ upload=nullptr;BitmapData^ input=nullptr;BitmapData^ output=nullptr;
    try
    {
        if(!HardwareArtwork().HasSource(id))
        {
            upload=ArtworkPremultiplied(image);
            input=upload->LockBits(System::Drawing::Rectangle(0,0,upload->Width,upload->Height),ImageLockMode::ReadOnly,PixelFormat::Format32bppPArgb);
        }
        output=result->LockBits(System::Drawing::Rectangle(0,0,result->Width,result->Height),ImageLockMode::WriteOnly,PixelFormat::Format32bppPArgb);
        return HardwareArtwork().Render(id,input==nullptr?nullptr:input->Scan0.ToPointer(),image->Width,image->Height,input==nullptr?0:input->Stride,
            source.X,source.Y,source.Width,source.Height,result->Width,result->Height,interpolation,output->Scan0.ToPointer(),output->Stride);
    }
    finally
    {
        if(output!=nullptr)result->UnlockBits(output);
        if(input!=nullptr)upload->UnlockBits(input);
        delete upload;
    }
}
void OdysseyArtworkRenderer::DrawImage(Graphics^ graphics,Image^ image,System::Drawing::Rectangle destination,System::Drawing::Rectangle source)
{
    if(graphics==nullptr||image==nullptr||destination.Width<=0||destination.Height<=0||source.Width<=0||source.Height<=0)return;
    Int64 size=static_cast<Int64>(destination.Width)*destination.Height*4;
    // Very large/transient surfaces remain on the normal paint path and cannot
    // evict the component cache or create oversized device textures.
    if(size>8LL*1024*1024||destination.Width>8192||destination.Height>8192||
        source.X<0||source.Y<0||source.Right>image->Width||source.Bottom>image->Height)
    {graphics->DrawImage(image,destination,source,GraphicsUnit::Pixel);return;}
    Monitor::Enter(ArtworkCache::Gate);
    try
    {
        ArtworkIdentity^ identity;
        if(!ArtworkCache::Identities->TryGetValue(image,identity))
        {identity=gcnew ArtworkIdentity(++ArtworkCache::NextIdentity);ArtworkCache::Identities->Add(image,identity);}
        auto interpolation=graphics->InterpolationMode;
        int hardwareMode=interpolation==InterpolationMode::NearestNeighbor?0:
            interpolation==InterpolationMode::HighQualityBicubic||interpolation==InterpolationMode::HighQualityBilinear||interpolation==InterpolationMode::Bicubic?2:1;
        String^ key=String::Format("{0}:{1},{2},{3},{4}:{5},{6}:{7}:{8}",gcnew array<Object^>{identity->Value,source.X,source.Y,source.Width,source.Height,destination.Width,destination.Height,static_cast<int>(interpolation),static_cast<int>(graphics->PixelOffsetMode)});
        Bitmap^ result;
        if(!ArtworkCache::Results->TryGetValue(key,result))
        {
            result=gcnew Bitmap(destination.Width,destination.Height,PixelFormat::Format32bppPArgb);
            try
            {
                if(!ArtworkHardware(result,image,identity->Value,source,hardwareMode))
                {
                    auto raster=Graphics::FromImage(result);
                    try
                    {
                        raster->CompositingMode=CompositingMode::SourceCopy;
                        raster->InterpolationMode=interpolation;
                        raster->PixelOffsetMode=graphics->PixelOffsetMode;
                        raster->DrawImage(image,System::Drawing::Rectangle(0,0,result->Width,result->Height),source,GraphicsUnit::Pixel);
                    }
                    finally{delete raster;}
                }
                while(ArtworkCache::Order->Count>0&&(ArtworkCache::Bytes+size>ArtworkCache::Limit||ArtworkCache::Results->Count>=768))
                {
                    String^ oldest=ArtworkCache::Order->Dequeue();Bitmap^ previous=ArtworkCache::Results[oldest];
                    ArtworkCache::Bytes-=static_cast<Int64>(previous->Width)*previous->Height*4;
                    ArtworkCache::Results->Remove(oldest);delete previous;
                }
                ArtworkCache::Results->Add(key,result);ArtworkCache::Order->Enqueue(key);ArtworkCache::Bytes+=size;
            }
            catch(...){delete result;throw;}
        }
        // The caller's transform, clip and compositing mode remain in force.
        graphics->DrawImage(result,destination,System::Drawing::Rectangle(0,0,result->Width,result->Height),GraphicsUnit::Pixel);
    }
    finally{Monitor::Exit(ArtworkCache::Gate);}
}
String^ OdysseyArtworkRenderer::Backend::get()
{
    Monitor::Enter(ArtworkCache::Gate);
    try{return HardwareArtwork().Ready()?"Direct2D hardware resampling; cached GDI+ composition":"GDI+ cached composition (hardware unavailable)";}
    finally{Monitor::Exit(ArtworkCache::Gate);}
}
Int64 OdysseyArtworkRenderer::HardwareRenderCount::get()
{
    Monitor::Enter(ArtworkCache::Gate);try{return static_cast<Int64>(HardwareArtwork().RenderCount());}finally{Monitor::Exit(ArtworkCache::Gate);}
}
Int64 OdysseyArtworkRenderer::CacheBytes::get()
{
    Monitor::Enter(ArtworkCache::Gate);try{return ArtworkCache::Bytes+static_cast<Int64>(HardwareArtwork().Bytes());}finally{Monitor::Exit(ArtworkCache::Gate);}
}
Int64 OdysseyArtworkRenderer::GraphicsCacheBytes::get()
{
    Monitor::Enter(ArtworkCache::Gate);try{return static_cast<Int64>(HardwareArtwork().Bytes());}finally{Monitor::Exit(ArtworkCache::Gate);}
}
Int64 OdysseyArtworkRenderer::MemoryCacheBytes::get()
{
    Monitor::Enter(ArtworkCache::Gate);try{return ArtworkCache::Bytes;}finally{Monitor::Exit(ArtworkCache::Gate);}
}
}}

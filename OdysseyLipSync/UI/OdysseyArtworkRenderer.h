#pragma once
using namespace System;
using namespace System::Drawing;
namespace OdysseyLipSync { namespace UI {
/// <summary>Hardware asset resampling, then bounded premultiplied RAM reuse for WinForms composition.</summary>
public ref class OdysseyArtworkRenderer abstract sealed
{
public:
    static void DrawImage(Graphics^ graphics,Image^ image,System::Drawing::Rectangle destination,System::Drawing::Rectangle source);
    static property String^ Backend { String^ get(); }
    static property Int64 HardwareRenderCount { Int64 get(); }
    /// <summary>Combined resident GPU source and RAM result cache bytes.</summary>
    static property Int64 CacheBytes { Int64 get(); }
    static property Int64 GraphicsCacheBytes { Int64 get(); }
    static property Int64 MemoryCacheBytes { Int64 get(); }
};
}}

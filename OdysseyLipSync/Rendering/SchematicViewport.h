#pragma once
using namespace System;
using namespace System::Drawing;
using namespace System::Collections::Generic;
namespace OdysseyLipSync { namespace Rendering {
    public value struct SchematicPoint
    {
        double X,Y,Z;
        SchematicPoint(double x,double y,double z):X(x),Y(y),Z(z){}
    };
    // Head-local units, +X character left, +Y down, +Z towards the viewer.
    // The origin is the head centre between the ears, behind the nose.
    public ref class SchematicCamera sealed
    {
    public:
        double Yaw,Pitch,PanX,PanY,FieldOfView,Zoom;
        SchematicCamera(){Reset();}
        void Reset(){Yaw=Pitch=PanX=PanY=0;FieldOfView=40;Zoom=1;}
        void PreviewPose(){Reset();Yaw=-.65;Pitch=.04;PanY=.01;FieldOfView=32;Zoom=1.55;}
        void Orbit(double x,double y){Yaw+=x*.01;Pitch=Math::Max(-1.45,Math::Min(1.45,Pitch+y*.01));}
        void Pan(double x,double y,int width,int height){double extent=Math::Max(1,Math::Min(width,height));PanX+=x/extent;PanY+=y/extent;}
        void Lens(int delta){FieldOfView=Math::Max(15.0,Math::Min(90.0,FieldOfView-delta/120.0*2));}
        static SchematicPoint Rotate(SchematicPoint p,double yaw,double pitch,double roll)
        {
            double x=p.X*Math::Cos(yaw)+p.Z*Math::Sin(yaw),z=-p.X*Math::Sin(yaw)+p.Z*Math::Cos(yaw);
            double y=p.Y*Math::Cos(pitch)-z*Math::Sin(pitch);z=p.Y*Math::Sin(pitch)+z*Math::Cos(pitch);
            return SchematicPoint(x*Math::Cos(roll)-y*Math::Sin(roll),x*Math::Sin(roll)+y*Math::Cos(roll),z);
        }
        PointF Project(SchematicPoint p,int width,int height)
        {
            p=Rotate(p,Yaw,Pitch,0);double extent=Math::Max(1,Math::Min(width-20,height-54));
            double focal=extent/(2*Math::Tan(FieldOfView*Math::PI/360));double distance=2/Zoom;
            double depth=Math::Max(.15,distance-p.Z);
            return PointF(static_cast<float>(width*.5+PanX*extent+p.X*focal/depth),static_cast<float>(height*.47+PanY*extent+p.Y*focal/depth));
        }
    };
    public ref class SchematicGeometry abstract sealed
    {
    public:
        static double Value(Dictionary<String^,double>^ c,String^ key)
        {double v;return c!=nullptr&&c->TryGetValue(key,v)&&!Double::IsNaN(v)&&!Double::IsInfinity(v)?Math::Max(0.0,Math::Min(1.0,v)):0;}
        static double Head(Dictionary<String^,double>^ c,String^ a,String^ b)
        {return Value(c,"ODYSSEY_head_"+a)-Value(c,"ODYSSEY_head_"+b);}
        static SchematicPoint Transform(SchematicPoint p,Dictionary<String^,double>^ c,double weight)
        {
            // Same 45 degree yaw, 30 degree pitch, 25 degree roll and .2
            // reference-length position envelope as OdysseyHeadMotion::FromControls.
            p=SchematicCamera::Rotate(p,Head(c,"HeadDirection_Lookleft","HeadDirection_Lookright")*Math::PI/4*weight,
                Head(c,"HeadDirection_Lookup","HeadDirection_Lookdown")*Math::PI/6*weight,
                Head(c,"HeadAngle_Tiltleft","HeadAngle_Tiltright")*Math::PI*25/180*weight);
            p.X+=Head(c,"HeadPosition_Left","HeadPosition_Right")*.2*weight;
            p.Y-=Head(c,"HeadPosition_Up","HeadPosition_Down")*.2*weight;
            p.Z+=Head(c,"HeadPosition_Forward","HeadPosition_Back")*.2*weight;return p;
        }
        static SchematicPoint Face(PointF p)
        {
            double z=.30*Math::Sqrt(Math::Max(.015,1-p.X*p.X/(.36*.36)-p.Y*p.Y/(.5*.5)));
            return SchematicPoint(p.X,p.Y,z+.012);
        }
    };
}}

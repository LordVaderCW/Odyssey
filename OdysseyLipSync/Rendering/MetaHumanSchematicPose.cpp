#include "MetaHumanSchematicPose.h"
namespace OdysseyLipSync { namespace Rendering {
    namespace {
        float Value(Dictionary<String^,double>^ values,String^ stem,String^ side) { double value;return values->TryGetValue("CTRL_expressions_"+stem+side,value)?static_cast<float>(Math::Max(0.0,Math::Min(1.0,value))):0; }
    }
    Dictionary<String^,PointF>^ MetaHumanSchematicPose::Sample(Dictionary<String^,double>^ controls)
    {
        auto points=gcnew Dictionary<String^,PointF>();
        for each(String^ side in gcnew array<String^>{"L","R"})
        {
            float sign=side=="L"?1.0f:-1.0f, x=sign*.17f, y=-.11f;
            float blink=Value(controls,"eyeBlink",side), wide=Value(controls,"eyeWiden",side)*(1-blink);
            float squint=Value(controls,"eyeSquintInner",side), cheek=Value(controls,"eyeCheekRaise",side), relax=Value(controls,"eyeRelax",side);
            float upper=Math::Max(.002f,.045f+.035f*wide-.028f*relax-.014f*squint)*(1-blink);
            float lower=Math::Max(.002f,.035f+.01f*wide-.02f*cheek-.018f*squint)*(1-blink);
            String^ prefix="FACIAL_"+side+"_";
            points[prefix+"Eye"]=PointF(x,y);
            points[prefix+"Pupil"]=PointF(x+.027f*(Value(controls,"eyeLookLeft",side)-Value(controls,"eyeLookRight",side)),y+.024f*(Value(controls,"eyeLookDown",side)-Value(controls,"eyeLookUp",side)));
            points[prefix+"EyeCornerInner"]=PointF(x-sign*.075f,y);
            points[prefix+"EyeCornerOuter"]=PointF(x+sign*.075f,y);
            points[prefix+"EyelidUpperA"]=PointF(x-sign*.033f,y-upper);
            points[prefix+"EyelidUpperB"]=PointF(x+sign*.033f,y-upper);
            points[prefix+"EyelidLowerA"]=PointF(x-sign*.033f,y+lower);
            points[prefix+"EyelidLowerB"]=PointF(x+sign*.033f,y+lower);
            float inner=Value(controls,"browRaiseIn",side), outer=Value(controls,"browRaiseOuter",side), down=Value(controls,"browDown",side);
            float lateral=sign*.025f*Value(controls,"browLateral",side);
            points[prefix+"ForeheadIn"]=PointF(x-sign*.07f+lateral,-.23f-.09f*inner+.065f*down);
            points[prefix+"ForeheadMid"]=PointF(x+lateral,-.26f-.05f*(inner+outer)+.045f*down);
            points[prefix+"ForeheadOut"]=PointF(x+sign*.085f+lateral,-.23f-.10f*outer+.02f*down);
        }
        return points;
    }
}}

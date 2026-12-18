// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyFaceRegionMaterial.h"
#include "UObject/Package.h"
#include "Materials/Material.h"
#include "Materials/MaterialExpressionVertexColor.h"
#include "Materials/MaterialExpressionScalarParameter.h"
#include "Materials/MaterialExpressionConstant.h"
#include "Materials/MaterialExpressionConstant3Vector.h"
#include "Materials/MaterialExpressionIf.h"
#include "Materials/MaterialExpressionVertexInterpolator.h"
#include "Materials/MaterialExpressionLinearInterpolate.h"
#include "Materials/MaterialExpressionMultiply.h"
#include "Materials/MaterialExpressionVertexNormalWS.h"

UMaterial* CreateOdysseyFaceRegionMaterial(bool Wire)
{
    auto* Material=NewObject<UMaterial>(GetTransientPackage(),NAME_None,RF_Transient);
    auto Add=[Material](UMaterialExpression* Expression){Material->GetExpressionCollection().AddExpression(Expression);};
    auto* Vertex=NewObject<UMaterialExpressionVertexColor>(Material);Add(Vertex);
    auto* Hover=NewObject<UMaterialExpressionScalarParameter>(Material);Add(Hover);
    Hover->ParameterName=TEXT("HoverRegion");Hover->DefaultValue=0;
    auto* Zero=NewObject<UMaterialExpressionConstant>(Material);Add(Zero);Zero->R=0;
    auto* One=NewObject<UMaterialExpressionConstant>(Material);Add(One);One->R=1;
    auto* Equal=NewObject<UMaterialExpressionIf>(Material);Add(Equal);
    Equal->A.Connect(4,Vertex);Equal->B.Connect(0,Hover);Equal->EqualsThreshold=.001f;
    Equal->AEqualsB.Connect(0,One);Equal->AGreaterThanB.Connect(0,Zero);Equal->ALessThanB.Connect(0,Zero);
    // Compare IDs per vertex; interpolating IDs before comparison would create false stripes.
    auto* Mask=NewObject<UMaterialExpressionVertexInterpolator>(Material);Add(Mask);Mask->Input.Connect(0,Equal);
    auto* Yellow=NewObject<UMaterialExpressionConstant3Vector>(Material);Add(Yellow);Yellow->Constant=FLinearColor(1,1,0);
    auto* Blend=NewObject<UMaterialExpressionLinearInterpolate>(Material);Add(Blend);
    Blend->A.Connect(0,Vertex);Blend->B.Connect(0,Yellow);Blend->Alpha.Connect(0,Mask);
    auto* Intensity=NewObject<UMaterialExpressionMultiply>(Material);Add(Intensity);
    Intensity->A.Connect(0,Blend);Intensity->ConstB=Wire?1.f:.12f;
    Material->GetEditorOnlyData()->EmissiveColor.Connect(0,Intensity);
    if(Wire)
    {
        auto* Normal=NewObject<UMaterialExpressionVertexNormalWS>(Material);Add(Normal);
        auto* Offset=NewObject<UMaterialExpressionMultiply>(Material);Add(Offset);
        Offset->A.Connect(0,Normal);Offset->ConstB=.02f;
        Material->GetEditorOnlyData()->WorldPositionOffset.Connect(0,Offset);
    }
    if(Wire){Material->BlendMode=BLEND_Translucent;Material->GetEditorOnlyData()->Opacity.Constant=1.f;}
    Material->Wireframe=Wire;Material->bUsedWithSkeletalMesh=true;
    Material->SetShadingModel(MSM_Unlit);Material->PostEditChange();return Material;
}

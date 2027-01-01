// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
// Included after the DNA model types. Geometry, deformation and presentation stay
// on the hardware device. Readback is exposed only to the regression verifier.
struct ViewportPalette {
 enum Role {Background,Wire,Feature,SurfaceColor,Teeth,Iris,Pupil,Highlight,Tongue,Point,Lips,Count};
 V colors[Count]={{8/255.f,36/255.f,55/255.f},{140/255.f,165/255.f,184/255.f},{64/255.f,191/255.f,239/255.f},{223/255.f,168/255.f,137/255.f},{204/255.f,208/255.f,191/255.f},{50/255.f,135/255.f,137/255.f},{4/255.f,6/255.f,8/255.f},{235/255.f,240/255.f,232/255.f},{191/255.f,106/255.f,118/255.f},{229/255.f,185/255.f,92/255.f},{188/255.f,83/255.f,88/255.f}};
 V wire(const Surface& surface)const {
  // Keep the DNA's identifying surface accents, tinting them by the editable role.
  const bool feature=surface.eye||surface.name.find("eye")!=std::string::npos;
  const V tint=colors[feature?Feature:Wire],base=feature?V{64/255.f,191/255.f,239/255.f}:V{140/255.f,165/255.f,184/255.f};
  return {std::min(1.f,surface.wire.x*tint.x/base.x),std::min(1.f,surface.wire.y*tint.y/base.y),std::min(1.f,surface.wire.z*tint.z/base.z)};
 }
 V material(const Surface& surface)const {return colors[surface.name.find("teeth")!=std::string::npos?Teeth:surface.name.find("tongue")!=std::string::npos?Tongue:SurfaceColor];}
};
struct GpuViewport {
 template<class T> using Ptr=Microsoft::WRL::ComPtr<T>;
 struct Buffer {Ptr<ID3D11Buffer> data;Ptr<ID3D11ShaderResourceView> view;Ptr<ID3D11UnorderedAccessView> output;UINT count=0;};
 struct Range {unsigned start,count;};
 struct Weight {unsigned joint;float amount;};
 struct Morph {unsigned channel;V offset;};
 struct Matrix {float rows[12];};
 struct Geometry {Buffer bind,ranges,weights,morphRanges,morphs,adjRanges,adjacency,triangles,edges,uv,positions,normals;unsigned revision=~0u;};
 struct Constants {DirectX::XMFLOAT4X4 transform;float pivot[4];float color[4];unsigned count,mode,eye,pad;float iris[4],pupil[4],highlight[4],lips[4];};
 Ptr<ID3D11Device> device;Ptr<ID3D11DeviceContext> context;Ptr<IDXGISwapChain> swap;
 Ptr<ID3D11RenderTargetView> target;Ptr<ID3D11DepthStencilView> depth;
 Ptr<ID3D11Texture2D> backBuffer,multisampleColor;UINT samples=1;
 Ptr<ID3D11ComputeShader> deform,normals;Ptr<ID3D11VertexShader> vertex;Ptr<ID3D11PixelShader> pixel;
 Ptr<ID3D11Buffer> constants;Ptr<ID3D11RasterizerState> raster;
 Ptr<ID3D11BlendState> depthOnly,lineBlend;Ptr<ID3D11DepthStencilState> lineDepth;
 Buffer matrices,shapeWeights,jointPoints;std::vector<std::vector<Geometry>> levels;
 HWND window=nullptr;int width=0,height=0;unsigned poseRevision=~0u;std::string adapter;unsigned long long frames=0;HRESULT presentStatus=S_OK;
 static void check(HRESULT result,const char* operation){if(FAILED(result))throw std::runtime_error(std::string(operation)+" ("+std::to_string(static_cast<unsigned>(result))+")");}
 static constexpr const char* shader=R"HLSL(
cbuffer Frame : register(b0) {float4x4 transform;float4 pivot;float4 color;uint count;uint mode;uint eye;uint padding;float4 iris;float4 pupil;float4 highlight;float4 lips;}
struct Range {uint start;uint count;};struct Weight {uint joint;float amount;};struct Morph {uint channel;float3 offset;};
struct Matrix {float4 row0;float4 row1;float4 row2;};
StructuredBuffer<float3> bindPose:register(t0);StructuredBuffer<Range> influences:register(t1);
StructuredBuffer<Weight> weights:register(t2);StructuredBuffer<Range> morphRanges:register(t3);
StructuredBuffer<Morph> morphs:register(t4);StructuredBuffer<Matrix> joints:register(t5);
StructuredBuffer<float> shapeWeights:register(t6);RWStructuredBuffer<float3> result:register(u0);
[numthreads(128,1,1)] void Deform(uint id:SV_DispatchThreadID) {
 if(id>=count)return;float3 p=bindPose[id];Range r=morphRanges[id];
 for(uint i=0;i<r.count;++i){Morph m=morphs[r.start+i];p+=m.offset*shapeWeights[m.channel];}
 r=influences[id];float3 v=r.count==0?p:float3(0,0,0);
 for(uint j=0;j<r.count;++j){Weight w=weights[r.start+j];Matrix m=joints[w.joint];float4 q=float4(p,1);v+=float3(dot(m.row0,q),dot(m.row1,q),dot(m.row2,q))*w.amount;}
 result[id]=(v-pivot.xyz)*pivot.w;
}
StructuredBuffer<float3> positions:register(t0);StructuredBuffer<Range> adjacent:register(t1);
StructuredBuffer<uint> faces:register(t2);Buffer<uint> indices:register(t3);
[numthreads(128,1,1)] void Normals(uint id:SV_DispatchThreadID) {
 if(id>=count)return;float3 n=0;Range r=adjacent[id];for(uint i=0;i<r.count;++i){uint f=faces[r.start+i]*3;float3 a=positions[indices[f]],b=positions[indices[f+1]],c=positions[indices[f+2]];n+=cross(b-a,c-a);}
 result[id]=dot(n,n)>1e-20?normalize(n):float3(0,0,1);
}
StructuredBuffer<float3> vertexPositions:register(t0);StructuredBuffer<float3> vertexNormals:register(t1);StructuredBuffer<float2> uv:register(t2);
struct Out {float4 position:SV_Position;float3 normal:NORMAL;float2 uv:TEXCOORD0;};
Out Vertex(uint id:SV_VertexID){Out o;o.position=mul(float4(vertexPositions[id],1),transform);o.normal=mode==2?float3(0,0,1):vertexNormals[id];o.uv=eye!=0?uv[id]:float2(0,0);return o;}
float4 Pixel(Out i):SV_Target {
 if(mode!=0)return color;float light=.28+.72*abs(dot(normalize(i.normal),normalize(float3(-.6,.7,1))));float3 surface=color.rgb;
 if(eye==2)surface=lerp(surface,lips.rgb,i.uv.x);
 else if(eye==1){float2 p=i.uv-.5;float r=length(p);surface=highlight.rgb;if(r<.23){float fibre=.5+.5*sin(atan2(p.y,p.x)*73+sin(r*180)*2);surface=iris.rgb*(.57+.43*fibre);if(r>.21)surface*=.45;if(r<.09)surface=pupil.rgb;}}
 return float4(surface*light,1);
}
)HLSL";
 Ptr<ID3DBlob> compile(const char* entry,const char* profile){Ptr<ID3DBlob> code,error;HRESULT hr=D3DCompile(shader,strlen(shader),"Odyssey DNA GPU",nullptr,nullptr,entry,profile,D3DCOMPILE_OPTIMIZATION_LEVEL3,0,&code,&error);if(FAILED(hr))throw std::runtime_error(error?static_cast<const char*>(error->GetBufferPointer()):"Cannot compile the DNA GPU shader.");return code;}
 void initialize(HWND handle,size_t jointCount,size_t shapeCount) {
  window=handle;D3D_FEATURE_LEVEL feature;
  const D3D_FEATURE_LEVEL requested[]={D3D_FEATURE_LEVEL_11_0};
  check(D3D11CreateDevice(nullptr,D3D_DRIVER_TYPE_HARDWARE,nullptr,D3D11_CREATE_DEVICE_BGRA_SUPPORT,requested,1,D3D11_SDK_VERSION,&device,&feature,&context),"Hardware Direct3D 11 preview unavailable");
  Ptr<IDXGIDevice> dxgi;check(device.As(&dxgi),"DXGI device");Ptr<IDXGIAdapter> gpu;check(dxgi->GetAdapter(&gpu),"GPU adapter");DXGI_ADAPTER_DESC description{};gpu->GetDesc(&description);adapter=utf8(description.Description);if(!adapter.empty()&&adapter.back()=='\0')adapter.pop_back();
  Ptr<IDXGIFactory> factory;check(gpu->GetParent(IID_PPV_ARGS(&factory)),"DXGI factory");
  DXGI_SWAP_CHAIN_DESC desc{};desc.BufferDesc.Format=DXGI_FORMAT_B8G8R8A8_UNORM;desc.SampleDesc.Count=1;desc.BufferUsage=DXGI_USAGE_RENDER_TARGET_OUTPUT;desc.BufferCount=2;desc.OutputWindow=handle;desc.Windowed=TRUE;desc.SwapEffect=DXGI_SWAP_EFFECT_FLIP_SEQUENTIAL;
  check(factory->CreateSwapChain(device.Get(),&desc,&swap),"GPU preview swap chain");factory->MakeWindowAssociation(handle,DXGI_MWA_NO_ALT_ENTER);
  auto d=compile("Deform","cs_5_0"),n=compile("Normals","cs_5_0"),v=compile("Vertex","vs_5_0"),p=compile("Pixel","ps_5_0");
  check(device->CreateComputeShader(d->GetBufferPointer(),d->GetBufferSize(),nullptr,&deform),"GPU skinning shader");check(device->CreateComputeShader(n->GetBufferPointer(),n->GetBufferSize(),nullptr,&normals),"GPU normals shader");
  check(device->CreateVertexShader(v->GetBufferPointer(),v->GetBufferSize(),nullptr,&vertex),"GPU vertex shader");check(device->CreatePixelShader(p->GetBufferPointer(),p->GetBufferSize(),nullptr,&pixel),"GPU pixel shader");
  D3D11_BUFFER_DESC cb{};cb.ByteWidth=sizeof(Constants);cb.BindFlags=D3D11_BIND_CONSTANT_BUFFER;check(device->CreateBuffer(&cb,nullptr,&constants),"GPU camera constants");
  // The flip-model swap chain stays single-sampled. Render both the depth
  // prepass and the wireframe at the same sample locations, then resolve.
  for(UINT candidate: {4u,2u}){UINT colorQuality=0,depthQuality=0;
   if(SUCCEEDED(device->CheckMultisampleQualityLevels(DXGI_FORMAT_B8G8R8A8_UNORM,candidate,&colorQuality))&&
      SUCCEEDED(device->CheckMultisampleQualityLevels(DXGI_FORMAT_D24_UNORM_S8_UINT,candidate,&depthQuality))&&colorQuality&&depthQuality){samples=candidate;break;}}
  D3D11_RASTERIZER_DESC rs{};rs.FillMode=D3D11_FILL_SOLID;rs.CullMode=D3D11_CULL_NONE;rs.DepthClipEnable=TRUE;rs.MultisampleEnable=samples>1;rs.AntialiasedLineEnable=samples==1;check(device->CreateRasterizerState(&rs,&raster),"GPU rasterizer");
  D3D11_BLEND_DESC bd{};bd.RenderTarget[0].RenderTargetWriteMask=0;check(device->CreateBlendState(&bd,&depthOnly),"GPU depth prepass");
  auto& blend=bd.RenderTarget[0];blend.RenderTargetWriteMask=D3D11_COLOR_WRITE_ENABLE_ALL;blend.BlendEnable=TRUE;
  blend.SrcBlend=D3D11_BLEND_SRC_ALPHA;blend.DestBlend=D3D11_BLEND_INV_SRC_ALPHA;blend.BlendOp=D3D11_BLEND_OP_ADD;
  blend.SrcBlendAlpha=D3D11_BLEND_ONE;blend.DestBlendAlpha=D3D11_BLEND_ZERO;blend.BlendOpAlpha=D3D11_BLEND_OP_ADD;
  check(device->CreateBlendState(&bd,&lineBlend),"GPU line coverage blend");
  D3D11_DEPTH_STENCIL_DESC ds{};ds.DepthEnable=TRUE;ds.DepthWriteMask=D3D11_DEPTH_WRITE_MASK_ZERO;ds.DepthFunc=D3D11_COMPARISON_LESS_EQUAL;check(device->CreateDepthStencilState(&ds,&lineDepth),"GPU wire depth");
  matrices=buffer(sizeof(Matrix),jointCount,nullptr);shapeWeights=buffer(sizeof(float),std::max<size_t>(1,shapeCount),nullptr);jointPoints=buffer(sizeof(V),jointCount,nullptr);
 }
 Buffer buffer(UINT stride,size_t count,const void* initial,bool output=false,bool index=false) {
  Buffer b;b.count=static_cast<UINT>(count);D3D11_BUFFER_DESC desc{};desc.ByteWidth=stride*static_cast<UINT>(std::max<size_t>(1,count));desc.Usage=D3D11_USAGE_DEFAULT;
  desc.BindFlags=D3D11_BIND_SHADER_RESOURCE|(output?D3D11_BIND_UNORDERED_ACCESS:0)|(index?D3D11_BIND_INDEX_BUFFER:0);
  // Index data also needs a structured shader view for the normal adjacency pass.
  if(!index){desc.MiscFlags=D3D11_RESOURCE_MISC_BUFFER_STRUCTURED;desc.StructureByteStride=stride;}
  D3D11_SUBRESOURCE_DATA data{};data.pSysMem=count?initial:nullptr;
  check(device->CreateBuffer(&desc,data.pSysMem?&data:nullptr,&b.data),"GPU geometry buffer");
  D3D11_SHADER_RESOURCE_VIEW_DESC srv{};srv.ViewDimension=D3D11_SRV_DIMENSION_BUFFER;srv.Format=index?DXGI_FORMAT_R32_UINT:DXGI_FORMAT_UNKNOWN;srv.Buffer.NumElements=static_cast<UINT>(std::max<size_t>(1,count));check(device->CreateShaderResourceView(b.data.Get(),&srv,&b.view),"GPU geometry view");
  if(output){D3D11_UNORDERED_ACCESS_VIEW_DESC u{};u.ViewDimension=D3D11_UAV_DIMENSION_BUFFER;u.Format=DXGI_FORMAT_UNKNOWN;u.Buffer.NumElements=static_cast<UINT>(std::max<size_t>(1,count));check(device->CreateUnorderedAccessView(b.data.Get(),&u,&b.output),"GPU deformation output");}return b;
 }
 void upload(const std::vector<std::vector<Surface>>& source) {
  levels.resize(source.size());for(size_t l=0;l<source.size();++l){levels[l].resize(source[l].size());for(size_t s=0;s<source[l].size();++s){auto& g=levels[l][s];const auto& surface=source[l][s];size_t count=surface.vertices.size();
   std::vector<V> bind(count);std::vector<Range> weightsRange(count),morphRange(count),adjRange(count);std::vector<Weight> weights;std::vector<Morph> morphs;std::vector<unsigned> adjacency;
   std::vector<std::vector<Morph>> perVertex(count);std::vector<std::vector<unsigned>> perFace(count);
   for(const auto& shape:surface.shapes)for(const auto& d:shape.deltas)perVertex[d.vertex].push_back({shape.channel,d.offset});
   for(size_t i=0;i<surface.triangles.size();++i)perFace[surface.triangles[i]].push_back(static_cast<unsigned>(i/3));
   for(size_t i=0;i<count;++i){bind[i]=surface.vertices[i].bind;weightsRange[i]={static_cast<unsigned>(weights.size()),static_cast<unsigned>(surface.vertices[i].weights.size())};for(auto w:surface.vertices[i].weights)weights.push_back({w.joint,w.weight});morphRange[i]={static_cast<unsigned>(morphs.size()),static_cast<unsigned>(perVertex[i].size())};morphs.insert(morphs.end(),perVertex[i].begin(),perVertex[i].end());adjRange[i]={static_cast<unsigned>(adjacency.size()),static_cast<unsigned>(perFace[i].size())};adjacency.insert(adjacency.end(),perFace[i].begin(),perFace[i].end());}
   g.bind=buffer(sizeof(V),count,bind.data());g.ranges=buffer(sizeof(Range),count,weightsRange.data());g.weights=buffer(sizeof(Weight),weights.size(),weights.data());g.morphRanges=buffer(sizeof(Range),count,morphRange.data());g.morphs=buffer(sizeof(Morph),morphs.size(),morphs.data());g.adjRanges=buffer(sizeof(Range),count,adjRange.data());g.adjacency=buffer(sizeof(unsigned),adjacency.size(),adjacency.data());
   g.triangles=buffer(sizeof(unsigned),surface.triangles.size(),surface.triangles.data(),false,true);g.edges=buffer(sizeof(unsigned),surface.edges.size(),surface.edges.data(),false,true);g.uv=buffer(sizeof(UV),surface.materialUV.size(),surface.materialUV.data());g.positions=buffer(sizeof(V),count,nullptr,true);g.normals=buffer(sizeof(V),count,nullptr,true);
  }}
 }
 void resize(int w,int h){
  if(w==width&&h==height&&target)return;
  context->OMSetRenderTargets(0,nullptr,nullptr);target.Reset();depth.Reset();multisampleColor.Reset();backBuffer.Reset();
  check(swap->ResizeBuffers(0,w,h,DXGI_FORMAT_UNKNOWN,0),"Resize GPU preview");check(swap->GetBuffer(0,IID_PPV_ARGS(&backBuffer)),"GPU back buffer");
  D3D11_TEXTURE2D_DESC d{};d.Width=w;d.Height=h;d.MipLevels=1;d.ArraySize=1;d.Format=DXGI_FORMAT_B8G8R8A8_UNORM;d.SampleDesc.Count=samples;d.BindFlags=D3D11_BIND_RENDER_TARGET;
  if(samples>1)check(device->CreateTexture2D(&d,nullptr,&multisampleColor),"GPU multisample color buffer");
  check(device->CreateRenderTargetView(samples>1?multisampleColor.Get():backBuffer.Get(),nullptr,&target),"GPU frame target");
  d.Format=DXGI_FORMAT_D24_UNORM_S8_UINT;d.BindFlags=D3D11_BIND_DEPTH_STENCIL;Ptr<ID3D11Texture2D> z;
  check(device->CreateTexture2D(&d,nullptr,&z),"GPU depth buffer");check(device->CreateDepthStencilView(z.Get(),nullptr,&depth),"GPU depth view");width=w;height=h;
 }
 void setConstants(const Constants& value){context->UpdateSubresource(constants.Get(),0,nullptr,&value,0,0);ID3D11Buffer* b=constants.Get();context->CSSetConstantBuffers(0,1,&b);context->VSSetConstantBuffers(0,1,&b);context->PSSetConstantBuffers(0,1,&b);}
 void solve(int lod,unsigned revision,const std::vector<M>& skin,const std::vector<float>& shapes,const std::vector<V>& points,V pivot,float extent){
  if(poseRevision!=revision){std::vector<Matrix> m(skin.size());for(size_t i=0;i<skin.size();++i)for(int r=0;r<3;++r){for(int c=0;c<3;++c)m[i].rows[r*4+c]=skin[i].a[r][c];m[i].rows[r*4+3]=r==0?skin[i].t.x:r==1?skin[i].t.y:skin[i].t.z;}context->UpdateSubresource(matrices.data.Get(),0,nullptr,m.data(),0,0);if(!shapes.empty())context->UpdateSubresource(shapeWeights.data.Get(),0,nullptr,shapes.data(),0,0);context->UpdateSubresource(jointPoints.data.Get(),0,nullptr,points.data(),0,0);poseRevision=revision;}
  ID3D11ShaderResourceView* empty[7]={};ID3D11UnorderedAccessView* noOutput=nullptr;
  context->VSSetShaderResources(0,3,empty);
  for(auto& g:levels[lod])if(g.revision!=revision){Constants c{};c.count=g.bind.count;c.pivot[0]=pivot.x;c.pivot[1]=pivot.y;c.pivot[2]=pivot.z;c.pivot[3]=1/extent;setConstants(c);ID3D11ShaderResourceView* inputs[]={g.bind.view.Get(),g.ranges.view.Get(),g.weights.view.Get(),g.morphRanges.view.Get(),g.morphs.view.Get(),matrices.view.Get(),shapeWeights.view.Get()};context->CSSetShaderResources(0,7,inputs);auto out=g.positions.output.Get();context->CSSetUnorderedAccessViews(0,1,&out,nullptr);context->CSSetShader(deform.Get(),nullptr,0);context->Dispatch((c.count+127)/128,1,1);context->CSSetUnorderedAccessViews(0,1,&noOutput,nullptr);context->CSSetShaderResources(0,7,empty);
   ID3D11ShaderResourceView* normalInputs[]={g.positions.view.Get(),g.adjRanges.view.Get(),g.adjacency.view.Get(),g.triangles.view.Get()};context->CSSetShaderResources(0,4,normalInputs);out=g.normals.output.Get();context->CSSetUnorderedAccessViews(0,1,&out,nullptr);context->CSSetShader(normals.Get(),nullptr,0);context->Dispatch((c.count+127)/128,1,1);context->CSSetUnorderedAccessViews(0,1,&noOutput,nullptr);context->CSSetShaderResources(0,7,empty);g.revision=revision;
  }context->CSSetShader(nullptr,nullptr,0);
 }
 void render(int lod,int w,int h,const float* camera,const std::vector<Surface>& surfaces,const ViewportPalette& palette,bool mesh,bool topology,bool points) {
  resize(w,h);V background=palette.colors[ViewportPalette::Background];float clear[]={background.x,background.y,background.z,1};context->ClearRenderTargetView(target.Get(),clear);context->ClearDepthStencilView(depth.Get(),D3D11_CLEAR_DEPTH|D3D11_CLEAR_STENCIL,1,0);auto t=target.Get();context->OMSetRenderTargets(1,&t,depth.Get());D3D11_VIEWPORT viewport{0,0,static_cast<float>(w),static_cast<float>(h),0,1};context->RSSetViewports(1,&viewport);context->RSSetState(raster.Get());context->IASetInputLayout(nullptr);context->VSSetShader(vertex.Get(),nullptr,0);context->PSSetShader(pixel.Get(),nullptr,0);
  using namespace DirectX;auto view=XMMatrixRotationY(camera[0])*XMMatrixRotationX(camera[1])*XMMatrixTranslation(camera[2],camera[3],-2/std::clamp(camera[5],.5f,2.f));auto projection=XMMatrixPerspectiveFovRH(std::clamp(camera[4],15.f,90.f)*.01745329252f,static_cast<float>(w)/h,.02f,30.f);Constants c{};XMStoreFloat4x4(&c.transform,XMMatrixTranspose(view*projection));
  auto copyColor=[](float* target,V color){target[0]=color.x;target[1]=color.y;target[2]=color.z;target[3]=1;};
  copyColor(c.lips,palette.colors[ViewportPalette::Lips]);copyColor(c.iris,palette.colors[ViewportPalette::Iris]);copyColor(c.pupil,palette.colors[ViewportPalette::Pupil]);copyColor(c.highlight,palette.colors[ViewportPalette::Highlight]);
  for(int pass=0;pass<(topology?2:1);++pass){context->OMSetDepthStencilState(pass?lineDepth.Get():nullptr,0);context->OMSetBlendState(!mesh&&pass==0?depthOnly.Get():pass&&samples==1?lineBlend.Get():nullptr,nullptr,~0u);context->IASetPrimitiveTopology(pass?D3D11_PRIMITIVE_TOPOLOGY_LINELIST:D3D11_PRIMITIVE_TOPOLOGY_TRIANGLELIST);
   for(size_t s=0;s<surfaces.size();++s){const auto& surface=surfaces[s];if(surface.name.find("eyeshell")!=std::string::npos||(!drawLashes&&surface.name.find("eyelashes")!=std::string::npos))continue;auto& g=levels[lod][s];V color=pass?palette.wire(surface):palette.material(surface);copyColor(c.color,color);c.mode=pass;c.eye=surface.eye?1:surface.materialUV.empty()?0:2;setConstants(c);ID3D11ShaderResourceView* inputs[]={g.positions.view.Get(),g.normals.view.Get(),g.uv.view.Get()};context->VSSetShaderResources(0,3,inputs);auto& index=pass?g.edges:g.triangles;context->IASetIndexBuffer(index.data.Get(),DXGI_FORMAT_R32_UINT,0);const unsigned tongueCount=pass?0:surface.tongueIndices;
    context->DrawIndexed(index.count-tongueCount,0,0);
    if(tongueCount){
     copyColor(c.color,palette.colors[ViewportPalette::Tongue]);setConstants(c);
     context->DrawIndexed(tongueCount,index.count-tongueCount,0);
    }
   }
  }
  if(points){c.mode=2;c.eye=0;copyColor(c.color,palette.colors[ViewportPalette::Point]);setConstants(c);context->OMSetBlendState(nullptr,nullptr,~0u);context->IASetPrimitiveTopology(D3D11_PRIMITIVE_TOPOLOGY_POINTLIST);ID3D11ShaderResourceView* p=jointPoints.view.Get();context->VSSetShaderResources(0,1,&p);context->Draw(jointPoints.count,0);}
  // Present without a vertical-blank wait; playback is driven by the shared clock.
  context->OMSetRenderTargets(0,nullptr,nullptr);
  if(samples>1)context->ResolveSubresource(backBuffer.Get(),0,multisampleColor.Get(),0,DXGI_FORMAT_B8G8R8A8_UNORM);
  HRESULT hr=swap->Present(0,0);presentStatus=hr;check(hr,"Present GPU preview");++frames;
 }
 bool drawLashes=true;
 void verifyVertices(int lod,std::vector<V>& values){for(auto& g:levels[lod]){D3D11_BUFFER_DESC d{};g.positions.data->GetDesc(&d);d.Usage=D3D11_USAGE_STAGING;d.BindFlags=0;d.MiscFlags=0;d.StructureByteStride=0;d.CPUAccessFlags=D3D11_CPU_ACCESS_READ;Ptr<ID3D11Buffer> read;check(device->CreateBuffer(&d,nullptr,&read),"Verification readback");context->CopyResource(read.Get(),g.positions.data.Get());D3D11_MAPPED_SUBRESOURCE mapped{};check(context->Map(read.Get(),0,D3D11_MAP_READ,0,&mapped),"Verification map");auto v=static_cast<const V*>(mapped.pData);values.insert(values.end(),v,v+g.positions.count);context->Unmap(read.Get(),0);}}
};

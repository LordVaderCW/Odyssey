// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
// Local DNA evaluation uses Epic's MIT-licensed OpenRigLogic. No Unreal runtime.
#include <windows.h>
#include <gl/GL.h>
#include <gl/GLU.h>
#include <d3d11.h>
#include <d3dcompiler.h>
#include <DirectXMath.h>
#include <wrl/client.h>
#include <riglogic/RigLogic.h>
#include <algorithm>
#include <cmath>
#include <cstring>
#include <memory>
#include <mutex>
#include <stdexcept>
#include <string>
#include <vector>
#define API extern "C" __declspec(dllexport)
namespace {
struct V {float x=0,y=0,z=0; V operator+(V b)const{return {x+b.x,y+b.y,z+b.z};} V operator-(V b)const{return {x-b.x,y-b.y,z-b.z};} V operator*(float s)const{return {x*s,y*s,z*s};}};
V cross(V a,V b){return {a.y*b.z-a.z*b.y,a.z*b.x-a.x*b.z,a.x*b.y-a.y*b.x};}
V unit(V a){float n=std::sqrt(a.x*a.x+a.y*a.y+a.z*a.z);return n>1e-10f?a*(1/n):V{0,0,1};}
struct Q {float x=0,y=0,z=0,w=1;};
Q mul(Q a,Q b){return {a.w*b.x+a.x*b.w+a.y*b.z-a.z*b.y,a.w*b.y-a.x*b.z+a.y*b.w+a.z*b.x,a.w*b.z+a.x*b.y-a.y*b.x+a.z*b.w,a.w*b.w-a.x*b.x-a.y*b.y-a.z*b.z};}
Q axis(float x,float y,float z,float degrees){float h=degrees*.00872664625997165f,s=std::sin(h);return {x*s,y*s,z*s,std::cos(h)};}
struct M {
 float a[3][3]={{1,0,0},{0,1,0},{0,0,1}}; V t;
 V vector(V v)const{return {a[0][0]*v.x+a[0][1]*v.y+a[0][2]*v.z,a[1][0]*v.x+a[1][1]*v.y+a[1][2]*v.z,a[2][0]*v.x+a[2][1]*v.y+a[2][2]*v.z};}
 V point(V v)const{return vector(v)+t;}
};
M matrix(Q q,V t,V s={1,1,1}){M m;float x=q.x,y=q.y,z=q.z,w=q.w;
 m.a[0][0]=1-2*(y*y+z*z);m.a[0][1]=2*(x*y-z*w);m.a[0][2]=2*(x*z+y*w);
 m.a[1][0]=2*(x*y+z*w);m.a[1][1]=1-2*(x*x+z*z);m.a[1][2]=2*(y*z-x*w);
 m.a[2][0]=2*(x*z-y*w);m.a[2][1]=2*(y*z+x*w);m.a[2][2]=1-2*(x*x+y*y);
 for(int r=0;r<3;++r){m.a[r][0]*=s.x;m.a[r][1]*=s.y;m.a[r][2]*=s.z;}m.t=t;return m;}
M compose(const M& p,const M& c){M m;for(int r=0;r<3;++r)for(int k=0;k<3;++k){m.a[r][k]=0;for(int j=0;j<3;++j)m.a[r][k]+=p.a[r][j]*c.a[j][k];}m.t=p.point(c.t);return m;}
M inverse(const M& m){M r;float d=m.a[0][0]*(m.a[1][1]*m.a[2][2]-m.a[1][2]*m.a[2][1])-m.a[0][1]*(m.a[1][0]*m.a[2][2]-m.a[1][2]*m.a[2][0])+m.a[0][2]*(m.a[1][0]*m.a[2][1]-m.a[1][1]*m.a[2][0]);if(std::abs(d)<1e-12f)throw std::runtime_error("DNA has a singular bind transform.");for(int i=0;i<3;++i)for(int j=0;j<3;++j)r.a[j][i]=(m.a[(i+1)%3][(j+1)%3]*m.a[(i+2)%3][(j+2)%3]-m.a[(i+1)%3][(j+2)%3]*m.a[(i+2)%3][(j+1)%3])/d;r.t=r.vector(m.t)*-1;return r;}
std::string utf8(const wchar_t* s){int n=WideCharToMultiByte(CP_UTF8,0,s,-1,nullptr,0,nullptr,nullptr);std::string r(n,'\0');WideCharToMultiByte(CP_UTF8,0,s,-1,&r[0],n,nullptr,nullptr);return r;}
void error(char* dst,int cap,const char* value){if(dst&&cap>0){strncpy_s(dst,cap,value,_TRUNCATE);}}
struct Influence {uint16_t joint;float weight;};
struct Vertex {V bind;std::vector<Influence> weights;};
struct Delta {uint32_t vertex;V offset;};
struct Shape {uint16_t channel;std::vector<Delta> deltas;};
struct UV {float u,v;};
struct Surface {std::string name;bool eye=false;std::vector<UV> materialUV;mutable std::vector<V> skinColors;mutable unsigned skinRevision=~0u;V wire;std::vector<Vertex> vertices;std::vector<Shape> shapes;std::vector<unsigned> triangles,edges;std::vector<V> deformed,normals;unsigned tongueIndices=0;};
// Soft vermilion boundary on the standard MetaHuman head UV island.
// Cache a weight per bind vertex so the tint deforms with the lips at every
// detail level. At the inner seam use the outer island's weight.
float lipMask(float u,float v){
 const float x=std::abs(u-.5f);
 if(x>=.084f || v<.36f || v>.47f)return 0;
 constexpr float upper[]={.449f,.453f,.450f,.445f,.439f,.430f,.415f};
 constexpr float lower[]={.376f,.376f,.378f,.382f,.388f,.398f,.415f};
 const float t=x/.014f;
 const int i=std::min(5,static_cast<int>(t));
 auto edge=[&](const float* p){return p[i]+(p[i+1]-p[i])*(t-i);};
 float w=std::clamp(.5f+std::min(edge(upper)-v,v-edge(lower))/.008f,0.f,1.f);
 return w*w*(3-2*w);
}
// Some DNA rigs combine teeth and tongue in the same mesh. Group the
// tongue triangles once at import so both renderers use the same material
// boundary without changing vertex, morph or skinning indices.
void separateTongue(Surface& surface,const std::vector<bool>& tongueJoints){
 if(surface.name.find("teeth")==std::string::npos)return;
 std::vector<float> tongue(surface.vertices.size());
 for(size_t i=0;i<surface.vertices.size();++i)
  for(const auto& w:surface.vertices[i].weights)if(tongueJoints[w.joint])tongue[i]+=w.weight;
 auto& indices=surface.triangles;
 size_t end=indices.size();
 for(size_t i=0;i<end;){
  if(tongue[indices[i]]+tongue[indices[i+1]]+tongue[indices[i+2]]<.75f){i+=3;continue;}
  end-=3;
  for(size_t j=0;j<3;++j)std::swap(indices[i+j],indices[end+j]);
 }
 surface.tongueIndices=static_cast<unsigned>(indices.size()-end);
}
#include "GpuViewport.h"
struct Model {
 rl4::ScopedPtr<rl4::BinaryStreamReader> reader;
 rl4::ScopedPtr<rl4::RigLogic> logic;
 rl4::ScopedPtr<rl4::RigInstance> instance;
 std::vector<std::vector<Surface>> levels;int lod=0;std::vector<float> lastValues;float lastMotion[6]={},chain[21]={};bool useChain=false;GLuint eyeTexture=0;
 std::vector<M> bind,inverseBind,world;std::vector<uint16_t> parents;
 std::vector<std::string> controls;std::vector<V> joints;std::mutex mutex;V pivot;float extent=1;int head=-1,neck=-1,neck2=-1;
 HWND window=nullptr;HDC dc=nullptr;HGLRC rc=nullptr;std::string description;
 std::unique_ptr<GpuViewport> gpu;std::vector<M> skin;std::vector<float> shapeValues;unsigned revision=0,cpuRevision=~0u;bool gpuPose=false;ULONGLONG retryGpuAt=0;std::string renderer="Not yet presented";
 ViewportPalette palette;unsigned paletteRevision=0,eyePaletteRevision=~0u;
 ~Model(){releaseGL();}
 void releaseGL(){if(rc){wglMakeCurrent(nullptr,nullptr);wglDeleteContext(rc);rc=nullptr;}eyeTexture=0;if(dc){ReleaseDC(window,dc);dc=nullptr;}window=nullptr;}
 void load(const wchar_t* path){
  auto stream=rl4::makeScoped<rl4::FileStream>(utf8(path).c_str(),rl4::FileStream::AccessMode::Read,rl4::FileStream::OpenMode::Binary);
  dna::Configuration config;config.coordinateSystemTransformPolicy=dna::CoordinateSystemTransformPolicy::Transform;
  config.coordinateSystem={dna::Direction::left,dna::Direction::up,dna::Direction::front};
  reader=rl4::makeScoped<rl4::BinaryStreamReader>(stream.get(),config);reader->read();
  if(!rl4::Status::isOk())throw std::runtime_error(rl4::Status::get().message);
  if(reader->getJointCount()==0||reader->getRawControlCount()==0||reader->getMeshCount()==0)throw std::runtime_error("A fully rigged head DNA with geometry and behavior is required.");
  rl4::Configuration options;options.rotationType=rl4::RotationType::Quaternions;options.floatingPointType=rl4::FloatingPointType::Float;
  logic=rl4::makeScoped<rl4::RigLogic>(reader.get(),options);instance=rl4::makeScoped<rl4::RigInstance>(logic.get());instance->setLOD(0);
  for(uint16_t i=0;i<reader->getRawControlCount();++i){auto n=reader->getRawControlName(i);std::string name(n.data(),n.size());if(name.find("CTRL_expressions_")!=0){auto dot=name.find('.');if(dot!=std::string::npos)name=name.substr(dot+1);name="CTRL_expressions_"+name;}controls.push_back(name);}
  const auto neutral=logic->getNeutralJointValues();size_t count=reader->getJointCount();if(neutral.size()!=count*10)throw std::runtime_error("Unsupported DNA joint output format.");
  bind.resize(count);inverseBind.resize(count);world.resize(count);parents.resize(count);joints.resize(count);int leftEar=-1,rightEar=-1,nose=-1;
  std::vector<bool> tongueJoints(count);
  for(uint16_t i=0;i<count;++i){auto name=reader->getJointName(i);std::string n(name.data(),name.size());if(n=="head"||(head<0&&n=="FACIAL_C_FacialRoot"))head=i;if(n=="neck_01")neck=i;if(n=="neck_02")neck2=i;
   tongueJoints[i]=n.find("Tongue")!=std::string::npos||n.find("tongue")!=std::string::npos;
   if(n=="FACIAL_L_Ear")leftEar=i;if(n=="FACIAL_R_Ear")rightEar=i;if(n=="FACIAL_C_Nose")nose=i;
   const float* v=neutral.data()+i*10;M local=matrix({v[3],v[4],v[5],v[6]},{v[0],v[1],v[2]},{v[7],v[8],v[9]});uint16_t parent=reader->getJointParentIndex(i);parents[i]=parent;
   if(parent!=i&&parent>=i)throw std::runtime_error("DNA joints must use parent-first ordering.");bind[i]=parent==i?local:compose(bind[parent],local);inverseBind[i]=inverse(bind[i]);}
  V lo{1e10f,1e10f,1e10f},hi{-1e10f,-1e10f,-1e10f};size_t total=0,faces=0;
  levels.resize(std::min<int>(4,reader->getLODCount()));if(levels.empty())throw std::runtime_error("DNA has no detail levels.");
  for(size_t level=0;level<levels.size();++level){auto& surfaces=levels[level];total=0;faces=0;
  for(auto index:reader->getMeshIndicesForLOD(static_cast<uint16_t>(level))){
   Surface surface;auto name=reader->getMeshName(index);surface.name.assign(name.data(),name.size());uint32_t count=reader->getVertexPositionCount(index);if(count>2000000||total+count>4000000)throw std::runtime_error("DNA exceeds the desktop geometry limit.");surface.vertices.resize(count);
   bool skin=level==0&&surface.name.find("head")!=std::string::npos;
   for(uint32_t v=0;v<count;++v){auto pos=reader->getVertexPosition(index,v);surface.vertices[v].bind={pos.x,pos.y,pos.z};if(skin){lo={std::min(lo.x,pos.x),std::min(lo.y,pos.y),std::min(lo.z,pos.z)};hi={std::max(hi.x,pos.x),std::max(hi.y,pos.y),std::max(hi.z,pos.z)};}
    auto weights=reader->getSkinWeightsValues(index,v);auto ids=reader->getSkinWeightsJointIndices(index,v);if(weights.size()!=ids.size())throw std::runtime_error("Invalid DNA skin weights.");for(size_t w=0;w<weights.size();++w){if(ids[w]>=bind.size()||!std::isfinite(weights[w]))throw std::runtime_error("Invalid DNA skin influence.");surface.vertices[v].weights.push_back({ids[w],weights[w]});}}
   for(uint32_t f=0;f<reader->getFaceCount(index);++f){auto polygon=reader->getFaceVertexLayoutIndices(index,f);std::vector<unsigned> face;for(auto layout:polygon){unsigned v=reader->getVertexLayout(index,layout).position;if(v>=count)throw std::runtime_error("DNA face index is out of range.");face.push_back(v);}for(size_t j=1;j+1<face.size();++j){surface.triangles.insert(surface.triangles.end(),{face[0],face[j],face[j+1]});}for(size_t j=0;j<face.size();++j)surface.edges.insert(surface.edges.end(),{face[j],face[(j+1)%face.size()]});}
   if(surface.name.find("head")!=std::string::npos && reader->getVertexTextureCoordinateCount(index)){
    surface.materialUV.resize(count);
    for(uint32_t i=0;i<reader->getVertexLayoutCount(index);++i){
     auto layout=reader->getVertexLayout(index,i);
     if(layout.position>=count || layout.textureCoordinate>=reader->getVertexTextureCoordinateCount(index))continue;
     auto uv=reader->getVertexTextureCoordinate(index,layout.textureCoordinate);
     auto& weight=surface.materialUV[layout.position].u;
     weight=std::max(weight,lipMask(uv.u,uv.v));
    }
   }
   separateTongue(surface,tongueJoints);
   // Each shared edge is drawn once: repeated alpha blending obscures iris detail.
   std::vector<std::pair<unsigned,unsigned>> edges;for(size_t e=0;e+1<surface.edges.size();e+=2)edges.emplace_back(std::min(surface.edges[e],surface.edges[e+1]),std::max(surface.edges[e],surface.edges[e+1]));std::sort(edges.begin(),edges.end());edges.erase(std::unique(edges.begin(),edges.end()),edges.end());surface.edges.clear();for(const auto& edge:edges)surface.edges.insert(surface.edges.end(),{edge.first,edge.second});
   for(uint16_t s=0;s<reader->getBlendShapeTargetCount(index);++s){Shape shape;shape.channel=reader->getBlendShapeChannelIndex(index,s);if(shape.channel>=instance->getBlendShapeOutputs().size())throw std::runtime_error("DNA corrective channel is out of range.");auto ids=reader->getBlendShapeTargetVertexIndices(index,s);for(uint32_t d=0;d<ids.size();++d){if(ids[d]>=count)throw std::runtime_error("Invalid DNA corrective shape index.");auto v=reader->getBlendShapeTargetDelta(index,s,d);shape.deltas.push_back({ids[d],{v.x,v.y,v.z}});}surface.shapes.push_back(std::move(shape));}
   surface.eye=surface.name.find("eyeLeft")!=std::string::npos||surface.name.find("eyeRight")!=std::string::npos;
   surface.wire=surface.eye?(surface.name.find("Left")!=std::string::npos?V{.25f,.95f,.65f}:V{1.f,.68f,.25f}):surface.name.find("teeth")!=std::string::npos?V{1.f,.88f,.55f}:surface.name.find("saliva")!=std::string::npos?V{.65f,.55f,1.f}:surface.name.find("eye")!=std::string::npos?V{.95f,.5f,.8f}:V{.38f,.65f,.76f};
   if(surface.eye){V a{1e10f,1e10f,1e10f},b{-1e10f,-1e10f,-1e10f};for(const auto& v:surface.vertices){a={std::min(a.x,v.bind.x),std::min(a.y,v.bind.y),std::min(a.z,v.bind.z)};b={std::max(b.x,v.bind.x),std::max(b.y,v.bind.y),std::max(b.z,v.bind.z)};}V centre=(a+b)*.5f;float diameter=std::max(b.x-a.x,b.y-a.y);for(const auto& v:surface.vertices)surface.materialUV.push_back(v.bind.z>=centre.z&&diameter>0?UV{.5f+(v.bind.x-centre.x)/diameter,.5f+(v.bind.y-centre.y)/diameter}:UV{0,0});}
   surface.deformed.resize(count);surface.normals.resize(count);total+=count;faces+=surface.triangles.size()/3;surfaces.push_back(std::move(surface));
  }
  if(total==0)throw std::runtime_error("The DNA contains an empty detail level.");
  if(level==0)description="MetaHuman DNA | "+std::to_string(total)+" vertices | "+std::to_string(faces)+" triangles | LOD 0";
  }
  if(lo.x>hi.x){lo={-10,0,-10};hi={10,25,10};}extent=std::max({hi.x-lo.x,hi.y-lo.y,hi.z-lo.z});pivot=(lo+hi)*.5f;
  if(head>=0){pivot.x=bind[head].t.x;pivot.z=(bind[head].t.z+pivot.z)*.5f;}
  if(leftEar>=0&&rightEar>=0){pivot=(bind[leftEar].t+bind[rightEar].t)*.5f;if(nose>=0)pivot=pivot*.75f+bind[nose].t*.25f;}
  std::vector<float> values(controls.size(),0);float motion[6]={};evaluate(values.data(),static_cast<int>(values.size()),motion);
 }
 void evaluate(const float* values,int count,const float* motion,const float* bones=nullptr){
  std::lock_guard<std::mutex> lock(mutex);if(count!=static_cast<int>(controls.size()))throw std::runtime_error("DNA raw control count mismatch.");lastValues.assign(values,values+count);std::copy(motion,motion+6,lastMotion);
  useChain=bones&&neck>=0&&neck2>=0&&head>=0&&parents[head]==neck2&&parents[neck2]==neck;
  if(useChain)std::copy(bones,bones+21,chain);
  evaluatePose();
 }
 void setLOD(int value){std::lock_guard<std::mutex> lock(mutex);if(value<0||value>=static_cast<int>(levels.size()))throw std::runtime_error("This DNA does not contain that detail level.");if(lod==value)return;lod=value;instance->setLOD(static_cast<uint16_t>(lod));evaluatePose();}
 void evaluatePose(){const auto* values=lastValues.data();int count=static_cast<int>(lastValues.size());const auto* motion=lastMotion;auto& surfaces=levels[lod];
  for(int i=0;i<count;++i)instance->setRawControl(static_cast<uint16_t>(i),std::isfinite(values[i])?std::clamp(values[i],0.f,1.f):0.f);logic->calculate(instance.get());
  auto neutral=logic->getNeutralJointValues();auto outputs=instance->getJointOutputs();
  // Match the plugin's character-space yaw/pitch/roll order and translation
  // envelope (20% of the head's parent-local reference bone length).
  Q turn=mul(axis(0,1,0,motion[0]*45),mul(axis(1,0,0,motion[1]*30),axis(0,0,1,motion[2]*25)));
  const float* reference=head>=0?neutral.data()+head*10:nullptr;
  float length=reference?std::sqrt(reference[0]*reference[0]+reference[1]*reference[1]+reference[2]*reference[2]):0;
  M movement=matrix(turn,{motion[3]*length*.2f,motion[4]*length*.2f,motion[5]*length*.2f});
  V rotationPivot=head>=0?bind[head].t:pivot;movement.t=movement.t+rotationPivot-movement.vector(rotationPivot);
  for(size_t i=0;i<bind.size();++i){const float* n=neutral.data()+i*10;const float* d=outputs.data()+i*10;
   M local=matrix(mul({n[3],n[4],n[5],n[6]},{d[3],d[4],d[5],d[6]}),{n[0]+d[0],n[1]+d[1],n[2]+d[2]},{n[7]+d[7],n[8]+d[8],n[9]+d[9]});
   if(useChain){
    const int index=static_cast<int>(i);
    const int slot=index==neck?0:index==neck2?1:index==head?2:-1;
    if(slot>=0){
     // Unreal XY Z-up -> DNA XZ Y-up is a reflection. Quaternion
     // vector components are axial, so they also change sign.
     const float* dBone=chain+7*slot;
     const M rotation=matrix({-dBone[0],-dBone[2],-dBone[1],dBone[3]},{});
     const V translation={dBone[4],dBone[6],dBone[5]};
     const float span=std::sqrt(n[0]*n[0]+n[1]*n[1]+n[2]*n[2]);
     const auto parent=parents[i];
     // Replace only the three evaluated joints. Descendants inherit
     // the moving parent once and keep the local RigLogic facial pose.
     local=compose(inverseBind[parent],compose(rotation,bind[i]));
     local.t=V{n[0],n[1],n[2]}+inverseBind[parent].vector(translation)*span;
    }
   }
   world[i]=parents[i]==i?local:compose(world[parents[i]],local);
   // Apply the authored motion once in component space to the head chain.
   if(!useChain&&static_cast<int>(i)==head)world[i]=compose(movement,world[i]);
   joints[i]=(world[i].t-pivot)*(1/extent);
  }
  skin.resize(bind.size());for(size_t i=0;i<skin.size();++i)skin[i]=compose(world[i],inverseBind[i]);auto shapes=instance->getBlendShapeOutputs();shapeValues.assign(shapes.begin(),shapes.end());++revision;if(!gpuPose)deformCpu();
 }
 void deformCpu(){if(cpuRevision==revision)return;auto& surfaces=levels[lod];const auto& shapes=shapeValues;
  for(auto& surface:surfaces){for(size_t i=0;i<surface.vertices.size();++i)surface.deformed[i]=surface.vertices[i].bind;
   for(const auto& shape:surface.shapes){if(shape.channel>=shapes.size())throw std::runtime_error("DNA corrective channel is out of range.");float weight=shapes[shape.channel];if(std::abs(weight)<1e-7f)continue;for(const auto& d:shape.deltas)surface.deformed[d.vertex]=surface.deformed[d.vertex]+d.offset*weight;}
   for(size_t i=0;i<surface.vertices.size();++i){V p=surface.deformed[i],v{};const auto& weights=surface.vertices[i].weights;if(weights.empty())v=p;else for(const auto& w:weights)v=v+skin[w.joint].point(p)*w.weight;surface.deformed[i]=(v-pivot)*(1/extent);surface.normals[i]={};}
   for(size_t i=0;i<surface.triangles.size();i+=3){auto a=surface.triangles[i],b=surface.triangles[i+1],c=surface.triangles[i+2];V normal=cross(surface.deformed[b]-surface.deformed[a],surface.deformed[c]-surface.deformed[a]);for(unsigned id:{a,b,c})surface.normals[id]=surface.normals[id]+normal;}
   for(auto& n:surface.normals)n=unit(n);
  }cpuRevision=revision;
 }
 void render(HWND handle,int width,int height,const float* camera,int topology,int points,unsigned char* pixels=nullptr,bool mesh=true,bool lashes=true,float pixelScale=1){
  std::lock_guard<std::mutex> lock(mutex);
  deformCpu();const auto& surfaces=levels[lod];
  if(window!=handle){releaseGL();window=handle;}
  // A window DC must be released on the same thread that acquired it. DNA
  // replacement can dispose this model on the evaluator worker between frames.
  dc=GetDC(window);if(!dc)throw std::runtime_error("Cannot acquire the mesh viewport surface.");
  struct FrameContext {Model* model;~FrameContext(){wglMakeCurrent(nullptr,nullptr);ReleaseDC(model->window,model->dc);model->dc=nullptr;}} frameContext{this};
  if(!rc){PIXELFORMATDESCRIPTOR p{};p.nSize=sizeof(p);p.nVersion=1;p.dwFlags=PFD_DRAW_TO_WINDOW|PFD_SUPPORT_OPENGL|PFD_DOUBLEBUFFER;p.iPixelType=PFD_TYPE_RGBA;p.cColorBits=24;p.cDepthBits=24;p.iLayerType=PFD_MAIN_PLANE;int format=GetPixelFormat(dc);if(!format){format=ChoosePixelFormat(dc,&p);if(!format||!SetPixelFormat(dc,format,&p))throw std::runtime_error("Cannot create the mesh viewport pixel format.");}rc=wglCreateContext(dc);if(!rc)throw std::runtime_error("OpenGL viewport is unavailable.");}
  if(!wglMakeCurrent(dc,rc))throw std::runtime_error("Cannot activate the mesh viewport.");
  // Object-space iris coordinates travel with the skinned eyeball, including gaze.
  if(eyeTexture&&eyePaletteRevision!=paletteRevision){glDeleteTextures(1,&eyeTexture);eyeTexture=0;}
  if(!eyeTexture){const int side=128;std::vector<unsigned char> texels(side*side*3);for(int y=0;y<side;++y)for(int x=0;x<side;++x){float u=(x+.5f)/side-.5f,v=(y+.5f)/side-.5f,r=std::sqrt(u*u+v*v),angle=std::atan2(v,u);V color=palette.colors[ViewportPalette::Highlight];if(r<.23f){float fibre=.5f+.5f*std::sin(angle*73+std::sin(r*180)*2);color=palette.colors[ViewportPalette::Iris]*(.57f+.43f*fibre);if(r>.21f)color=color*.45f;if(r<.09f)color=palette.colors[ViewportPalette::Pupil];}size_t i=(y*side+x)*3;texels[i]=static_cast<unsigned char>(color.x*255);texels[i+1]=static_cast<unsigned char>(color.y*255);texels[i+2]=static_cast<unsigned char>(color.z*255);}glGenTextures(1,&eyeTexture);glBindTexture(GL_TEXTURE_2D,eyeTexture);glTexParameteri(GL_TEXTURE_2D,GL_TEXTURE_MIN_FILTER,GL_LINEAR);glTexParameteri(GL_TEXTURE_2D,GL_TEXTURE_MAG_FILTER,GL_LINEAR);glTexParameteri(GL_TEXTURE_2D,GL_TEXTURE_WRAP_S,GL_CLAMP);glTexParameteri(GL_TEXTURE_2D,GL_TEXTURE_WRAP_T,GL_CLAMP);glTexImage2D(GL_TEXTURE_2D,0,GL_RGB,side,side,0,GL_RGB,GL_UNSIGNED_BYTE,texels.data());eyePaletteRevision=paletteRevision;}
  auto background=palette.colors[ViewportPalette::Background];glViewport(0,0,width,height);glClearColor(background.x,background.y,background.z,1);glClear(GL_COLOR_BUFFER_BIT|GL_DEPTH_BUFFER_BIT);glEnable(GL_DEPTH_TEST);glDisable(GL_CULL_FACE);
  glMatrixMode(GL_PROJECTION);glLoadIdentity();gluPerspective(std::clamp(camera[4],15.f,90.f),static_cast<double>(width)/std::max(1,height),.02,30);
  glMatrixMode(GL_MODELVIEW);glLoadIdentity();glTranslatef(camera[2],camera[3],-2/std::clamp(camera[5],.5f,2.f));glRotatef(camera[1]*57.29578f,1,0,0);glRotatef(camera[0]*57.29578f,0,1,0);
  const float ambient[]={.28f,.28f,.30f,1},diffuse[]={.8f,.8f,.8f,1},light[]={-.6f,.7f,1,0};glEnable(GL_LIGHTING);glEnable(GL_LIGHT0);glLightfv(GL_LIGHT0,GL_AMBIENT,ambient);glLightfv(GL_LIGHT0,GL_DIFFUSE,diffuse);glLightfv(GL_LIGHT0,GL_POSITION,light);glLightModeli(GL_LIGHT_MODEL_TWO_SIDE,GL_TRUE);glEnable(GL_COLOR_MATERIAL);glColorMaterial(GL_FRONT_AND_BACK,GL_AMBIENT_AND_DIFFUSE);
  glEnableClientState(GL_VERTEX_ARRAY);glEnableClientState(GL_NORMAL_ARRAY);
  // The optical tear shell is transparent; an opaque approximation would hide the iris.
  for(const auto& surface:surfaces){if(surface.name.find("eyeshell")!=std::string::npos||(!lashes&&surface.name.find("eyelashes")!=std::string::npos))continue;glVertexPointer(3,GL_FLOAT,sizeof(V),surface.deformed.data());glNormalPointer(GL_FLOAT,sizeof(V),surface.normals.data());bool eye=surface.eye;V material=eye?V{1,1,1}:palette.material(surface);glColor3f(material.x,material.y,material.z);if(eye&&mesh){glEnable(GL_TEXTURE_2D);glBindTexture(GL_TEXTURE_2D,eyeTexture);glEnableClientState(GL_TEXTURE_COORD_ARRAY);glTexCoordPointer(2,GL_FLOAT,sizeof(UV),surface.materialUV.data());}glEnable(GL_POLYGON_OFFSET_FILL);glPolygonOffset(1,1);
   // A depth-only pass keeps wire-only mode readable instead of showing rear faces through the head.
   if(!mesh)glColorMask(GL_FALSE,GL_FALSE,GL_FALSE,GL_FALSE);
   if(mesh&&!eye&&!surface.materialUV.empty()){
    if(surface.skinRevision!=paletteRevision){
     auto lips=palette.colors[ViewportPalette::Lips];
     surface.skinColors.resize(surface.vertices.size());
     for(size_t i=0;i<surface.vertices.size();++i)
      surface.skinColors[i]=material+(lips-material)*surface.materialUV[i].u;
     surface.skinRevision=paletteRevision;
    }
    glEnableClientState(GL_COLOR_ARRAY);
    glColorPointer(3,GL_FLOAT,sizeof(V),surface.skinColors.data());
   }
   auto baseCount=static_cast<GLsizei>(surface.triangles.size()-surface.tongueIndices);
   glDrawElements(GL_TRIANGLES,baseCount,GL_UNSIGNED_INT,surface.triangles.data());
   glDisableClientState(GL_COLOR_ARRAY);
   if(surface.tongueIndices){
    auto tongue=palette.colors[ViewportPalette::Tongue];glColor3f(tongue.x,tongue.y,tongue.z);
    glDrawElements(GL_TRIANGLES,surface.tongueIndices,GL_UNSIGNED_INT,surface.triangles.data()+baseCount);
   }
   glColorMask(GL_TRUE,GL_TRUE,GL_TRUE,GL_TRUE);glDisable(GL_POLYGON_OFFSET_FILL);glDisable(GL_TEXTURE_2D);glDisableClientState(GL_TEXTURE_COORD_ARRAY);}
  glDisable(GL_LIGHTING);glDisableClientState(GL_NORMAL_ARRAY);
  if(topology){glEnable(GL_LINE_SMOOTH);glHint(GL_LINE_SMOOTH_HINT,GL_NICEST);glLineWidth(pixelScale);glDepthMask(GL_FALSE);glEnable(GL_BLEND);glBlendFunc(GL_SRC_ALPHA,GL_ONE_MINUS_SRC_ALPHA);for(const auto& surface:surfaces){if(surface.name.find("eyeshell")!=std::string::npos||(!lashes&&surface.name.find("eyelashes")!=std::string::npos))continue;V wire=palette.wire(surface);glColor4f(wire.x,wire.y,wire.z,mesh?(surface.name.find("eye")!=std::string::npos?.20f:.50f):1.f);glVertexPointer(3,GL_FLOAT,sizeof(V),surface.deformed.data());glDrawElements(GL_LINES,static_cast<GLsizei>(surface.edges.size()),GL_UNSIGNED_INT,surface.edges.data());}glDisable(GL_BLEND);glDisable(GL_LINE_SMOOTH);glDepthMask(GL_TRUE);glLineWidth(1);}
  if(points){V color=palette.colors[ViewportPalette::Point];glColor3f(color.x,color.y,color.z);glPointSize(3*pixelScale);glVertexPointer(3,GL_FLOAT,sizeof(V),joints.data());glDrawArrays(GL_POINTS,0,static_cast<GLsizei>(joints.size()));}
  glDisableClientState(GL_VERTEX_ARRAY);glFlush();
  if(pixels){std::vector<unsigned char> image(static_cast<size_t>(width)*height*4);glReadPixels(0,0,width,height,GL_RGBA,GL_UNSIGNED_BYTE,image.data());for(int y=0;y<height;++y)for(int x=0;x<width;++x){size_t dst=(static_cast<size_t>(y)*width+x)*4,src=(static_cast<size_t>(height-1-y)*width+x)*4;pixels[dst]=image[src+2];pixels[dst+1]=image[src+1];pixels[dst+2]=image[src];pixels[dst+3]=255;}}
  SwapBuffers(dc);wglMakeCurrent(nullptr,nullptr);
 }
};
}
API void* __cdecl odmh_open(const wchar_t* path,char* message,int cap){try{auto model=std::make_unique<Model>();model->load(path);error(message,cap,model->description.c_str());return model.release();}catch(const std::exception& e){error(message,cap,e.what());return nullptr;}catch(...){error(message,cap,"Cannot read this DNA file.");return nullptr;}}
API void __cdecl odmh_close(void* handle){delete static_cast<Model*>(handle);}
// Additive ABI: existing callers retain the built-in palette until they opt in.
API int __cdecl odmh_set_palette(void* handle,const unsigned* colors,int count,char* message,int cap){
 if(!handle||!colors||(count!=ViewportPalette::Count&&count!=ViewportPalette::Lips)){error(message,cap,"Invalid viewport palette shape.");return 0;}
 ViewportPalette replacement;for(int i=0;i<count;++i){unsigned value=colors[i];if((value>>24)!=255){error(message,cap,"Viewport colors must be opaque ARGB values.");return 0;}replacement.colors[i]={((value>>16)&255)/255.f,((value>>8)&255)/255.f,(value&255)/255.f};}
 auto model=static_cast<Model*>(handle);std::lock_guard<std::mutex> lock(model->mutex);model->palette=replacement;++model->paletteRevision;return 1;
}
API int __cdecl odmh_control_count(void* handle){return static_cast<int>(static_cast<Model*>(handle)->controls.size());}
API int __cdecl odmh_control_name(void* handle,int i,char* value,int cap){auto m=static_cast<Model*>(handle);if(i<0||i>=static_cast<int>(m->controls.size()))return 0;error(value,cap,m->controls[i].c_str());return 1;}
API int __cdecl odmh_evaluate_chain(void* handle,const float* controls,int count,const float* head,const float* bones,int size,char* message,int cap){
 try{
  if(!bones||size!=21)throw std::runtime_error("Invalid neck/head chain.");
  static_cast<Model*>(handle)->evaluate(controls,count,head,bones);return 1;
 }catch(const std::exception& e){error(message,cap,e.what());return 0;}
}
API int __cdecl odmh_evaluate(void* handle,const float* controls,int count,const float* head,char* message,int cap){try{static_cast<Model*>(handle)->evaluate(controls,count,head);return 1;}catch(const std::exception& e){error(message,cap,e.what());return 0;}}
API int __cdecl odmh_render(void* handle,HWND window,int width,int height,const float* camera,int topology,int points,char* message,int cap){try{static_cast<Model*>(handle)->render(window,width,height,camera,topology,points);return 1;}catch(const std::exception& e){error(message,cap,e.what());return 0;}}
API int __cdecl odmh_lod_count(void* handle){return static_cast<int>(static_cast<Model*>(handle)->levels.size());}
API int __cdecl odmh_set_lod(void* handle,int lod,char* message,int cap){try{static_cast<Model*>(handle)->setLOD(lod);return 1;}catch(const std::exception& e){error(message,cap,e.what());return 0;}}
API int __cdecl odmh_vertices(void* handle,float* values,int capacity){auto m=static_cast<Model*>(handle);std::lock_guard<std::mutex> lock(m->mutex);m->deformCpu();int n=0;for(const auto& s:m->levels[m->lod])for(auto v:s.deformed){if(values&&n+3<=capacity){values[n]=v.x;values[n+1]=v.y;values[n+2]=v.z;}n+=3;}return n;}
API int __cdecl odmh_neutral_error(void* handle,float* value){auto m=static_cast<Model*>(handle);std::lock_guard<std::mutex> lock(m->mutex);m->deformCpu();float largest=0;for(const auto& s:m->levels[m->lod])for(size_t i=0;i<s.vertices.size();++i){V a=(s.vertices[i].bind-m->pivot)*(1/m->extent),b=s.deformed[i];largest=std::max({largest,std::abs(a.x-b.x),std::abs(a.y-b.y),std::abs(a.z-b.z)});}*value=largest;return 1;}

API int __cdecl odmh_capture(void* handle,HWND window,int width,int height,const float* camera,int topology,int points,unsigned char* pixels,int length,char* message,int cap){if(width<1||height<1||width>4096||height>4096||length<width*height*4)return 0;try{static_cast<Model*>(handle)->render(window,width,height,camera,topology,points,pixels);return 1;}catch(const std::exception& e){error(message,cap,e.what());return 0;}}
API int __cdecl odmh_capture_layers(void* handle,HWND window,int width,int height,const float* camera,int mesh,int topology,int points,unsigned char* pixels,int length,char* message,int cap){if(width<1||height<1||width>4096||height>4096||length<width*height*4)return 0;try{static_cast<Model*>(handle)->render(window,width,height,camera,topology,points,pixels,mesh!=0);return 1;}catch(const std::exception& e){error(message,cap,e.what());return 0;}}

API int __cdecl odmh_capture_options(void* handle,HWND window,int width,int height,const float* camera,int mesh,int topology,int points,int lashes,float pixelScale,unsigned char* pixels,int length,char* message,int cap){if(width<1||height<1||width>4096||height>4096||length<width*height*4||!std::isfinite(pixelScale)||pixelScale<1||pixelScale>2)return 0;try{static_cast<Model*>(handle)->render(window,width,height,camera,topology,points,pixels,mesh!=0,lashes!=0,pixelScale);return 1;}catch(const std::exception& e){error(message,cap,e.what());return 0;}}

// Direct presentation has no frame-sized managed arrays, pixel readback or CPU scaling.
API int __cdecl odmh_present(void* handle,HWND window,int width,int height,const float* camera,int mesh,int topology,int points,int lashes,char* message,int cap){
 if(!handle||!window||width<1||height<1||width>8192||height>8192)return 0;auto m=static_cast<Model*>(handle);
 try{std::lock_guard<std::mutex> lock(m->mutex);if(m->gpu&&m->gpu->window!=window)m->gpu.reset();
  if(!m->gpu){auto device=std::make_unique<GpuViewport>();device->initialize(window,m->bind.size(),m->shapeValues.size());device->upload(m->levels);m->gpu=std::move(device);}
  m->gpu->solve(m->lod,m->revision,m->skin,m->shapeValues,m->joints,m->pivot,m->extent);m->gpu->drawLashes=lashes!=0;m->gpu->render(m->lod,width,height,camera,m->levels[m->lod],m->palette,mesh!=0,topology!=0,points!=0);m->gpuPose=true;m->renderer="Direct3D 11 hardware / GPU skinning / "+m->gpu->adapter+" / Present "+std::to_string(m->gpu->presentStatus);error(message,cap,m->renderer.c_str());return 1;
 }catch(const std::exception& e){m->gpu.reset();m->gpuPose=false;error(message,cap,e.what());return 0;}
}
API int __cdecl odmh_verify_gpu(void* handle,float* maxError,char* message,int cap){
 auto m=static_cast<Model*>(handle);try{std::lock_guard<std::mutex> lock(m->mutex);if(!m->gpu)throw std::runtime_error("Present the hardware viewport before verifying GPU geometry.");m->gpu->solve(m->lod,m->revision,m->skin,m->shapeValues,m->joints,m->pivot,m->extent);std::vector<V> gpu;m->gpu->verifyVertices(m->lod,gpu);m->deformCpu();size_t i=0;float largest=0;for(const auto& surface:m->levels[m->lod])for(auto v:surface.deformed){if(i>=gpu.size())throw std::runtime_error("GPU vertex count mismatch.");auto g=gpu[i++];if(!std::isfinite(g.x)||!std::isfinite(g.y)||!std::isfinite(g.z))throw std::runtime_error("Nonfinite GPU geometry.");largest=std::max({largest,std::abs(v.x-g.x),std::abs(v.y-g.y),std::abs(v.z-g.z)});}*maxError=largest;return 1;}catch(const std::exception& e){error(message,cap,e.what());return 0;}
}

// Diagnostic query only. DXGI reports the most recently displayed present,
// which can differ from the latest frame submitted by the UI.
API int __cdecl odmh_display_stats(void* handle,UINT* present,UINT* refresh) {
    auto m=static_cast<Model*>(handle);
    if(!m||!present||!refresh)return 0;
    std::lock_guard<std::mutex> lock(m->mutex);
    DXGI_FRAME_STATISTICS stats{};
    if(!m->gpu||FAILED(m->gpu->swap->GetFrameStatistics(&stats)))return 0;
    *present=stats.PresentCount;
    *refresh=stats.PresentRefreshCount;
    return 1;
}

API int __cdecl odmh_gpu_frame(void* handle,unsigned char* pixels,int length,char* message,int cap){auto m=static_cast<Model*>(handle);try{std::lock_guard<std::mutex> lock(m->mutex);if(!m->gpu||length<m->gpu->width*m->gpu->height*4)throw std::runtime_error("GPU verification surface is unavailable.");auto& g=*m->gpu;GpuViewport::Ptr<ID3D11Texture2D> source;GpuViewport::check(g.swap->GetBuffer(0,IID_PPV_ARGS(&source)),"Frame readback source");D3D11_TEXTURE2D_DESC desc{};source->GetDesc(&desc);desc.BindFlags=0;desc.MiscFlags=0;desc.Usage=D3D11_USAGE_STAGING;desc.CPUAccessFlags=D3D11_CPU_ACCESS_READ;GpuViewport::Ptr<ID3D11Texture2D> target;GpuViewport::check(g.device->CreateTexture2D(&desc,nullptr,&target),"Frame readback target");g.context->CopyResource(target.Get(),source.Get());D3D11_MAPPED_SUBRESOURCE mapped{};GpuViewport::check(g.context->Map(target.Get(),0,D3D11_MAP_READ,0,&mapped),"Frame readback map");for(UINT y=0;y<desc.Height;++y)memcpy(pixels+y*desc.Width*4,static_cast<const unsigned char*>(mapped.pData)+y*mapped.RowPitch,desc.Width*4);g.context->Unmap(target.Get(),0);return 1;}catch(const std::exception& e){error(message,cap,e.what());return 0;}}

using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
internal class MetaHumanNativeTests {
 [DllImport("kernel32.dll",CharSet=CharSet.Unicode)] static extern IntPtr LoadLibrary(string path);
 [DllImport("OdysseyMetaHuman.dll",CallingConvention=CallingConvention.Cdecl,CharSet=CharSet.Ansi)] static extern IntPtr odmh_open([MarshalAs(UnmanagedType.LPWStr)] string path,StringBuilder error,int capacity);
 [DllImport("OdysseyMetaHuman.dll",CallingConvention=CallingConvention.Cdecl)] static extern void odmh_close(IntPtr model);
 [DllImport("OdysseyMetaHuman.dll",CallingConvention=CallingConvention.Cdecl)] static extern int odmh_control_count(IntPtr model);
 [DllImport("OdysseyMetaHuman.dll",CallingConvention=CallingConvention.Cdecl)] static extern int odmh_control_name(IntPtr model,int index,StringBuilder name,int capacity);
 [DllImport("OdysseyMetaHuman.dll",CallingConvention=CallingConvention.Cdecl)] static extern int odmh_evaluate(IntPtr model,float[] values,int count,float[] head,StringBuilder error,int capacity);
 [DllImport("OdysseyMetaHuman.dll",CallingConvention=CallingConvention.Cdecl)] static extern int odmh_vertices(IntPtr model,float[] values,int capacity);
 [DllImport("OdysseyMetaHuman.dll",CallingConvention=CallingConvention.Cdecl)] static extern int odmh_neutral_error(IntPtr model,out float error);
 [DllImport("OdysseyMetaHuman.dll",CallingConvention=CallingConvention.Cdecl)] static extern int odmh_capture(IntPtr model,IntPtr window,int width,int height,float[] camera,int topology,int points,byte[] pixels,int length,StringBuilder error,int cap);
 [DllImport("OdysseyMetaHuman.dll",CallingConvention=CallingConvention.Cdecl)] static extern int odmh_lod_count(IntPtr model);
 [DllImport("OdysseyMetaHuman.dll",CallingConvention=CallingConvention.Cdecl)] static extern int odmh_set_lod(IntPtr model,int level,StringBuilder error,int cap);
 [DllImport("OdysseyMetaHuman.dll",CallingConvention=CallingConvention.Cdecl)] static extern int odmh_capture_layers(IntPtr model,IntPtr window,int width,int height,float[] camera,int mesh,int topology,int points,byte[] pixels,int length,StringBuilder error,int cap);
 static void SaveImage(byte[] bytes,string path){using(var image=new System.Drawing.Bitmap(640,640,System.Drawing.Imaging.PixelFormat.Format32bppArgb)){var data=image.LockBits(new System.Drawing.Rectangle(0,0,640,640),System.Drawing.Imaging.ImageLockMode.WriteOnly,image.PixelFormat);Marshal.Copy(bytes,0,data.Scan0,bytes.Length);image.UnlockBits(data);image.Save(path);}}
 [STAThread] static int Main(string[] args){
  LoadLibrary(Path.GetFullPath(args[0]));var error=new StringBuilder(2048);var model=odmh_open(Path.GetFullPath(args[1]),error,error.Capacity);Console.WriteLine(error.ToString());if(model==IntPtr.Zero)return 1;
  try{int count=odmh_control_count(model),size=odmh_vertices(model,null,0);var neutral=new float[size];odmh_vertices(model,neutral,size);float drift;odmh_neutral_error(model,out drift);Console.WriteLine("Neutral bind maximum error: "+drift);if(drift>0.0001f)throw new Exception("Neutral skin does not match the DNA mesh");
   int jaw=-1,blink=-1;for(int i=0;i<count;i++){var name=new StringBuilder(256);odmh_control_name(model,i,name,256);if(name.ToString()=="CTRL_expressions_jawOpen")jaw=i;if(name.ToString()=="CTRL_expressions_eyeBlinkL")blink=i;}
   if(jaw<0||blink<0)throw new Exception("Required expression controls are missing");
   for(int axis=0;axis<6;axis++)foreach(float sign in new[]{-1f,1f}){
    var motion=new float[6];motion[axis]=sign;if(odmh_evaluate(model,new float[count],count,motion,error,error.Capacity)==0)throw new Exception(error.ToString());
    var posed=new float[size];odmh_vertices(model,posed,size);int changed=0;for(int i=0;i<size;i++){if(float.IsNaN(posed[i])||float.IsInfinity(posed[i]))throw new Exception("Nonfinite head pose");if(Math.Abs(posed[i]-neutral[i])>0.00001)changed++;}if(changed<20)throw new Exception("Head axis did not deform geometry: "+axis);
   }
   foreach(int control in new[]{jaw,blink}){var values=new float[count];values[control]=1;if(odmh_evaluate(model,values,count,new float[6],error,error.Capacity)==0)throw new Exception(error.ToString());var points=new float[size];odmh_vertices(model,points,size);int changed=0;for(int i=0;i<size;i++){if(float.IsNaN(points[i])||float.IsInfinity(points[i]))throw new Exception("Nonfinite pose");if(Math.Abs(points[i]-neutral[i])>0.00001)changed++;}Console.WriteLine("Control "+control+": "+changed+" changed vertex components");if(changed<20)throw new Exception("Expression did not deform actual geometry");}
   if(odmh_lod_count(model)!=4)throw new Exception("Expected four preview LODs");
   int previous=size+1;
   for(int level=0;level<4;level++){
    if(odmh_set_lod(model,level,error,error.Capacity)==0)throw new Exception(error.ToString());
    int length=odmh_vertices(model,null,0);Console.WriteLine("LOD "+(level+1)+": "+length/3+" vertices");
    if(length<=0||length>=previous)throw new Exception("LOD should reduce actual geometry");previous=length;
    odmh_evaluate(model,new float[count],count,new float[6],error,error.Capacity);odmh_neutral_error(model,out drift);
    if(drift>.0001f)throw new Exception("LOD neutral bind drift: "+level);
    var rest=new float[length];odmh_vertices(model,rest,length);var values=new float[count];values[jaw]=1;
    if(odmh_evaluate(model,values,count,new float[6],error,error.Capacity)==0)throw new Exception(error.ToString());
    var posed=new float[length];odmh_vertices(model,posed,length);int changed=0;
    for(int i=0;i<length;i++){if(float.IsNaN(posed[i])||float.IsInfinity(posed[i]))throw new Exception("Nonfinite LOD pose");if(Math.Abs(posed[i]-rest[i])>.00001f)changed++;}
    if(changed<20)throw new Exception("LOD lost expression deformation");
   }
   if(odmh_set_lod(model,4,error,error.Capacity)!=0||odmh_set_lod(model,-1,error,error.Capacity)!=0)throw new Exception("Invalid LOD must be rejected");
   odmh_set_lod(model,0,error,error.Capacity);
   var watch=System.Diagnostics.Stopwatch.StartNew();for(int frame=0;frame<60;frame++){var values=new float[count];values[jaw]=frame/60f;odmh_evaluate(model,values,count,new float[6],error,error.Capacity);}Console.WriteLine("60 full mesh solves: "+watch.ElapsedMilliseconds+" ms");
   using(var window=new System.Windows.Forms.Form()){window.ShowInTaskbar=false;window.StartPosition=System.Windows.Forms.FormStartPosition.Manual;window.Location=new System.Drawing.Point(-30000,-30000);window.ClientSize=new System.Drawing.Size(640,640);window.Show();
    var closeup=new byte[640*640*4];odmh_evaluate(model,new float[count],count,new float[6],error,error.Capacity);
    if(odmh_capture_layers(model,window.Handle,640,640,new float[]{0,0,0,0,40,2},1,0,0,closeup,closeup.Length,error,error.Capacity)==0)throw new Exception(error.ToString());
    SaveImage(closeup,Path.Combine(args[2],"metahuman-eyes.png"));
    var bytes=new byte[640*640*4];if(odmh_capture(model,window.Handle,640,640,new float[]{0,0,0,0,40,1},1,0,bytes,bytes.Length,error,error.Capacity)==0)throw new Exception(error.ToString());
    var wire=new byte[bytes.Length];var empty=new byte[bytes.Length];var view=new float[]{0,0,0,0,40,1};
    if(odmh_capture_layers(model,window.Handle,640,640,view,0,1,0,wire,wire.Length,error,error.Capacity)==0||odmh_capture_layers(model,window.Handle,640,640,view,0,0,0,empty,empty.Length,error,error.Capacity)==0)throw new Exception(error.ToString());
    int surfacePixels=0,wirePixels=0,green=0,amber=0;
    for(int i=0;i<wire.Length;i+=4){
     if(empty[i]!=empty[0]||empty[i+1]!=empty[1]||empty[i+2]!=empty[2])throw new Exception("Hidden layers left visible mesh pixels");
     if(wire[i]!=empty[i]||wire[i+1]!=empty[i+1]||wire[i+2]!=empty[i+2])wirePixels++;
     if(bytes[i]!=empty[i]||bytes[i+1]!=empty[i+1]||bytes[i+2]!=empty[i+2])surfacePixels++;
     if(wire[i+1]>200&&wire[i+2]<100&&wire[i]>120)green++;
     if(wire[i+2]>220&&wire[i+1]>130&&wire[i+1]<200&&wire[i]<100)amber++;
    }
    Console.WriteLine("Solid/wire pixels: "+surfacePixels+"/"+wirePixels+"; left/right eye colours: "+green+"/"+amber);
    if(wirePixels<500||surfacePixels<=wirePixels||green<10||amber<10)throw new Exception("Independent surface/topology layers or eye section colours failed");
    using(var image=new System.Drawing.Bitmap(640,640,System.Drawing.Imaging.PixelFormat.Format32bppArgb)){var data=image.LockBits(new System.Drawing.Rectangle(0,0,640,640),System.Drawing.Imaging.ImageLockMode.WriteOnly,image.PixelFormat);Marshal.Copy(bytes,0,data.Scan0,bytes.Length);image.UnlockBits(data);image.Save(Path.Combine(args.Length>2?args[2]:Path.Combine(Path.GetDirectoryName(args[0]),"../Diagnostics"),"metahuman-native.png"));}
   }
   odmh_evaluate(model,new float[count],count,new float[6],error,error.Capacity);odmh_neutral_error(model,out drift);if(drift>0.0001f)throw new Exception("Neutral reset retained a previous pose");Console.WriteLine("PASS: standalone DNA geometry, RigLogic jaw/blink, six head axes, finite skinning, neutral reset");return 0;
  }catch(Exception ex){Console.WriteLine(ex);return 1;}finally{odmh_close(model);}
 }
}

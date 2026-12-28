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
   var watch=System.Diagnostics.Stopwatch.StartNew();for(int frame=0;frame<60;frame++){var values=new float[count];values[jaw]=frame/60f;odmh_evaluate(model,values,count,new float[6],error,error.Capacity);}Console.WriteLine("60 full mesh solves: "+watch.ElapsedMilliseconds+" ms");
   using(var window=new System.Windows.Forms.Form()){window.ShowInTaskbar=false;window.StartPosition=System.Windows.Forms.FormStartPosition.Manual;window.Location=new System.Drawing.Point(-30000,-30000);window.ClientSize=new System.Drawing.Size(640,640);window.Show();
    var bytes=new byte[640*640*4];if(odmh_capture(model,window.Handle,640,640,new float[]{0,0,0,0,40,1},1,0,bytes,bytes.Length,error,error.Capacity)==0)throw new Exception(error.ToString());
    using(var image=new System.Drawing.Bitmap(640,640,System.Drawing.Imaging.PixelFormat.Format32bppArgb)){var data=image.LockBits(new System.Drawing.Rectangle(0,0,640,640),System.Drawing.Imaging.ImageLockMode.WriteOnly,image.PixelFormat);Marshal.Copy(bytes,0,data.Scan0,bytes.Length);image.UnlockBits(data);image.Save(Path.Combine(args.Length>2?args[2]:Path.Combine(Path.GetDirectoryName(args[0]),"../Diagnostics"),"metahuman-native.png"));}
   }
   odmh_evaluate(model,new float[count],count,new float[6],error,error.Capacity);odmh_neutral_error(model,out drift);if(drift>0.0001f)throw new Exception("Neutral reset retained a previous pose");Console.WriteLine("PASS: standalone DNA geometry, RigLogic jaw/blink, six head axes, finite skinning, neutral reset");return 0;
  }catch(Exception ex){Console.WriteLine(ex);return 1;}finally{odmh_close(model);}
 }
}

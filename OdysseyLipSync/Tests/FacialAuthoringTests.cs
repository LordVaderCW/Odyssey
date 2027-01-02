using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using WF=System.Windows.Forms;
using UI=OdysseyLipSync.UI;
using App=OdysseyLipSync.Application;
using C=OdysseyLipSync.Controls;
using Odyssey.Classes.Systems.Dialogue.Animation;
using Odyssey.Classes.Systems.Dialogue.Expressions;
using Odyssey.Classes.Systems.Dialogue.Characters;
using Odyssey.Classes.Systems.Dialogue.Serialization;
internal static class FacialAuthoringTests
{
 [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool ShowWindow(IntPtr window,int command);
 [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr window);
 [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool IsWindowEnabled(IntPtr window);
 static int checks;
 const BindingFlags Flags=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
 static object Field(object o,string n){return o.GetType().GetField(n,Flags).GetValue(o);}
 static object Call(object o,string n,params object[] args){return o.GetType().GetMethod(n,Flags).Invoke(o,args);}
 static void Check(bool c,string n){checks++;if(!c)throw new Exception(n);}
 static void Near(double a,double b,string n){Check(Math.Abs(a-b)<1e-7,n+": "+a);}
 static object Row(C.FacialSetupControl c,string id){foreach(var r in (IEnumerable)Field(c,"rows_"))if(((FacialLayerDefinition)Field(r,"Definition")).Id==id)return r;throw new Exception(id);}
 static void Pose(C.FacialSetupControl c,string id,int amount){var r=Row(c,id);((WF.CheckBox)Field(r,"Enabled")).Checked=true;var s=(C.OdysseyStrengthSlider)Field(r,"Slider");s.Value=amount;Call(c,"PreviewLayer",s,EventArgs.Empty);}
 static object Bar(C.FacialSetupControl c,string group){foreach(var b in (IEnumerable)Field(c,"presetBars_"))if((string)Field(b,"Group")==group)return b;throw new Exception(group);}
 static void Preset(C.FacialSetupControl c,string group,string name,string action){var b=Bar(c,group);((WF.ComboBox)Field(b,"Names")).Text=name;using(var button=new WF.Button{Name=action,Tag=b})Call(c,"PoseAction",button,EventArgs.Empty);}
 static WF.Button Header(C.FacialSetupControl c,string title){foreach(DictionaryEntry p in (IDictionary)Field(c,"sectionStates_")){var b=(WF.Button)p.Key;if(b.Text.Substring(2)==title)return b;}throw new Exception(title);}
 static object Target(C.FacialSetupControl c,string id){foreach(var r in (IEnumerable)Field(c,"influenceRows_"))if(((FacialLayerDefinition)Field(Field(r,"Target"),"Definition")).Id==id)return r;throw new Exception(id);}
 static void InfluencePreset(C.FacialSetupControl c,string name,string action){((WF.ComboBox)Field(c,"influencePresets_")).Text=name;using(var b=new WF.Button{Name=action})Call(c,"InfluencePreset",b,EventArgs.Empty);}
 static void Capture(WF.Control control,string path){control.Refresh();WF.Application.DoEvents();System.Threading.Thread.Sleep(300);WF.Application.DoEvents();using(var bmp=new Bitmap(control.Width,control.Height))using(var g=Graphics.FromImage(bmp)){g.CopyFromScreen(control is WF.Form?control.Location:control.PointToScreen(Point.Empty),Point.Empty,bmp.Size);bmp.Save(path);}}
 static FacialControlDefinition Control(string id){foreach(var c in FacialLayerAuthoring.Controls)if(c.Positive.Id==id)return c;throw new Exception(id);}
 [System.Runtime.InteropServices.DllImport("OdysseyMetaHuman.dll",CallingConvention=System.Runtime.InteropServices.CallingConvention.Cdecl)] static extern IntPtr odmh_open([System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.LPWStr)] string path,System.Text.StringBuilder error,int capacity);
 [System.Runtime.InteropServices.DllImport("OdysseyMetaHuman.dll",CallingConvention=System.Runtime.InteropServices.CallingConvention.Cdecl)] static extern void odmh_close(IntPtr model);
 [System.Runtime.InteropServices.DllImport("OdysseyMetaHuman.dll",CallingConvention=System.Runtime.InteropServices.CallingConvention.Cdecl)] static extern int odmh_control_count(IntPtr model);
 [System.Runtime.InteropServices.DllImport("OdysseyMetaHuman.dll",CallingConvention=System.Runtime.InteropServices.CallingConvention.Cdecl)] static extern int odmh_control_name(IntPtr model,int index,System.Text.StringBuilder name,int capacity);
 [System.Runtime.InteropServices.DllImport("OdysseyMetaHuman.dll",CallingConvention=System.Runtime.InteropServices.CallingConvention.Cdecl)] static extern int odmh_evaluate(IntPtr model,float[] values,int count,float[] head,System.Text.StringBuilder error,int capacity);
 [System.Runtime.InteropServices.DllImport("OdysseyMetaHuman.dll",CallingConvention=System.Runtime.InteropServices.CallingConvention.Cdecl)] static extern int odmh_vertices(IntPtr model,float[] values,int capacity);
 static void NativeEarChecks(){
  var error=new System.Text.StringBuilder(2048);var model=odmh_open(Path.Combine(Path.GetDirectoryName(typeof(C.FacialSetupControl).Assembly.Location),"Resources/MetaHuman/face.dna"),error,error.Capacity);Check(model!=IntPtr.Zero,"installed DNA opens for ear verification");
  try{int count=odmh_control_count(model),size=odmh_vertices(model,null,0);var neutral=new float[size];odmh_vertices(model,neutral,size);
   foreach(string side in new[]{"L","R"}){int index=-1;for(int i=0;i<count;i++){var name=new System.Text.StringBuilder(256);odmh_control_name(model,i,name,256);if(name.ToString()=="CTRL_expressions_earUp"+side)index=i;}Check(index>=0,"native rig exposes ear "+side);var values=new float[count];values[index]=1;Check(odmh_evaluate(model,values,count,new float[6],error,error.Capacity)!=0,"native ear evaluates "+side);var posed=new float[size];odmh_vertices(model,posed,size);int changed=0;for(int i=0;i<size;i++)if(Math.Abs(posed[i]-neutral[i])>0.00001)changed++;Check(changed>20,"ear "+side+" deforms actual mesh: "+changed);}
  }finally{odmh_close(model);}
 }
 static void SdkChecks(){
  var source=Control("Happy");var target=Control("Eyes_eyeLookRightL");var a=new FacialAnimation{Duration=8,FramesPerSecond=60};
  FacialLayerAuthoring.SetControlKey(a,source,0,1,true,FacialInterpolation.Linear);
  FacialLayerAuthoring.SetInfluenceKey(a,source,target,2,.8,FacialInterpolation.Linear);FacialLayerAuthoring.SetInfluenceKey(a,source,target,4,-.4,FacialInterpolation.Linear);
  string positive=FacialLayerAuthoring.InfluenceChannel(source.Positive,target.Positive),negative=FacialLayerAuthoring.InfluenceChannel(source.Positive,target.Negative);
  Near(a.Evaluate(positive,2),.8,"positive influence key");Near(a.Evaluate(positive,4),0,"reversal zeros positive direction");Near(a.Evaluate(negative,4),.4,"reversal keys negative direction");
  var preview=new Dictionary<string,double>{{positive,0},{negative,.9}};Near(MetaHumanFaceMap.EvaluatePreview(a,2,null,null,preview)["CTRL_expressions_eyeLookLeftL"],.9,"transient influence overrides animation without mutation");Near(a.Evaluate(positive,2),.8,"audition leaves stored keys intact");
  var locked=a.Curves.Find(c=>c.Channel==positive);locked.Locked=true;bool rejected=false;try{FacialLayerAuthoring.SetInfluenceKey(a,source,target,3,.5,FacialInterpolation.Linear);}catch(InvalidOperationException){rejected=true;}Check(rejected&&locked.Keys.Count==3,"locked influence edit rejected before mutation");
  Check(source.Positive.Pose.ContainsKey("CTRL_expressions_mouthCornerPullL"),"manual Happy includes lower face");Check(!UpperFaceAuthoring.Preset(FacialEmotion.Happy,1).ContainsKey("mouthCornerPullL"),"automatic upper-face presets preserve speech behaviour");
  Check(Control("Ears_earUpL").Positive.Pose.ContainsKey("CTRL_expressions_earUpL")&&Control("Ears_earUpR").Positive.Pose.ContainsKey("CTRL_expressions_earUpR"),"supported DNA ear controls exposed");
  var export=new FacialAnimation{Duration=1,FramesPerSecond=30};FacialLayerAuthoring.SetControlKey(export,source,0,1,true,FacialInterpolation.Linear);FacialLayerAuthoring.SetInfluenceKey(export,source,Control("Ears_earUpL"),0,.65,FacialInterpolation.Linear);
  var baked=MetaHumanFaceMap.BakePreview(export,null,System.Threading.CancellationToken.None);Near(baked.Evaluate("CTRL_expressions_earUpL",0),.65,"influence is baked to ordinary FDS curves");Check(Odyssey.Classes.Systems.Dialogue.Export.UnrealCurveTableExporter.Write(baked,System.Threading.CancellationToken.None).Contains("CTRL_expressions_earUpL,"),"baked ears remain compatible with existing Unreal curve export");
 }
 static void LowerFaceChecks(C.FacialSetupControl c,App.DocumentSession session){
  var left=Row(c,"Mouth_mouthCornerPullL");var right=Row(c,"Mouth_mouthCornerPullR");var symmetry=(WF.CheckBox)Field(left,"Link");var opposite=(WF.CheckBox)Field(right,"Link");
  symmetry.Checked=false;Pose(c,"Mouth_mouthCornerPullL",25);Pose(c,"Mouth_mouthCornerPullR",75);
  Near(session.LayerPreview[Control("Mouth_mouthCornerPullL").Negative.WeightChannel],.5,"independent left corner lowers");Near(session.LayerPreview[Control("Mouth_mouthCornerPullR").Positive.WeightChannel],.5,"independent right corner raises");
  Call(opposite,"OnClick",EventArgs.Empty);Check(symmetry.Checked&&opposite.Checked,"clicking either symmetry icon synchronizes both toggles");Check(((C.OdysseyStrengthSlider)Field(left,"Slider")).Value==75,"enabling right symmetry uses that track as source");
  Call(symmetry,"OnClick",EventArgs.Empty);Check(!symmetry.Checked&&!opposite.Checked,"either button unlinks both tracks");
  var global=(WF.CheckBox)Field(c,"globalSymmetry_");
  var revision=session.EditRevision;
  int leftValue=((C.OdysseyStrengthSlider)Field(left,"Slider")).Value;
  Call(global,"OnClick",EventArgs.Empty);
  foreach(var r in (IEnumerable)Field(c,"rows_"))if(Field(r,"Link")!=null)Check(((WF.CheckBox)Field(r,"Link")).Checked,"global links every pair");
  Check(global.Checked&&session.EditRevision==revision&&((C.OdysseyStrengthSlider)Field(left,"Slider")).Value==leftValue,"linking all controls preserves the pose and revision");
  Call(symmetry,"OnClick",EventArgs.Empty);Check(!global.Checked&&!opposite.Checked,"unlinking an individual pair clears the global indicator");
  Call(global,"OnClick",EventArgs.Empty);Call(global,"OnClick",EventArgs.Empty);
  foreach(var r in (IEnumerable)Field(c,"rows_"))if(Field(r,"Link")!=null)Check(!((WF.CheckBox)Field(r,"Link")).Checked,"global unlinks every pair");
  ((WF.CheckBox)Field(c,"influenceLink_")).Checked=true;
  var blend=new Dictionary<string,int>{{"Mouth_mouthCornerPullL",25},{"Mouth_mouthCornerPullR",75},{"Jaw_jawOpen",63},{"Cheek_eyeCheekRaiseL",31},{"Cheek_eyeCheekRaiseR",72}};
  foreach(var pair in blend)Pose(c,pair.Key,pair.Value);int face=((C.OdysseyStrengthSlider)Field(Row(c,"Angry"),"Slider")).Value;
  Preset(c,"Lower Face","Combined pose","Save");var saved=C.FacialAuthoringLibrary.Load().Poses.Find(p=>p.Group=="Lower Face"&&p.Name=="Combined pose");
  int count=0;foreach(var definition in FacialLayerAuthoring.Controls)if(C.FacialPoseGroups.Contains("Lower Face",definition.Positive.Group))count++;Check(saved.Values.Count==count,"combined preset includes every mouth, jaw and cheek control");
  foreach(var pair in blend)Pose(c,pair.Key,0);Preset(c,"Lower Face","Combined pose","Use");foreach(var pair in blend)Check(((C.OdysseyStrengthSlider)Field(Row(c,pair.Key),"Slider")).Value==pair.Value,"combined pose restores "+pair.Key);
  Check(((C.OdysseyStrengthSlider)Field(Row(c,"Angry"),"Slider")).Value==face,"lower-face pose leaves Face Expression untouched");
  Check(((WF.Button)Field(Bar(c,"Lower Face"),"Save")).BackColor==Color.FromArgb(8,122,88),"combined pose saved indicator covers all tracks");Pose(c,"Jaw_jawOpen",42);Check(((WF.Button)Field(Bar(c,"Lower Face"),"Save")).BackColor==Color.FromArgb(192,57,57),"jaw edit marks shared pose dirty");Preset(c,"Lower Face","Combined pose","Use");
  session.Seek(6);Preset(c,"Lower Face","Combined pose","Use");Preset(c,"Lower Face","Combined pose","Key pose");
  foreach(var pair in blend){var control=Control(pair.Key);Near(session.Animation.Evaluate(control.Positive.WeightChannel,6),control.PositiveStrength(pair.Value/100.0),"one pose action keys each lower-face group");}
  session.Undo();foreach(var pair in blend){var curve=session.Animation.Curves.Find(x=>x.Channel==Control(pair.Key).Positive.WeightChannel);Check(curve==null||!curve.Keys.Exists(k=>k.Time==6),"one undo removes all lower-face pose keys");}
  session.Redo();session.Seek(7);session.AutoKey=true;Preset(c,"Lower Face","Combined pose","Use");session.AutoKey=false;Near(session.Animation.Evaluate(Control("Jaw_jawOpen").Positive.WeightChannel,7),.63,"shared Lower Face preset supports AutoKey");
 }
 static void MigrationChecks(string directory){
  string previous=Environment.GetEnvironmentVariable("ODYSSEY_AUTHORING_SETTINGS_PATH");string path=Path.Combine(directory,"legacy-lower-face.json");Environment.SetEnvironmentVariable("ODYSSEY_AUTHORING_SETTINGS_PATH",path);
  try{var legacy=new C.FacialAuthoringLibrary();foreach(string group in new[]{"Mouth","Jaw","Cheek"}){var preset=new C.FacialAuthoringPreset{Name="Favourite",Group=group};string id=group=="Mouth"?"Mouth_mouthCornerPullL":group=="Jaw"?"Jaw_jawOpen":"Cheek_eyeCheekRaiseL";preset.Values[id]=new C.FacialPoseValue{Position=37,Enabled=true};legacy.Poses.Add(preset);}legacy.Save();
   using(var session=new App.DocumentSession())using(var control=new C.FacialSetupControl(session)){var names=(WF.ComboBox)Field(Bar(control,"Lower Face"),"Names");Check(names.Items.Count==3,"legacy presets available in the one shared selector");Preset(control,"Lower Face","Favourite (Jaw)","Use");Check(((C.OdysseyStrengthSlider)Field(Row(control,"Jaw_jawOpen"),"Slider")).Value==37,"legacy jaw strength preserved");Check(((C.OdysseyStrengthSlider)Field(Row(control,"Mouth_mouthCornerPullL"),"Slider")).Value==50,"legacy preset fills missing bipolar controls with neutral");Call(control,"SaveLibrary");}
   var migrated=C.FacialAuthoringLibrary.Load();Check(migrated.Poses.Count==6&&migrated.LowerFacePresetsMigrated,"migration preserves all originals and full-group copies");
   using(var session=new App.DocumentSession())using(var control=new C.FacialSetupControl(session))Check(((WF.ComboBox)Field(Bar(control,"Lower Face"),"Names")).Items.Count==3,"reopening does not duplicate migrated presets");
  }finally{Environment.SetEnvironmentVariable("ODYSSEY_AUTHORING_SETTINGS_PATH",previous);}
 }
 static void TopologyChecks(string directory){
  string previous=Environment.GetEnvironmentVariable("ODYSSEY_AUTHORING_SETTINGS_PATH");Environment.SetEnvironmentVariable("ODYSSEY_AUTHORING_SETTINGS_PATH",Path.Combine(directory,"topology-presets.json"));
  string[] groups={"Brows & Forehead","Eyes & Eyelids","Head Direction & Tilt"};
  string[][] members={new[]{"Forehead","Brows"},new[]{"Eyes","Eyelids"},new[]{"Head Direction","Head Angle"}};
  string[][] ids={new[]{"Forehead_browRaiseInL","Brows_browRaiseInR"},new[]{"Eyes_eyeLookUpL","Eyelids_eyeBlinkR"},new[]{"HeadDirection_Lookup","HeadAngle_Tiltright"}};
  try{
   var legacy=new C.FacialAuthoringLibrary();
   for(int g=0;g<groups.Length;g++)for(int i=0;i<2;i++){var pose=new C.FacialAuthoringPreset{Name="Legacy",Group=members[g][i]};pose.Values[ids[g][i]]=new C.FacialPoseValue{Position=35+i*40,Enabled=true};legacy.Poses.Add(pose);legacy.Sections[members[g][i]=="Head Angle"?"Head Tilt":members[g][i]]=true;}legacy.Save();
   using(var session=new App.DocumentSession())using(var c=new C.FacialSetupControl(session)){
    var titles=new List<string>();foreach(WF.Control section in ((WF.FlowLayoutPanel)Field(c,"sections_")).Controls)foreach(WF.Control child in section.Controls)if(child is WF.Button)titles.Add(child.Text.Substring(2));
    Check(String.Join("|",titles.ToArray()).EndsWith("Face Expression|Brows & Forehead|Eyes & Eyelids|Ears|Lower Face|Head Direction & Tilt|Neck Position"),"anatomy groups follow top-to-bottom order");
    for(int g=0;g<groups.Length;g++){
     var header=Header(c,groups[g]);Check(header.Text.StartsWith("▾")&&!header.UseMnemonic,"merged section restores legacy expansion and displays its full title");
     var bar=Bar(c,groups[g]);Check(((WF.ComboBox)Field(bar,"Names")).Items.Count==2,"both legacy subgroup presets migrate into the shared selector");
     for(int i=0;i<2;i++){string member=members[g][i]=="Head Angle"?"Head Tilt":members[g][i];Preset(c,groups[g],"Legacy ("+member+")","Use");Check(((C.OdysseyStrengthSlider)Field(Row(c,ids[g][i]),"Slider")).Value==35+i*40,"legacy subgroup strength preserved");}
     Pose(c,ids[g][0],63);Pose(c,ids[g][1],78);Preset(c,groups[g],"Together","Save");Pose(c,ids[g][0],0);Pose(c,ids[g][1],0);Preset(c,groups[g],"Together","Use");
     Check(((C.OdysseyStrengthSlider)Field(Row(c,ids[g][0]),"Slider")).Value==63&&((C.OdysseyStrengthSlider)Field(Row(c,ids[g][1]),"Slider")).Value==78,"one combined preset restores both subgroups");
     session.Seek(g+1);Preset(c,groups[g],"Together","Key pose");for(int i=0;i<2;i++){var control=Control(ids[g][i]);Near(session.Animation.Evaluate(control.Positive.WeightChannel,g+1),control.PositiveStrength((i==0?63:78)/100.0),"combined key pose keys each member");}
     header.PerformClick();
    }
    Call(c,"SaveLibrary");
   }
   var migrated=C.FacialAuthoringLibrary.Load();Check(migrated.TopologyPresetsMigrated&&migrated.Poses.Count==15,"preserves six originals, six migrated copies and three combined poses");
   using(var session=new App.DocumentSession())using(var c=new C.FacialSetupControl(session))for(int g=0;g<groups.Length;g++){Check(((WF.ComboBox)Field(Bar(c,groups[g]),"Names")).Items.Count==3,"migration is idempotent");Check(Header(c,groups[g]).Text.StartsWith("▸"),"new collapsed state overrides legacy expanded state");}
  }finally{Environment.SetEnvironmentVariable("ODYSSEY_AUTHORING_SETTINGS_PATH",previous);}
 }
 static void CustomTransitions(string directory){
  using(var form=new WF.Form{ClientSize=new Size(350,360),StartPosition=WF.FormStartPosition.Manual,Location=new Point(-30000,-30000),ShowInTaskbar=false})
  using(var editor=new C.SpeechCurveEditor(true)){
   form.Controls.Add(editor);form.Show();UI.OdysseyThemeManager.Apply(form);WF.Application.DoEvents();
   var mode=(WF.ComboBox)Field(editor,"mode_");var graph=editor.Graph;
   var names=(WF.ComboBox)Field(editor,"names_");var numbers=(WF.NumericUpDown[])Field(editor,"handles_");
   var plot=(Rectangle)Call(graph,"Plot");
   int edits=0;editor.Changed+=delegate{edits++;};
   Action<string,Point,int> mouse=delegate(string method,Point p,int clicks){Call(graph,method,new WF.MouseEventArgs(WF.MouseButtons.Left,clicks,p.X,p.Y,0));};
   var add=(WF.Button)Field(graph,"add_");var remove=(WF.Button)Field(graph,"remove_");
   Check(add.Visible&&add.Enabled&&remove.Visible&&!remove.Enabled&&add.Right<remove.Left&&remove.Right<=graph.Width,"add and remove actions visible on graph");
   add.PerformClick();Check(remove.Enabled&&graph.Selection==1&&graph.Curve.Keys.Count==3,"Add point inserts and selects");
   Near(graph.Curve.Keys[1].Time,.5,"add button splits interval");Near(graph.Curve.Keys[1].Value,.5,"add button stays on curve");
   remove.PerformClick();Check(graph.Curve.Keys.Count==2&&!remove.Enabled,"Remove point restores endpoint pair");
   editor.Bind(new SpeechCurveSettings());edits=0;
   var mid=new Point(plot.Left+plot.Width/2,plot.Top+plot.Height/2);
   mouse("OnMouseDown",mid,2);
   Check(mode.Text=="Custom"&&editor.Settings.Points.Count==1&&edits==1,"insert selects Custom with one commit");
   for(int i=1;i<20;++i){double t=i/20.0;Near(graph.Curve.Evaluate(t),t*t*(3-2*t),"splitting preserves smoothstep");}
   mouse("OnMouseDown",mid,1);var target=new Point(mid.X-20,mid.Y-22);
   mouse("OnMouseMove",target,0);mouse("OnMouseUp",target,1);
   Check(edits==2&&editor.Settings.Points[0].Value>.6&&editor.Settings.Points[0].Time<.48,"drag repositions point with one commit");
   var handle=Point.Round((PointF)Call(graph,"HandleAt",1,1));var end=new Point(handle.X+12,handle.Y+8);
   double weight=editor.Settings.Points[0].OutWeight;
   mouse("OnMouseDown",handle,1);mouse("OnMouseMove",end,0);mouse("OnMouseUp",end,1);
   Check(edits==3&&editor.Settings.Points[0].OutWeight>weight,"outgoing handle drag changes segment weight");
   Near((double)numbers[1].Value,editor.Settings.Points[0].OutWeight,"selected point weight is shown");
   names.Text="Soft lift";using(var b=new WF.Button{Name="Save"})Call(editor,"PresetAction",b,EventArgs.Empty);
   var saved=editor.Settings;
   using(var image=new Bitmap(editor.Width,editor.Height)){editor.DrawToBitmap(image,editor.ClientRectangle);image.Save(Path.Combine(directory,"custom-transition.png"));}
   Call(graph,"OnKeyDown",new WF.KeyEventArgs(WF.Keys.Delete));Check(graph.Curve.Keys.Count==2&&editor.Settings.Points==null,"Delete removes the selected interior point");
   mouse("OnMouseDown",new Point(plot.Left,plot.Bottom),1);Call(graph,"OnKeyDown",new WF.KeyEventArgs(WF.Keys.Delete));Check(graph.Curve.Keys.Count==2,"endpoints protected");
   mode.SelectedIndex=(int)FacialInterpolation.Linear;numbers[1].Value=.45m;Check(mode.Text=="Custom"&&editor.Settings.OutWeight==.45,"numeric edit selects Custom");
   using(var other=new C.SpeechCurveEditor()){
    var list=(WF.ComboBox)Field(other,"names_");list.SelectedIndex=list.FindStringExact("Soft lift");
    Check(other.Settings.Matches(saved),"saved transition applies in another editor");
    using(var b=new WF.Button{Name="Delete"})Call(other,"PresetAction",b,EventArgs.Empty);
    Check(list.Items.Count==0&&other.Settings.Matches(saved),"deleting library entry leaves active transition intact");
   }
   var config=new CurveGenerationSettings{ReductionTolerance=0,SmoothVowelEntry=true};config.SetTransition(saved);config.Vowels=saved.Copy();
   var phones=new Odyssey.Classes.Systems.Dialogue.Phonetics.PhonemeResource();
   phones.Items.Add(new Odyssey.Classes.Systems.Dialogue.Phonetics.TimedPhoneme{Symbol="AA",Start=.2,End=.5});
   var animation=FacialAnimationGenerator.Generate(phones,60,1,null,.08,FacialInterpolation.Bezier,config);
   var selectedCurve=config.Copy();selectedCurve.SmoothVowelEntry=false;
   var shaped=FacialAnimationGenerator.Generate(phones,60,1,null,.08,FacialInterpolation.Bezier,selectedCurve);
   Check(Math.Abs(shaped.Evaluate("jawOpen",.15)-animation.Evaluate("jawOpen",.15))>.001,"custom vowel opening reaches motion when engine override is off");
   var roundtrip=PerformanceResourceSerializer.ReadAnimation(PerformanceResourceSerializer.WriteAnimation(animation));
   Check(roundtrip.GenerationSettings.Matches(config)&&roundtrip.Curves.Exists(curve=>curve.Keys.Exists(k=>k.TransitionPoint)),"generated speech has reusable custom points after animation round trip");
   using(var dialog=new OdysseyLipSync.Forms.AnimationGenerationForm(new App.ProductionManifest{GenerationSettings=config,GenerationInterpolation=FacialInterpolation.Bezier},animation,null)){
    dialog.StartPosition=WF.FormStartPosition.Manual;dialog.Location=new Point(-30000,-30000);dialog.ShowInTaskbar=false;dialog.Show();
    var large=(C.SpeechCurveEditor)Field(dialog,"editor_");var clock=System.Diagnostics.Stopwatch.StartNew();
    while(Field(Field(dialog,"preview_"),"Transition")==null&&clock.ElapsedMilliseconds<5000){WF.Application.DoEvents();System.Threading.Thread.Sleep(5);}
    var proposed=(double[])Field(Field(dialog,"preview_"),"Transition");
    Check(proposed!=null&&dialog.Settings.Matches(config)&&large.Graph.Width>400,"generation window binds custom points and exposes expanded editing surface");
    Near(proposed[200],large.Graph.Curve.Evaluate(200.0/599),"generation preview uses edited transition");
    using(var image=new Bitmap(dialog.ClientSize.Width,dialog.ClientSize.Height)){foreach(WF.Control child in dialog.Controls)child.DrawToBitmap(image,child.Bounds);image.Save(Path.Combine(directory,"custom-generation.png"));}
    var rate=(WF.ComboBox)Field(dialog,"rate_");var lead=(WF.NumericUpDown)Field(dialog,"lead_");
    var tolerance=(WF.NumericUpDown)Field(dialog,"reduction_");
    foreach(var n in new[]{lead,tolerance})Check(n.Height>=UI.OdysseyThemeManager.Scale(n,UI.OdysseyControlSettings.Current.FieldHeight)&&n.Parent.ClientRectangle.Contains(n.Bounds),"generation numeric field fits "+n.AccessibleName+" "+n.Bounds+" in "+n.Parent.ClientRectangle);
    Check(rate.Height>=24&&rate.Parent.ClientRectangle.Contains(rate.Bounds),"generation FPS selector fits");
    var preview=(OdysseyLipSync.Forms.GenerationCurvePreview)Field(dialog,"preview_");
    var existing=(WF.CheckBox)Field(dialog,"current_");var candidate=(WF.CheckBox)Field(dialog,"proposed_");
    existing.Checked=false;candidate.Checked=false;Check(existing.Checked,"comparison always shows at least one curve");
    candidate.Checked=true;
    double span=preview.Span;Call(preview,"View",span*.2,span*.25);Near(preview.Span,span*.25,"preview zoom");
    Call(preview,"OnMouseDown",new WF.MouseEventArgs(WF.MouseButtons.Middle,1,160,60,0));
    Call(preview,"OnMouseMove",new WF.MouseEventArgs(WF.MouseButtons.Middle,1,80,60,0));
    Call(preview,"OnMouseUp",new WF.MouseEventArgs(WF.MouseButtons.Middle,1,80,60,0));
    Check(preview.Offset>span*.2,"preview middle drag pans");
    preview.Fit();Near(preview.Span,span,"preview fits the original clip");
    Call(dialog,"Reset",null,EventArgs.Empty);
    Check(dialog.Settings.Vowels.Matches(config.Vowels)&&dialog.Settings.SmoothVowelEntry,"defaults preserve speech settings");
    ((WF.Button)Field(dialog,"revert_")).PerformClick();
    Check(dialog.Settings.Matches(config)&&dialog.Interpolation==FacialInterpolation.Bezier,"revert restores original points and handles");
    dialog.Size=dialog.MinimumSize;WF.Application.DoEvents();
    Check(large.Graph.Width>400&&large.Graph.Height>140&&preview.Height>140,"both plots remain usable at minimum size");
    using(var image=new Bitmap(dialog.ClientSize.Width,dialog.ClientSize.Height)){foreach(WF.Control child in dialog.Controls)child.DrawToBitmap(image,child.Bounds);image.Save(Path.Combine(directory,"generation-minimum.png"));}
    dialog.Close();
   }
   string fixture=Environment.GetEnvironmentVariable("ODYSSEY_GENERATION_PREVIEW_FIXTURE");
   if(!String.IsNullOrEmpty(fixture)){
    var recording=DialogueProjectSerializer.Load(fixture);var line=recording.Lines[0];
    var manifest=new App.ProductionManifest{FramesPerSecond=recording.FramesPerSecond,AnticipationSeconds=recording.AnticipationSeconds,GenerationInterpolation=recording.GenerationInterpolation,GenerationSettings=recording.GenerationSettings};
    using(var dialog=new OdysseyLipSync.Forms.AnimationGenerationForm(manifest,line.Animation,line.Phonemes)){
     dialog.StartPosition=WF.FormStartPosition.Manual;dialog.Location=new Point(-30000,-30000);dialog.ShowInTaskbar=false;dialog.Show();
     var preview=(OdysseyLipSync.Forms.GenerationCurvePreview)Field(dialog,"preview_");var clock=System.Diagnostics.Stopwatch.StartNew();
     while(preview.Transition==null&&clock.Elapsed.TotalSeconds<15){WF.Application.DoEvents();System.Threading.Thread.Sleep(5);}
     Check(preview.Transition!=null&&preview.Span>1,"recording track preview ready");
     foreach(string theme in new[]{"Light","Dark"}){
      UI.OdysseyThemeManager.SetPreset(theme);UI.OdysseyThemeManager.Apply(dialog);WF.Application.DoEvents();
      using(var image=new Bitmap(dialog.ClientSize.Width,dialog.ClientSize.Height)){foreach(WF.Control child in dialog.Controls)child.DrawToBitmap(image,child.Bounds);image.Save(Path.Combine(directory,"generation-"+theme+".png"));}
     }
     UI.OdysseyThemeManager.SetPreset("Light");dialog.Close();
    }
   }
   var isolated=config.Copy();isolated.Points[0].Value=.03;Check(!config.Matches(isolated)&&config.Points[0].Value>.6,"deep copy of points");
   isolated.Points[0].Time=double.NaN;bool rejected=false;try{isolated.Validate();}catch(FormatException){rejected=true;}Check(rejected,"reject invalid point");
   var source=new FacialCurve{Channel="jawOpen"};source.Keys.Add(new FacialKey{Time=0,Value=.2});source.Keys.Add(new FacialKey{Time=.5,Value=.9});source.Keys.Add(new FacialKey{Time=1,Value=.2});
   for(int run=0;run<2;run++){
    FacialAnimationGenerator.ConfigureCurve(source,FacialInterpolation.Bezier,config);
    Check(source.Keys.Count==5,"refitting does not duplicate interior points");
    var shape=saved.CreateCurve();
    for(int j=0;j<=20;j++){double t=j/20.0;Near(source.Evaluate(.5*t),.2+.7*shape.Evaluate(t),"rising fit");Near(source.Evaluate(.5+.5*t),.9-.7*shape.Evaluate(t),"falling fit");}
   }
   using(var session=new App.DocumentSession()){
    session.AddLine();var next=session.CaptureGenerationSettings();next.Settings=config;next.Interpolation=FacialInterpolation.Bezier;session.CommitGenerationSettings(next);
    var path=Path.Combine(directory,"multi-point.json");session.Save(path);
    Check(DialogueProjectSerializer.Load(path).GenerationSettings.Matches(config),"transition points survive project round trip");
    session.Undo();Check(session.Project.GenerationSettings.Points==null,"transition undo");session.Redo();Check(session.Project.GenerationSettings.Matches(config),"transition redo");
   }
  }
 }
 public static int Run(string directory)
 {
  checks=0;var preferences=UI.OdysseyControlSettings.Current;var instant=preferences.Copy();instant.SectionTransitionMs=0;UI.OdysseyControlSettings.Apply(instant);
  try{
   CustomTransitions(directory);
   using(var session=new App.DocumentSession())using(var form=new WF.Form{TopMost=true,ClientSize=new Size(360,850),Location=new Point(30,30),StartPosition=WF.FormStartPosition.Manual})
   using(var c=new C.FacialSetupControl(session)){
    form.Controls.Add(c);form.Show();ShowWindow(form.Handle,5);WF.Application.DoEvents();
    foreach(var r in (IEnumerable)Field(c,"rows_")){
     var key=(WF.Button)Field(r,"Key");var remove=(WF.Button)Field(r,"Remove");var reset=(WF.Button)Field(r,"Reset");var slider=(WF.Control)Field(r,"Slider");var value=(WF.Control)Field(r,"Value");var enabled=(WF.CheckBox)Field(r,"Enabled");
     Check(key.Size==new Size(24,24)&&remove.Size==new Size(24,24),"key buttons remain 24px square after theme metrics");
     Check(key.Image!=null&&remove.Image!=null&&key.Text.Length==0&&remove.Text.Length==0,"centered image-only key buttons");
     foreach(WF.Control action in key.Parent.Controls)Check(action.Bottom<=key.Parent.ClientSize.Height&&action.Right<=key.Parent.ClientSize.Width,"compact actions remain inside their row");
     var area=(WF.TableLayoutPanel)slider.Parent;var label=area.GetControlFromPosition(0,0);var influence=(WF.Button)area.GetControlFromPosition(4,0);
     Check(label.Right<=key.Left&&key.Right<=remove.Left&&remove.Right<=influence.Left&&influence.Right<=reset.Left,"label and actions share the upper line");
     Check(label.Bottom<=slider.Top&&enabled.Right<=slider.Left&&slider.Right==value.Left,"Checkbox, slider and percentage share the lower line");
     foreach(var control in new WF.Control[]{slider,value,enabled})Check(area.GetRow(control)==1,"slider controls occupy the second row");
     foreach(var control in new WF.Control[]{key,remove,influence,reset})Check(area.GetRow(control)==0,"actions share the label row");
     Check(influence.Text.Length==0&&influence.Image!=null&&influence.Size==new Size(24,24)&&influence.AccessibleName.EndsWith(" influence"),"influence icon is compact and accessible: "+influence.Size+" / "+influence.Text+" / "+influence.AccessibleName);
     Check(reset.Size==new Size(24,24)&&reset.Image!=null&&reset.Text.Length==0,"each track has compact reset icon");
     Check(((WF.ToolTip)Field(c,"tips_")).GetToolTip(slider).Length==0,"no slider thumb tooltip");
     Check(value.Width>=WF.TextRenderer.MeasureText("100%",value.Font).Width,"percentage cell fits 100 percent without clipping");
     Check(enabled.Text==""&&enabled.AccessibleName.StartsWith("Enable ")&&((WF.ToolTip)Field(c,"tips_")).GetToolTip(enabled)==enabled.AccessibleName,"enable toggle keeps a tooltip and accessible name");
     var strength=(C.OdysseyStrengthSlider)slider;var original=((FacialControlDefinition)Field(r,"Control")).Name;
     Check(area.GetRow(label)==0&&area.GetColumnSpan(label)==2&&label.Font.SizeInPoints<slider.Font.SizeInPoints,"small caption leaves space for actions");
     Check(label.Height>=WF.TextRenderer.MeasureText(label.Text,label.Font).Height,"small caption fits vertically");
     Check(label.Text==original,"track label identifies its complete movement and side: "+original);
     Check(label.Width>=WF.TextRenderer.MeasureText(label.Text,label.Font).Width,"full track label fits without ellipsis: "+label.Text+" / "+label.Width);
     Check(slider.Width>=220,"track retains usable drag width alongside the full label");
     bool vertical=strength.RightCaption=="↑"||strength.RightCaption=="↓";
     if(vertical){Check(strength.LeftCaption==(((FacialControlDefinition)Field(r,"Control")).Negative==null?"":"↓"),"vertical markers describe movement range");}
     else Check(strength.LeftCaption==(System.Text.RegularExpressions.Regex.IsMatch(original,@"\bleft\b",System.Text.RegularExpressions.RegexOptions.IgnoreCase)?"L":"")&&strength.RightCaption==(System.Text.RegularExpressions.Regex.IsMatch(original,@"\bright\b",System.Text.RegularExpressions.RegexOptions.IgnoreCase)?"R":""),"horizontal direction markers preserved");
     Check(area.RowCount==2&&area.Height==46,"tracks use a compact caption and control row");
     var symmetry=(WF.CheckBox)Field(r,"Link");if(Field(r,"Pair")!=null){Check(symmetry is C.FacialSymmetryButton&&symmetry.Text==""&&symmetry.Size==new Size(24,24),"symmetry is an image-only 24px toggle");Check(symmetry.Parent==area&&area.GetRow(symmetry)==0&&reset.Right<=symmetry.Left&&symmetry.Right<=area.Width,"symmetry follows reset on the label row");}

    }
    foreach(var b in (IEnumerable)Field(c,"presetBars_")){
     var names=(WF.ComboBox)Field(b,"Names");bool label=false;int icons=0;
     foreach(WF.Control child in names.Parent.Controls){if(child is WF.Label&&child.Text=="Pose:"&&child.Right<=names.Left)label=true;
      if(child is WF.FlowLayoutPanel)foreach(WF.Control action in child.Controls){var button=action as WF.Button;if(button!=null&&button.Tag==b){Check(button.Text.Length==0&&button.Image!=null&&button.Size==new Size(24,24)&&button.AccessibleName.Length>0,"pose action has compact icon and accessible name");icons++;}}
     }Check(label&&icons==3,"group includes labelled pose dropdown and three actions, without Use");
    }

    var snap=(WF.ComboBox)Field(c,"snap_");Check(snap.Parent.Parent==c&&snap.Parent.Dock==WF.DockStyle.Top,"facial toolbar lives above the scrolling sections");
    Check(Header(c,"Lower Face")!=null,"mouth, jaw and cheeks share Lower Face section");
    int lowerBars=0;foreach(var bar in (IEnumerable)Field(c,"presetBars_")){string group=(string)Field(bar,"Group");Check(group!="Mouth"&&group!="Jaw"&&group!="Cheek","old separate lower-face pose groups removed");if(group=="Lower Face"){lowerBars++;Check(((WF.ComboBox)Field(bar,"Names")).Parent==Header(c,"Lower Face").Tag,"shared pose selector belongs to Lower Face");}}Check(lowerBars==1,"exactly one Lower Face pose selector");
    foreach(var id in new[]{"Mouth_mouthCornerPullL","Mouth_mouthCornerPullR","Brows_browRaiseInL","Eyes_eyeLookUpR","HeadPosition_Up"}){var slider=(C.OdysseyStrengthSlider)Field(Row(c,id),"Slider");Check(slider.LeftCaption=="↓"&&slider.RightCaption=="↑","bipolar vertical axis has D/U endpoints: "+id);}
    Check(((C.OdysseyStrengthSlider)Field(Row(c,"Mouth_mouthLowerLipDepressL"),"Slider")).RightCaption=="↓","lower-lip depression endpoint is Down");
    var sample=(C.OdysseyStrengthSlider)Field(Row(c,"Angry"),"Slider");
    foreach(var step in new[]{0,1,2,5,10,20,25}){snap.SelectedItem=step==0?"Off":step.ToString();foreach(var r in (IEnumerable)Field(c,"rows_"))Check(((C.OdysseyStrengthSlider)Field(r,"Slider")).SnapPercent==step,"snap applied to every track");
     foreach(int raw in new[]{0,7,23,48,51,87,100}){int expected=step==0?raw:(int)Math.Round(raw/(double)step,MidpointRounding.AwayFromZero)*step;Near((int)Call(sample,"SnapValue",raw),Math.Min(100,expected),"percentage snap grid");}
     sample.Value=23;Call(sample,"OnKeyDown",new WF.KeyEventArgs(WF.Keys.Right));Check(sample.Value==(step==0?24:Math.Min(100,(23/step+1)*step)),"right key advances to next snap point");
    }
    snap.SelectedItem="20";Pose(c,"Angry",73);Call(c,"ResetLayer",(WF.Button)Field(Row(c,"Angry"),"Reset"),EventArgs.Empty);Check(sample.Value==0,"unipolar reset returns to zero");
    var centered=Row(c,"Eyes_eyeLookRightL");Pose(c,"Eyes_eyeLookRightL",73);Call(c,"ResetLayer",(WF.Button)Field(centered,"Reset"),EventArgs.Empty);Check(((C.OdysseyStrengthSlider)Field(centered,"Slider")).Value==50,"bipolar reset preserves neutral even with 20 percent snap");
    Check(C.FacialAuthoringLibrary.Load().SnapPercent==20,"snap preference persists");snap.SelectedItem="Off";
    Header(c,"Direction Control").PerformClick();Header(c,"Face Expression").PerformClick();Header(c,"Vowel curve").PerformClick();
    var saved=C.FacialAuthoringLibrary.Load();Check(!saved.Sections["Direction Control"]&&saved.Sections["Face Expression"]&&saved.Sections["Vowel curve"],"all section choices persist immediately");
    using(var otherSession=new App.DocumentSession())using(var other=new C.FacialSetupControl(otherSession)){
     Check(Header(other,"Direction Control").Text.StartsWith("▸")&&Header(other,"Face Expression").Text.StartsWith("▾")&&Header(other,"Vowel curve").Text.StartsWith("▾"),"new control restores open and closed facial/speech sections");
     Check(Header(other,"Head Direction & Tilt")!=null&&Header(other,"Ears")!=null,"head tilt and ear sections available");
    }
    var blend=new Dictionary<string,int>{{"Angry",100},{"Afraid",5},{"Surprised",23},{"Disgusted",97},{"Confused",87}};
    foreach(var p in blend)Pose(c,p.Key,p.Value);Preset(c,"Face","Mixed expression","Save");
    Check(C.FacialAuthoringLibrary.Load().Poses.Count==1,"pose library saves to disk");
    var faceBar=Bar(c,"Face");var saveButton=(WF.Button)Field(faceBar,"Save");var poseNames=(UI.OdysseyComboBox)Field(faceBar,"Names");
    Check(saveButton.BackColor==Color.FromArgb(8,122,88),"saved pose uses exact green");Pose(c,"Angry",44);Check(saveButton.BackColor==Color.FromArgb(192,57,57),"changed pose uses exact red");
    poseNames.SelectedIndex=0;Call(poseNames,"OnSelectionChangeCommitted",EventArgs.Empty);Check(sample.Value==100&&saveButton.BackColor==Color.FromArgb(8,122,88),"selection automatically uses saved pose and clears dirty state");
    Pose(c,"Angry",25);Preset(c,"Face","Second pose","Save");Call(poseNames,"OnMouseWheel",new WF.HandledMouseEventArgs(WF.MouseButtons.None,0,0,0,120));Check(sample.Value==100,"wheel automatically applies previous pose");
    Call(poseNames,"OnMouseWheel",new WF.HandledMouseEventArgs(WF.MouseButtons.None,0,0,0,-120));Check(sample.Value==25,"wheel automatically applies next pose");Preset(c,"Face","Second pose","Delete");Preset(c,"Face","Mixed expression","Use");
    ((WF.CheckBox)Field(Row(c,"Angry"),"Enabled")).Checked=false;Check(saveButton.BackColor==Color.FromArgb(192,57,57),"enable change marks pose unsaved");((WF.CheckBox)Field(Row(c,"Angry"),"Enabled")).Checked=true;Check(saveButton.BackColor==Color.FromArgb(8,122,88),"returning to saved state restores green");

    using(var reopenedSession=new App.DocumentSession())using(var reopened=new C.FacialSetupControl(reopenedSession)){
     Preset(reopened,"Face","Mixed expression","Use");foreach(var p in blend)Check(((C.OdysseyStrengthSlider)Field(Row(reopened,p.Key),"Slider")).Value==p.Value,"pose survives authoring control restart: "+p.Key);
    }
    Pose(c,"Jaw_jawOpen",63);foreach(var p in blend)Pose(c,p.Key,0);Preset(c,"Face","Mixed expression","Use");
    foreach(var p in blend)Check(((C.OdysseyStrengthSlider)Field(Row(c,p.Key),"Slider")).Value==p.Value,"pose restores "+p.Key);
    Check(((C.OdysseyStrengthSlider)Field(Row(c,"Jaw_jawOpen"),"Slider")).Value==63,"face preset leaves jaw alone");
    Preset(c,"Face","Mixed expression","Key pose");
    foreach(var p in blend)Near(session.Animation.Evaluate("ODYSSEY_layer_"+p.Key,session.Position),p.Value/100.0,"batch key "+p.Key);
    Check(!session.Animation.Curves.Exists(x=>x.Channel=="ODYSSEY_layer_Jaw_jawOpen"),"group key does not key unrelated jaw");
    session.Undo();Check(session.Animation.Curves.Count==0,"one undo removes the entire pose key");session.Redo();Near(session.Animation.Evaluate("ODYSSEY_layer_Angry",0),1,"pose redo");
    session.Seek(2);session.AutoKey=true;Preset(c,"Face","Mixed expression","Use");Near(session.Animation.Evaluate("ODYSSEY_layer_Confused",2),.87,"preset use supports AutoKey");session.AutoKey=false;
    session.Seek(3);session.AutoKey=true;Call(c,"ResetLayer",(WF.Button)Field(Row(c,"Angry"),"Reset"),EventArgs.Empty);Near(session.Animation.Evaluate("ODYSSEY_layer_Angry",3),0,"reset records default strength with AutoKey");session.AutoKey=false;session.Undo();Near(session.Animation.Evaluate("ODYSSEY_layer_Angry",3),1,"reset key is undoable");session.Seek(2);
    Pose(c,"Happy",100);var happy=Row(c,"Happy");using(var b=new WF.Button{Tag=happy})Call(c,"ShowInfluence",b,EventArgs.Empty);
    var window=(WF.Form)Field(c,"influenceWindow_");Check(window.Visible&&!window.Modal&&window.Owner==form&&IsWindowVisible(form.Handle)&&IsWindowEnabled(form.Handle),"influence editor is modeless and main form remains usable");
    using(var b=new WF.Button{Tag=happy})Call(c,"ShowInfluence",b,EventArgs.Empty);Check(ReferenceEquals(window,Field(c,"influenceWindow_")),"repeated influence clicks reuse the window");
    var left=Target(c,"Ears_earUpL");var right=Target(c,"Ears_earUpR");
    ((WF.NumericUpDown)Field(left,"Amount")).Value=60;((WF.CheckBox)Field(left,"Enabled")).Checked=true;
    Near(session.CapturePreview().Evaluate()["CTRL_expressions_earUpL"],.6,"enabled influence immediately previews left ear");Near(session.CapturePreview().Evaluate()["CTRL_expressions_earUpR"],.6,"linked symmetry previews right ear");
    Check(Field(c,"influenceLink_") is C.FacialSymmetryButton&&((WF.CheckBox)Field(c,"influenceLink_")).Text=="","influence linking also uses the icon-only symmetry toggle");
    var sides=(WF.RadioButton[])Field(c,"influenceSides_");sides[1].Checked=true;((WF.NumericUpDown)Field(left,"Amount")).Value=25;
    Near(session.CapturePreview().Evaluate()["CTRL_expressions_earUpL"],.25,"left-only strength");Near(session.CapturePreview().Evaluate()["CTRL_expressions_earUpR"],.6,"left-only leaves right untouched");
    ((WF.CheckBox)Field(left,"Enabled")).Checked=false;Near(session.CapturePreview().Evaluate()["CTRL_expressions_earUpL"],0,"disable influence updates immediately without Apply");((WF.CheckBox)Field(left,"Enabled")).Checked=true;
    InfluencePreset(c,"Ear asymmetry","Save");((WF.NumericUpDown)Field(left,"Amount")).Value=80;InfluencePreset(c,"Ear asymmetry","Use");Near(session.CapturePreview().Evaluate()["CTRL_expressions_earUpL"],.25,"influence preset restores strengths");
    Check(C.FacialAuthoringLibrary.Load().Influences.Count==1,"influence preset persists");
    Call(c,"KeyInfluences",left);string channel="ODYSSEY_influence_Happy__Ears_earUpL";Near(session.Animation.Evaluate(channel,2),.25,"manual influence key at playhead");Near(session.Animation.Evaluate(channel,0),0,"new influence has neutral origin");
    session.Seek(4);session.AutoKey=true;((WF.NumericUpDown)Field(left,"Amount")).Value=75;Near(session.Animation.Evaluate(channel,4),.75,"AutoKey records live influence");Near(session.Animation.Evaluate(channel,2),.25,"new influence key preserves earlier key");session.AutoKey=false;
    session.Undo();Near(session.Animation.Evaluate(channel,4),.25,"influence edit undo");session.Redo();Near(session.Animation.Evaluate(channel,4),.75,"influence edit redo");
    string path=Path.Combine(directory,"authored-pose.json");session.Save(path);session.Open(path);session.SelectLine(0);session.Seek(4);Near(session.Animation.Evaluate(channel,4),.75,"influence animation round trips");
    var authored=session.Animation.Curves.Find(curve=>curve.Channel==channel).Keys;
    Check(!authored.Find(k=>k.Time==2).AutoKeyed&&authored.Find(k=>k.Time==4).AutoKeyed,"influence keys preserve explicit and recorded origins after undo, redo and reload");
    Check(window.IsDisposed||!window.Visible,"changing document closes stale modeless editor");
    using(var b=new WF.Button{Tag=Row(c,"Happy")})Call(c,"ShowInfluence",b,EventArgs.Empty);window=(WF.Form)Field(c,"influenceWindow_");Capture(window,Path.Combine(directory,"influence-editor.png"));window.Size=window.MinimumSize;Capture(window,Path.Combine(directory,"influence-editor-small.png"));Check(window.ClientRectangle.Contains(((WF.ComboBox)Field(c,"influencePresets_")).Parent.Bounds),"preset toolbar fits minimum window size");window.Close();
    form.Activate();Check(form.Visible&&form.Enabled&&!form.IsDisposed,"main window remains open after closing influence editor");Capture(c,Path.Combine(directory,"pose-controls.png"));
    var longRow=Row(c,"Happy");
    var track=(WF.Control)Field(longRow,"Slider");var grid=(WF.TableLayoutPanel)track.Parent;
    var caption=(WF.Label)Field(longRow,"Caption");string originalCaption=caption.Text;
    int originalWidth=track.Width;
    caption.Text="Upper and lower lip corner movement on the left side";
    WF.Application.DoEvents();
    var actionKey=(WF.Control)Field(longRow,"Key");
    Check(grid.Visible&&grid.RowCount==3&&caption.Bottom<=actionKey.Top&&actionKey.Bottom<=track.Top&&track.Width==originalWidth,"long name moves above buttons without shrinking slider");
    using(var image=new Bitmap(grid.Width,grid.Height)){grid.DrawToBitmap(image,grid.ClientRectangle);image.Save(Path.Combine(directory,"long-track-label.png"));}
    caption.Text=originalCaption;WF.Application.DoEvents();
    Check(grid.RowCount==2&&track.Width==originalWidth,"normal name returns to compact arrangement");
    foreach(var title in new[]{"Vowel curve","Face Expression"}){var h=Header(c,title);if(h.Text.StartsWith("▾"))h.PerformClick();}
    LowerFaceChecks(c,session);
    var lower=Header(c,"Lower Face");if(lower.Text.StartsWith("▸"))lower.PerformClick();Capture(c,Path.Combine(directory,"lower-face-controls.png"));lower.PerformClick();
    var eyes=Header(c,"Eyes & Eyelids");if(eyes.Text.StartsWith("▸"))eyes.PerformClick();Capture(c,Path.Combine(directory,"directional-track-labels.png"));
    foreach(var row in (IEnumerable)Field(c,"rows_"))if(((FacialLayerDefinition)Field(row,"Definition")).Group=="Eyes"){var slider=(WF.Control)Field(row,"Slider");foreach(WF.Control child in slider.Parent.Controls){Check(child.Visible,"every expanded eye track control is visible: "+child.AccessibleName);child.Refresh();}}Capture(c,Path.Combine(directory,"directional-track-refreshed.png"));
    eyes.PerformClick();lower.PerformClick();((WF.CheckBox)Field(Row(c,"Mouth_mouthCornerPullL"),"Link")).Checked=true;
    var theme=UI.OdysseyThemeManager.Preset;try{UI.OdysseyThemeManager.SetPreset("Dark");UI.OdysseyThemeManager.Apply(form);Capture(c,Path.Combine(directory,"lower-face-dark.png"));}finally{UI.OdysseyThemeManager.SetPreset(theme);UI.OdysseyThemeManager.Apply(form);}

   }
   MigrationChecks(directory);TopologyChecks(directory);SdkChecks();NativeEarChecks();
  }finally{UI.OdysseyControlSettings.Apply(preferences);}
  return checks;
 }
}

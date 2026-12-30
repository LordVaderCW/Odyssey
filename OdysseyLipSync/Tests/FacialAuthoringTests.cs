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
 public static int Run(string directory)
 {
  checks=0;var preferences=UI.OdysseyControlSettings.Current;var instant=preferences.Copy();instant.SectionTransitionMs=0;UI.OdysseyControlSettings.Apply(instant);
  try{
   using(var session=new App.DocumentSession())using(var form=new WF.Form{TopMost=true,ClientSize=new Size(480,850),Location=new Point(30,30),StartPosition=WF.FormStartPosition.Manual})
   using(var c=new C.FacialSetupControl(session)){
    form.Controls.Add(c);form.Show();ShowWindow(form.Handle,5);WF.Application.DoEvents();
    foreach(var r in (IEnumerable)Field(c,"rows_")){
     var key=(WF.Button)Field(r,"Key");var remove=(WF.Button)Field(r,"Remove");var reset=(WF.Button)Field(r,"Reset");var slider=(WF.Control)Field(r,"Slider");var value=(WF.Control)Field(r,"Value");var enabled=(WF.CheckBox)Field(r,"Enabled");
     Check(key.Size==new Size(24,24)&&remove.Size==new Size(24,24),"key buttons remain 24px square after theme metrics");
     Check(key.Image!=null&&remove.Image!=null&&key.Text.Length==0&&remove.Text.Length==0,"centered image-only key buttons");
     foreach(WF.Control action in key.Parent.Controls)Check(action.Bottom<=key.Parent.ClientSize.Height&&action.Right<=key.Parent.ClientSize.Width,"compact actions remain inside their row");
     var area=(WF.TableLayoutPanel)slider.Parent;var label=area.GetControlFromPosition(0,0);var influence=(WF.Button)area.GetControlFromPosition(4,1);
     Check(label.Bottom<=slider.Top&&slider.Right==value.Left&&value.Right<=key.Left&&key.Right<=remove.Left&&remove.Right<=influence.Left&&influence.Right<=reset.Left&&reset.Right+6<=enabled.Left,"single-row track controls stay ordered without overlap");
     foreach(var control in new WF.Control[]{slider,key,remove,value,enabled,influence,reset})Check(area.GetRow(control)==1,"actions share the slider row beneath its label");
     Check(influence.Text.Length==0&&influence.Image!=null&&influence.Size==new Size(24,24)&&influence.AccessibleName.EndsWith(" influence"),"influence icon is compact and accessible: "+influence.Size+" / "+influence.Text+" / "+influence.AccessibleName);
     Check(reset.Size==new Size(24,24)&&reset.Image!=null&&reset.Text.Length==0,"each track has compact reset icon");
     Check(((WF.ToolTip)Field(c,"tips_")).GetToolTip(slider).Length==0,"no slider thumb tooltip");
     Check(value.Width>=WF.TextRenderer.MeasureText("100%",value.Font).Width,"percentage cell fits 100 percent without clipping");
     Check(enabled.Text=="On","compact enable label");
     var strength=(C.OdysseyStrengthSlider)slider;var original=((FacialControlDefinition)Field(r,"Control")).Name;
     Check(area.GetRow(label)==0&&area.GetColumnSpan(label)==8&&label.Font.SizeInPoints<slider.Font.SizeInPoints,"small caption spans the row above its controls");
     Check(label.Height>=WF.TextRenderer.MeasureText(label.Text,label.Font).Height,"small caption fits vertically");
     Check(label.Text==original,"track label identifies its complete movement and side: "+original);
     Check(label.Width>=WF.TextRenderer.MeasureText(label.Text,label.Font).Width,"full track label fits without ellipsis: "+label.Text+" / "+label.Width);
     Check(slider.Width>=140,"track retains usable drag width alongside the full label");
     bool vertical=strength.RightCaption=="U"||strength.RightCaption=="D";
     if(vertical){Check(strength.LeftCaption==(((FacialControlDefinition)Field(r,"Control")).Negative==null?"0":"D"),"vertical markers describe movement range");}
     else Check(strength.LeftCaption==(System.Text.RegularExpressions.Regex.IsMatch(original,@"\bleft\b",System.Text.RegularExpressions.RegexOptions.IgnoreCase)?"L":"")&&strength.RightCaption==(System.Text.RegularExpressions.Regex.IsMatch(original,@"\bright\b",System.Text.RegularExpressions.RegexOptions.IgnoreCase)?"R":""),"horizontal direction markers preserved");
     Check(area.RowCount==2&&area.Height==46,"tracks use a compact caption and control row");
     var symmetry=(WF.CheckBox)Field(r,"Link");if(Field(r,"Pair")!=null){Check(symmetry is C.FacialSymmetryButton&&symmetry.Text==""&&symmetry.Size==new Size(24,24),"symmetry is an image-only 24px toggle");Check(symmetry.Parent==area&&area.GetRow(symmetry)==1&&reset.Right<=symmetry.Left&&symmetry.Right+6<=enabled.Left,"symmetry sits between reset and On on the same track row");}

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
    foreach(var id in new[]{"Mouth_mouthCornerPullL","Mouth_mouthCornerPullR","Brows_browRaiseInL","Eyes_eyeLookUpR","HeadPosition_Up"}){var slider=(C.OdysseyStrengthSlider)Field(Row(c,id),"Slider");Check(slider.LeftCaption=="D"&&slider.RightCaption=="U","bipolar vertical axis has D/U endpoints: "+id);}
    Check(((C.OdysseyStrengthSlider)Field(Row(c,"Mouth_mouthLowerLipDepressL"),"Slider")).RightCaption=="D","lower-lip depression endpoint is Down");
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
    Check(window.IsDisposed||!window.Visible,"changing document closes stale modeless editor");
    using(var b=new WF.Button{Tag=Row(c,"Happy")})Call(c,"ShowInfluence",b,EventArgs.Empty);window=(WF.Form)Field(c,"influenceWindow_");Capture(window,Path.Combine(directory,"influence-editor.png"));window.Size=window.MinimumSize;Capture(window,Path.Combine(directory,"influence-editor-small.png"));Check(window.ClientRectangle.Contains(((WF.ComboBox)Field(c,"influencePresets_")).Parent.Bounds),"preset toolbar fits minimum window size");window.Close();
    form.Activate();Check(form.Visible&&form.Enabled&&!form.IsDisposed,"main window remains open after closing influence editor");Capture(c,Path.Combine(directory,"pose-controls.png"));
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

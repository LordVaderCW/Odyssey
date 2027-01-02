// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "FacialSetupControl.h"
#include "../UI/OdysseyWindow.h"
using namespace OdysseyLipSync::UI;
using namespace System::Collections::Generic;
namespace OdysseyLipSync { namespace Controls {
static String^ GroupTitle(String^ g){return g=="Face"?"Face Expression":g=="Head Position"?"Neck Position":g=="Head Angle"?"Head Tilt":g;}
static Button^ ActionButton(String^ text,Object^ tag,EventHandler^ handler){auto b=gcnew OdysseyButton();b->Text=text;b->Name=text;b->Tag=tag;b->AutoSize=true;b->Height=28;b->Click+=handler;return b;}
static String^ PresetName(ComboBox^ names){auto n=names->Text->Trim();if(n->Length==0||n->Length>80)throw gcnew ArgumentException("Enter a preset name between 1 and 80 characters.");return n;}
static FacialAuthoringPreset^ FindPreset(List<FacialAuthoringPreset^>^ list,String^ group,String^ name){for each(auto p in list)if(p!=nullptr&&p->Group==group&&String::Equals(p->Name,name,StringComparison::OrdinalIgnoreCase))return p;return nullptr;}
void FacialSetupControl::MigrateLowerFacePoses(){
 if(!library_->LowerFacePresetsMigrated){MigratePoseGroup("Lower Face");library_->LowerFacePresetsMigrated=true;}
 if(!library_->TopologyPresetsMigrated){
  for each(auto group in gcnew array<String^>{"Brows & Forehead","Eyes & Eyelids","Head Direction & Tilt"})MigratePoseGroup(group);
  library_->TopologyPresetsMigrated=true;
 }
}
void FacialSetupControl::MigratePoseGroup(String^ group){
 // Preserve legacy entries and expose complete merged-group copies in the new selector.
 // Persist atomically with the next ordinary authoring-settings save.
 auto originals=library_->Poses->ToArray();
 for each(auto old in originals)if(old!=nullptr&&old->Group!=group&&FacialPoseGroups::Contains(group,old->Group)&&old->Values!=nullptr&&!String::IsNullOrEmpty(old->Name)){
  auto migrated=gcnew FacialAuthoringPreset();migrated->Group=group;int suffix=1;
  do{auto tail=" ("+GroupTitle(old->Group)+(suffix==1?"":" "+suffix.ToString())+")";migrated->Name=old->Name->Substring(0,Math::Min(old->Name->Length,80-tail->Length))+tail;++suffix;}while(FindPreset(library_->Poses,group,migrated->Name)!=nullptr);
  for each(auto c in FacialLayerAuthoring::Controls)if(FacialPoseGroups::Contains(group,c->Positive->Group)){auto value=gcnew FacialPoseValue();FacialPoseValue^ previous;bool found=old->Values->TryGetValue(c->Positive->Id,previous)&&previous!=nullptr;value->Position=found?previous->Position:c->Negative==nullptr?0:50;value->Enabled=found&&previous->Enabled;migrated->Values[c->Positive->Id]=value;}
  library_->Poses->Add(migrated);
 }
}
void FacialSetupControl::SaveLibrary(){try{if(!libraryWritable_)throw gcnew InvalidOperationException(libraryError_);library_->Save();}catch(Exception^ e){StatusChanged("Could not save facial authoring settings: "+e->Message);}}
void FacialSetupControl::AddPresetToolbar(Panel^ body,String^ group){
 auto bar=gcnew FacialPresetToolbar();bar->Group=group;bar->Names=gcnew OdysseyComboBox();bar->Names->DropDownStyle=ComboBoxStyle::DropDown;bar->Names->AccessibleName=GroupTitle(group)+" preset name";bar->Names->SetBounds(44,3,body->ClientSize.Width-136,28);bar->Names->Anchor=AnchorStyles::Top|AnchorStyles::Left|AnchorStyles::Right;
 auto label=gcnew Label();label->Text="Pose:";label->SetBounds(4,3,40,28);label->TextAlign=ContentAlignment::MiddleLeft;body->Controls->Add(label);
 for each(auto p in library_->Poses)if(p!=nullptr&&p->Group==group)bar->Names->Items->Add(p->Name);body->Controls->Add(bar->Names);
 auto actions=gcnew OdysseyFlowLayoutPanel();actions->SetBounds(body->ClientSize.Width-88,3,84,28);actions->Anchor=AnchorStyles::Top|AnchorStyles::Right;actions->WrapContents=false;
 for each(String^ name in gcnew array<String^>{"Save","Delete","Key pose"}){auto b=ActionButton(name,bar,gcnew EventHandler(this,&FacialSetupControl::PoseAction));b->AutoSize=false;safe_cast<OdysseyButton^>(b)->CompactSquare=true;b->Text="";b->Size=Drawing::Size(24,24);b->Margin=System::Windows::Forms::Padding(4,2,0,0);b->Image=OdysseyIconRegistry::Get(name=="Use"?"apply-pose":name=="Save"?"save":name=="Delete"?"delete-pose":"keyframe",16);b->AccessibleName=name+" "+GroupTitle(group)+" pose";tips_->SetToolTip(b,name=="Use"?"Use selected pose":name=="Save"?"Save current pose":name=="Delete"?"Delete selected pose":"Key this group at the playhead");if(name=="Save"){bar->Save=safe_cast<OdysseyButton^>(b);bar->Save->SemanticFace=true;}actions->Controls->Add(b);}body->Controls->Add(actions);presetBars_->Add(bar);
 bar->Names->Tag=bar;safe_cast<OdysseyComboBox^>(bar->Names)->WheelSelectsItems=true;bar->Names->SelectionChangeCommitted+=gcnew EventHandler(this,&FacialSetupControl::PoseSelected);bar->Names->TextChanged+=gcnew EventHandler(this,&FacialSetupControl::PoseNameChanged);RefreshPoseStates();
}
void FacialSetupControl::SnapChanged(Object^,EventArgs^){library_->SnapPercent=snap_->SelectedIndex<=0?0:Int32::Parse(snap_->Text);for each(auto r in rows_)r->Slider->SnapPercent=library_->SnapPercent;for each(auto r in influenceRows_)r->Slider->SnapPercent=library_->SnapPercent;SaveLibrary();}
void FacialSetupControl::ResetLayer(Object^ sender,EventArgs^ e){auto row=safe_cast<FacialLayerRow^>(safe_cast<Control^>(sender)->Tag);row->Slider->Value=row->Control->Negative==nullptr?0:50;PreviewLayer(row->Slider,e);CommitLayer(row->Slider,e);}
void FacialSetupControl::ResetInfluence(Object^ sender,EventArgs^ e){auto row=safe_cast<FacialInfluenceRow^>(safe_cast<Control^>(sender)->Tag);row->Slider->Value=row->Target->Control->Negative==nullptr?0:50;InfluenceChanged(row->Slider,e);InfluenceCommitted(row->Slider,e);}
void FacialSetupControl::PoseSelected(Object^ sender,EventArgs^ e){auto bar=safe_cast<FacialPresetToolbar^>(safe_cast<Control^>(sender)->Tag);if(bar->Updating||bar->Names->SelectedIndex<0)return;auto action=gcnew Button();try{action->Name="Use";action->Tag=bar;PoseAction(action,e);}finally{delete action;}}
void FacialSetupControl::PoseNameChanged(Object^,EventArgs^){RefreshPoseStates();}
void FacialSetupControl::RefreshPoseStates(){
 if(rows_==nullptr||presetBars_==nullptr)return;
 for each(auto bar in presetBars_){if(bar->Save==nullptr||bar->Updating)continue;auto preset=FindPreset(library_->Poses,bar->Group,bar->Names->Text->Trim());bool saved=preset!=nullptr&&preset->Values!=nullptr;
  if(saved)for each(auto row in rows_)if(FacialPoseGroups::Contains(bar->Group,row->Definition->Group)){FacialPoseValue^ value;if(!preset->Values->TryGetValue(row->Definition->Id,value)||value==nullptr||value->Position!=row->Slider->Value||value->Enabled!=row->Enabled->Checked){saved=false;break;}}
  bar->Save->BackColor=saved?Color::FromArgb(8,122,88):Color::FromArgb(192,57,57);bar->Save->AccessibleDescription=saved?"Pose saved":"Pose has unsaved changes";
 }
}
void FacialSetupControl::KeyPose(String^ group,bool automatic){
 if(keyWorker_->IsBusy)throw gcnew InvalidOperationException("Wait for the pending key edit.");
 editing_=true;
 try{
  EnsureAuthoring();
  auto names=gcnew List<String^>();for each(auto r in rows_)if(group==nullptr||FacialPoseGroups::Contains(group,r->Definition->Group))names->AddRange(FacialLayerAuthoring::ControlChannels(r->Control));
  auto before=session_->CaptureNamedCurves(names->ToArray());auto candidate=gcnew FacialAnimation();candidate->Duration=session_->Animation->Duration;candidate->FramesPerSecond=session_->Animation->FramesPerSecond;for each(auto c in before->Values)if(c!=nullptr)candidate->Curves->Add(FacialAnimationGenerator::Copy(c));
  for each(auto r in rows_)if(group==nullptr||FacialPoseGroups::Contains(group,r->Definition->Group))FacialLayerAuthoring::SetFrameKey(candidate,r->Control,session_->Position,r->Slider->Value/100.0,r->Enabled->Checked,Interpolation,automatic);
  auto after=gcnew Dictionary<String^,FacialCurve^>();for each(auto c in candidate->Curves)after[c->Channel]=c;
  session_->CommitNamedCurves(before,after);for each(auto r in rows_)if(group==nullptr||FacialPoseGroups::Contains(group,r->Definition->Group)){r->Audition=false;r->AutoPending=false;}PublishPreview();
 }finally{editing_=false;}
 RefreshPosition(nullptr,EventArgs::Empty);
}
void FacialSetupControl::PoseAction(Object^ sender,EventArgs^){
 auto b=safe_cast<Button^>(sender);auto bar=safe_cast<FacialPresetToolbar^>(b->Tag);
 try{
  if(b->Name=="Key pose"){KeyPose(bar->Group,false);StatusChanged("Keyed "+GroupTitle(bar->Group)+" at the playhead.");return;}
  auto name=PresetName(bar->Names);auto preset=FindPreset(library_->Poses,bar->Group,name);
  if(b->Name=="Save"){
   if(!libraryWritable_)throw gcnew InvalidOperationException(libraryError_);auto saved=gcnew FacialAuthoringPreset();saved->Name=name;saved->Group=bar->Group;
   for each(auto r in rows_)if(FacialPoseGroups::Contains(bar->Group,r->Definition->Group)){auto v=gcnew FacialPoseValue();v->Position=r->Slider->Value;v->Enabled=r->Enabled->Checked;saved->Values[r->Definition->Id]=v;}
   int index=preset==nullptr?-1:library_->Poses->IndexOf(preset);if(index>=0)library_->Poses[index]=saved;else library_->Poses->Add(saved);
   try{library_->Save();}catch(Exception^){if(index>=0)library_->Poses[index]=preset;else library_->Poses->Remove(saved);throw;}
  }else{
   if(preset==nullptr)throw gcnew InvalidOperationException("Choose a saved preset first.");
   if(b->Name=="Delete"){if(!libraryWritable_)throw gcnew InvalidOperationException(libraryError_);int index=library_->Poses->IndexOf(preset);library_->Poses->RemoveAt(index);try{library_->Save();}catch(Exception^){library_->Poses->Insert(index,preset);throw;}}
   else{
    if(preset->Values==nullptr)throw gcnew FormatException("This preset has no pose values.");for each(auto v in preset->Values->Values)if(v==nullptr||v->Position<0||v->Position>100)throw gcnew FormatException("Invalid pose strength.");
    refreshing_=true;try{for each(auto r in rows_)if(FacialPoseGroups::Contains(bar->Group,r->Definition->Group)){FacialPoseValue^ v;bool found=preset->Values->TryGetValue(r->Definition->Id,v);r->Slider->Value=found?v->Position:r->Control->Negative==nullptr?0:50;r->Enabled->Checked=found&&v->Enabled;r->Audition=true;++r->PreviewRevision;r->Value->Text=r->Slider->Value.ToString()+"%";}}finally{refreshing_=false;}PublishPreview();if(session_->AutoKey)KeyPose(bar->Group,true);
   }
  }
  if(b->Name=="Save"||b->Name=="Delete"){bar->Updating=true;try{bar->Names->Items->Clear();for each(auto p in library_->Poses)if(p!=nullptr&&p->Group==bar->Group)bar->Names->Items->Add(p->Name);bar->Names->Text=b->Name=="Delete"?"":name;}finally{bar->Updating=false;}}RefreshPoseStates();StatusChanged(b->Name+": "+GroupTitle(bar->Group)+" preset "+name+".");
 }catch(Exception^ e){RefreshPoseStates();StatusChanged(e->Message);}
}
void FacialSetupControl::ShowInfluence(Object^ sender,EventArgs^){
 if(keyWorker_->IsBusy)return;auto source=safe_cast<FacialLayerRow^>(safe_cast<Control^>(sender)->Tag);
 if(influenceWindow_!=nullptr&&!influenceWindow_->IsDisposed){if(influenceSource_==source){influenceWindow_->Activate();return;}influenceWindow_->Close();}
 influenceSource_=source;bindingInfluence_=true;influenceRows_->Clear();auto window=gcnew OdysseyLipSync::UI::OdysseyWindow();influenceWindow_=window;window->Text="Influence from "+source->Control->Name;window->ClientSize=Drawing::Size(780,640);window->MinimumSize=Drawing::Size(600,420);window->StartPosition=FormStartPosition::CenterParent;window->ShowInTaskbar=false;
 auto top=gcnew OdysseyFlowLayoutPanel();top->Dock=DockStyle::Top;top->AutoSize=true;top->AutoSizeMode=System::Windows::Forms::AutoSizeMode::GrowAndShrink;top->Height=100;top->Padding=System::Windows::Forms::Padding(6);top->WrapContents=true;window->Controls->Add(top);
 auto presetLabel=gcnew Label();presetLabel->Text="Preset";presetLabel->Width=60;presetLabel->Height=28;presetLabel->TextAlign=ContentAlignment::MiddleLeft;top->Controls->Add(presetLabel);
 influencePresets_=gcnew OdysseyComboBox();influencePresets_->Width=220;influencePresets_->AccessibleName="Influence preset name";top->Controls->Add(influencePresets_);for each(auto p in library_->Influences)if(p!=nullptr&&p->Group==source->Definition->Id)influencePresets_->Items->Add(p->Name);
 for each(String^ name in gcnew array<String^>{"Use","Save","Delete","Key all","Reset preview"})top->Controls->Add(ActionButton(name,nullptr,gcnew EventHandler(this,&FacialSetupControl::InfluencePreset)));
 auto sides=gcnew OdysseyFlowLayoutPanel();sides->Width=550;sides->Height=32;influenceSides_=gcnew array<RadioButton^>(3);
 for(int i=0;i<3;++i){auto r=gcnew RadioButton();r->Text=i==0?"Both sides":i==1?"Left only":"Right only";r->AutoSize=true;influenceSides_[i]=r;sides->Controls->Add(r);r->CheckedChanged+=gcnew EventHandler(this,&FacialSetupControl::InfluenceFilter);}influenceSides_[0]->Checked=true;
 influenceLink_=gcnew FacialSymmetryButton();influenceLink_->AccessibleName="Influence symmetry";tips_->SetToolTip(influenceLink_,"Symmetry: link left and right influences");influenceLink_->Checked=true;influenceLink_->CheckedChanged+=gcnew EventHandler(this,&FacialSetupControl::UpdateGlobalSymmetry);sides->Controls->Add(influenceLink_);top->Controls->Add(sides);
 auto hint=gcnew Label();hint->Text="Live preview. Enable each target, then Key all or ◆ at the playhead. AutoKey records on release.";hint->Dock=DockStyle::Bottom;hint->Height=44;window->Controls->Add(hint);
 auto tabs=gcnew TabControl();tabs->Multiline=true;tabs->Dock=DockStyle::Fill;window->Controls->Add(tabs);tabs->BringToFront();
 for each(String^ group in gcnew array<String^>{"Face","Eyes","Eyelids","Brows","Mouth","Jaw","Cheek","Forehead","Ears","Head Position","Head Direction","Head Angle"}){
  auto tab=gcnew TabPage(GroupTitle(group));tabs->TabPages->Add(tab);auto list=gcnew OdysseyFlowLayoutPanel();list->Dock=DockStyle::Fill;list->FlowDirection=FlowDirection::TopDown;list->WrapContents=false;list->AutoScroll=true;tab->Controls->Add(OdysseyScrollHost::Wrap(list));list->ClientSizeChanged+=gcnew EventHandler(this,&FacialSetupControl::InfluenceFilter);
  for each(auto target in rows_)if(target!=source&&target->Definition->Group==group){
   auto row=gcnew FacialInfluenceRow();row->Target=target;auto area=gcnew OdysseyPanel();area->Width=700;area->Height=86;area->Margin=System::Windows::Forms::Padding(3);row->Panel=area;list->Controls->Add(area);
   auto label=gcnew Label();label->Text=target->Control->Name;label->SetBounds(4,0,480,22);area->Controls->Add(label);
   row->Slider=gcnew OdysseyStrengthSlider();row->Slider->SnapPercent=library_->SnapPercent;label->Text=row->Slider->SetDirectionalControl(target->Control);tips_->SetToolTip(label,target->Control->Name);row->Slider->Centered=target->Control->Negative!=nullptr;row->Slider->SetBounds(4,23,area->Width-104,26);row->Slider->Anchor=AnchorStyles::Top|AnchorStyles::Left|AnchorStyles::Right;row->Slider->Tag=row;area->Controls->Add(row->Slider);
   row->Amount=gcnew OdysseyNumericUpDown();row->Amount->Minimum=target->Control->Negative==nullptr?0:-100;row->Amount->Maximum=100;row->Amount->SetBounds(area->Width-94,23,86,28);row->Amount->Anchor=AnchorStyles::Top|AnchorStyles::Right;row->Amount->Tag=row;area->Controls->Add(row->Amount);
   row->Enabled=gcnew OdysseyCheckBox();row->Enabled->Text="Enable influence";row->Enabled->SetBounds(4,53,180,28);row->Enabled->Tag=row;area->Controls->Add(row->Enabled);
   auto key=ActionButton("◆",row,gcnew EventHandler(this,&FacialSetupControl::InfluenceCommitted));key->SetBounds(194,53,44,28);area->Controls->Add(key);
   auto reset=ActionButton("",row,gcnew EventHandler(this,&FacialSetupControl::ResetInfluence));reset->AutoSize=false;safe_cast<OdysseyButton^>(reset)->CompactSquare=true;reset->Image=OdysseyIconRegistry::Get("reset",16);reset->SetBounds(244,55,24,24);reset->AccessibleName=target->Control->Name+" reset influence";tips_->SetToolTip(reset,"Reset influence to zero");area->Controls->Add(reset);
   row->Slider->ValueChanged+=gcnew EventHandler(this,&FacialSetupControl::InfluenceChanged);row->Slider->Committed+=gcnew EventHandler(this,&FacialSetupControl::InfluenceCommitted);row->Amount->ValueChanged+=gcnew EventHandler(this,&FacialSetupControl::InfluenceChanged);row->Enabled->CheckedChanged+=gcnew EventHandler(this,&FacialSetupControl::InfluenceChanged);influenceRows_->Add(row);
  }
 }
 window->FormClosed+=gcnew FormClosedEventHandler(this,&FacialSetupControl::InfluenceClosed);bindingInfluence_=false;RefreshInfluences();OdysseyThemeManager::Apply(window);window->Show(FindForm());InfluenceFilter(nullptr,EventArgs::Empty);
}
void FacialSetupControl::InfluenceClosed(Object^,FormClosedEventArgs^){influenceWindow_=nullptr;influenceSource_=nullptr;influenceRows_->Clear();influencePresets_=nullptr;}
void FacialSetupControl::RefreshInfluences(){
 if(influenceWindow_==nullptr||bindingInfluence_||influenceSource_==nullptr)return;bindingInfluence_=true;
 try{for each(auto row in influenceRows_){auto target=row->Target->Control;auto positive=FacialLayerAuthoring::InfluenceChannel(influenceSource_->Control->Positive,target->Positive);double amount;if(!influencePreview_->TryGetValue(positive,amount))amount=session_->Animation==nullptr?0:session_->Animation->Evaluate(positive,session_->Position);
  if(target->Negative!=nullptr){auto negative=FacialLayerAuthoring::InfluenceChannel(influenceSource_->Control->Positive,target->Negative);double value;if(!influencePreview_->TryGetValue(negative,value))value=session_->Animation==nullptr?0:session_->Animation->Evaluate(negative,session_->Position);amount-=value;}
  row->Amount->Value=Decimal(Math::Round(Math::Max(target->Negative==nullptr?0.0:-1.0,Math::Min(1.0,amount))*100));row->Enabled->Checked=amount!=0;row->Slider->Value=(int)Math::Round(target->Negative==nullptr?amount*100:50+amount*50);
 }}finally{bindingInfluence_=false;}
}
void FacialSetupControl::InfluenceFilter(Object^,EventArgs^){if(influenceRows_==nullptr||influenceSides_==nullptr)return;for each(auto row in influenceRows_){bool left=row->Target->Pair!=nullptr&&row->Target->Definition->Id->EndsWith("L"),right=row->Target->Pair!=nullptr&&row->Target->Definition->Id->EndsWith("R");row->Panel->Visible=influenceSides_[0]->Checked||(!left&&!right)||(left&&influenceSides_[1]->Checked)||(right&&influenceSides_[2]->Checked);if(row->Panel->Parent!=nullptr)row->Panel->Width=Math::Max(150,row->Panel->Parent->ClientSize.Width-8);}}
void FacialSetupControl::PreviewInfluence(FacialInfluenceRow^ row){auto values=FacialLayerAuthoring::InfluenceCurves(influenceSource_->Control,row->Target->Control,row->Enabled->Checked?Decimal::ToDouble(row->Amount->Value)/100:0);for each(auto v in values)influencePreview_[v.Key]=v.Value==nullptr?0:v.Value->Evaluate(0);}
void FacialSetupControl::InfluenceChanged(Object^ sender,EventArgs^){
 if(bindingInfluence_||influenceSource_==nullptr)return;auto row=safe_cast<FacialInfluenceRow^>(safe_cast<Control^>(sender)->Tag);bindingInfluence_=true;
 try{if(session_->AutoKey)session_->Pause();if(sender==row->Slider)row->Amount->Value=Decimal(row->Target->Control->Negative==nullptr?row->Slider->Value:row->Slider->Value*2-100);else row->Slider->Value=(int)Math::Round(row->Target->Control->Negative==nullptr?Decimal::ToDouble(row->Amount->Value):50+Decimal::ToDouble(row->Amount->Value)/2);
  PreviewInfluence(row);if(influenceLink_->Checked&&influenceSides_[0]->Checked&&row->Target->Pair!=nullptr)for each(auto pair in influenceRows_)if(pair->Target==row->Target->Pair){pair->Amount->Value=row->Amount->Value;pair->Slider->Value=row->Slider->Value;pair->Enabled->Checked=row->Enabled->Checked;PreviewInfluence(pair);}PublishPreview();
 }finally{bindingInfluence_=false;}
 if(sender!=row->Slider&&session_->AutoKey)InfluenceCommitted(sender,EventArgs::Empty);
}
void FacialSetupControl::KeyInfluences(FacialInfluenceRow^ selected){RecordInfluences(selected,false);}
void FacialSetupControl::RecordInfluences(FacialInfluenceRow^ selected,bool automatic){
 if(influenceSource_==nullptr)return;if(keyWorker_->IsBusy)throw gcnew InvalidOperationException("Wait for the pending key edit.");EnsureAuthoring();auto targets=gcnew List<FacialInfluenceRow^>();auto names=gcnew List<String^>();
 for each(auto row in influenceRows_)if(selected==nullptr||row==selected||(influenceLink_->Checked&&influenceSides_[0]->Checked&&selected->Target->Pair==row->Target)){targets->Add(row);names->AddRange(FacialLayerAuthoring::InfluenceChannels(influenceSource_->Control,row->Target->Control));}
 auto before=session_->CaptureNamedCurves(names->ToArray());auto candidate=gcnew FacialAnimation();candidate->Duration=session_->Animation->Duration;candidate->FramesPerSecond=session_->Animation->FramesPerSecond;for each(auto c in before->Values)if(c!=nullptr)candidate->Curves->Add(FacialAnimationGenerator::Copy(c));
 for each(auto row in targets)FacialLayerAuthoring::SetInfluenceKey(candidate,influenceSource_->Control,row->Target->Control,session_->Position,row->Enabled->Checked?Decimal::ToDouble(row->Amount->Value)/100:0,Interpolation,automatic);
 auto after=gcnew Dictionary<String^,FacialCurve^>();for each(auto c in candidate->Curves)after[c->Channel]=c;session_->CommitNamedCurves(before,after);for each(auto name in names)influencePreview_->Remove(name);PublishPreview();RefreshInfluences();StatusChanged("Keyed influence at "+session_->Position.ToString("F3")+" s.");
}
void FacialSetupControl::InfluenceCommitted(Object^ sender,EventArgs^){if(bindingInfluence_||(!session_->AutoKey&&dynamic_cast<Button^>(sender)==nullptr))return;try{RecordInfluences(safe_cast<FacialInfluenceRow^>(safe_cast<Control^>(sender)->Tag),dynamic_cast<Button^>(sender)==nullptr);}catch(Exception^ e){StatusChanged(e->Message);}}
void FacialSetupControl::ClearInfluencePreview(){influencePreview_->Clear();PublishPreview();RefreshInfluences();}
void FacialSetupControl::InfluencePreset(Object^ sender,EventArgs^){
 auto action=safe_cast<Control^>(sender)->Name;if(influenceSource_==nullptr)return;
 try{if(action=="Key all"){KeyInfluences(nullptr);return;}if(action=="Reset preview"){ClearInfluencePreview();return;}
  auto name=PresetName(influencePresets_);auto group=influenceSource_->Definition->Id;auto preset=FindPreset(library_->Influences,group,name);
  if(action=="Save"){
   if(!libraryWritable_)throw gcnew InvalidOperationException(libraryError_);auto saved=gcnew FacialAuthoringPreset();saved->Name=name;saved->Group=group;for each(auto row in influenceRows_)saved->Amounts[row->Target->Definition->Id]=row->Enabled->Checked?Decimal::ToDouble(row->Amount->Value)/100:0;if(preset!=nullptr)library_->Influences->Remove(preset);library_->Influences->Add(saved);library_->Save();
  }else{
   if(preset==nullptr)throw gcnew InvalidOperationException("Choose a saved influence preset first.");if(action=="Delete"){if(!libraryWritable_)throw gcnew InvalidOperationException(libraryError_);library_->Influences->Remove(preset);library_->Save();}
   else{if(preset->Amounts==nullptr)throw gcnew FormatException("This preset has no influence values.");for each(auto row in influenceRows_){double amount;if(preset->Amounts->TryGetValue(row->Target->Definition->Id,amount))FacialLayerAuthoring::InfluenceCurves(influenceSource_->Control,row->Target->Control,amount);}
    bindingInfluence_=true;try{for each(auto row in influenceRows_){double amount;if(!preset->Amounts->TryGetValue(row->Target->Definition->Id,amount))amount=0;row->Amount->Value=Decimal(Math::Round(amount*100));row->Enabled->Checked=amount!=0;PreviewInfluence(row);}}finally{bindingInfluence_=false;}PublishPreview();RefreshInfluences();if(session_->AutoKey)RecordInfluences(nullptr,true);
   }
  }
  influencePresets_->Items->Clear();for each(auto p in library_->Influences)if(p!=nullptr&&p->Group==group)influencePresets_->Items->Add(p->Name);influencePresets_->Text=action=="Delete"?"":name;StatusChanged(action+": influence preset "+name+".");
 }catch(Exception^ e){StatusChanged(e->Message);}
}
}}

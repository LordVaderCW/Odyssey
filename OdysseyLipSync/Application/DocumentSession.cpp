#include "DocumentSession.h"
using namespace System::IO;
#include "ProductionWorkflow.h"
using namespace Odyssey::Classes::Systems::Dialogue::Animation;
using namespace Odyssey::Classes::Systems::Dialogue::Serialization;
namespace OdysseyLipSync { namespace Application {
    void DocumentSession::NotifyPosition()
    {
        TransportPositionChanged(this,EventArgs::Empty);
        if(visualUpdatesSuspended_)return;
        PlayheadChanged(this,EventArgs::Empty);PositionChanged(this,EventArgs::Empty);
    }
    void DocumentSession::VisualUpdatesSuspended::set(bool value)
    {
        if(visualUpdatesSuspended_==value)return;
        visualUpdatesSuspended_=value;
        // Catch up once to the current clock, never replay the missed UI frames.
        if(!value){PlayheadChanged(this,EventArgs::Empty);PositionChanged(this,EventArgs::Empty);}
    }
    bool DocumentSession::UseDetectedDirections::get(){return Odyssey::Classes::Systems::Dialogue::Expressions::LipSyncDirectionAuthoring::Enabled(Animation);}
    void DocumentSession::UseDetectedDirections::set(bool value){
        if(Animation==nullptr||UseDetectedDirections==value)return;
        String^ name=Odyssey::Classes::Systems::Dialogue::Expressions::LipSyncDirectionAuthoring::DisabledChannel;
        auto before=CaptureNamedCurves(gcnew array<String^>{name});auto after=gcnew Dictionary<String^,FacialCurve^>();
        if(before[name]!=nullptr&&before[name]->Locked)throw gcnew InvalidOperationException("The directions setting track is locked.");
        auto curve=gcnew FacialCurve();curve->Channel=name;curve->Manual=true;auto key=gcnew FacialKey();key->Value=value?0:1;curve->Keys->Add(key);after[name]=curve;CommitNamedCurves(before,after);
    }
    void DocumentSession::SetDirectionTiming(Odyssey::Classes::Systems::Dialogue::Expressions::DirectionTimingSettings^ settings){
        using namespace Odyssey::Classes::Systems::Dialogue::Expressions;
        if(Animation==nullptr)throw gcnew InvalidOperationException("Load a recording before changing direction timing.");
        auto values=LipSyncDirectionAuthoring::TimingCurves(settings);auto before=CaptureNamedCurves(LipSyncDirectionAuthoring::TimingChannels);auto after=gcnew Dictionary<String^,FacialCurve^>();
        for each(auto curve in before->Values)if(curve!=nullptr&&curve->Locked)throw gcnew InvalidOperationException("Direction timing settings are locked.");
        for each(auto curve in values)after[curve->Channel]=curve;CommitNamedCurves(before,after);
    }
    void DocumentSession::AutoKeyControls(array<Odyssey::Classes::Systems::Dialogue::Expressions::FacialControlDefinition^>^ controls,double time,double value,bool enabled,FacialInterpolation mode){
        using namespace Odyssey::Classes::Systems::Dialogue::Expressions;
        if(!AutoKey||Animation==nullptr)return;
        auto names=gcnew List<String^>();for each(auto control in controls)for each(String^ name in FacialLayerAuthoring::ControlChannels(control))if(!names->Contains(name))names->Add(name);
        auto before=CaptureNamedCurves(names->ToArray());auto candidate=gcnew FacialAnimation();candidate->Duration=Animation->Duration;candidate->FramesPerSecond=Animation->FramesPerSecond;
        auto muted=LipSyncDirectionAuthoring::MutedChannels(Animation);
        for each(auto curve in before->Values)if(curve!=nullptr&&!muted->Contains(curve->Channel))candidate->Curves->Add(FacialAnimationGenerator::Copy(curve));
        for each(auto control in controls)FacialLayerAuthoring::SetAutoKey(candidate,control,time,value,enabled,mode);
        candidate->Validate();auto after=gcnew Dictionary<String^,FacialCurve^>();for each(auto curve in candidate->Curves)after[curve->Channel]=curve;CommitNamedCurves(before,after);
    }
    Dictionary<String^,double>^ PreviewSample::Evaluate(){return Odyssey::Classes::Systems::Dialogue::Characters::MetaHumanFaceMap::EvaluatePreview(Animation,Seconds,Upper,Rig,Layers);}
    static PreviewSample^ CopyPreview(Odyssey::Classes::Systems::Dialogue::Animation::FacialAnimation^ animation,Odyssey::Classes::Systems::Dialogue::Characters::FacialRigProfile^ rig)
    {
        auto next=gcnew PreviewSample();
        if(animation!=nullptr){next->Animation=gcnew FacialAnimation();next->Animation->Duration=animation->Duration;next->Animation->FramesPerSecond=animation->FramesPerSecond;for each(auto curve in animation->Curves)next->Animation->Curves->Add(FacialAnimationGenerator::Copy(curve));for each(auto cue in animation->DirectionCues)next->Animation->DirectionCues->Add(cue->Copy());}
        if(rig!=nullptr){using namespace Odyssey::Classes::Systems::Dialogue::Characters;next->Rig=gcnew FacialRigProfile();for each(auto b in rig->Bindings){auto copy=gcnew FacialRigBinding();copy->Source=b->Source;copy->Target=b->Target;copy->Scale=b->Scale;copy->Offset=b->Offset;copy->Invert=b->Invert;copy->Minimum=b->Minimum;copy->Maximum=b->Maximum;next->Rig->Bindings->Add(copy);}}
        return next;
    }
    PreparedDocument^ PreparedDocument::Create(DialogueProject^ project,String^ path,int selected)
    {
        if(project==nullptr)throw gcnew ArgumentNullException("project");
        auto result=gcnew PreparedDocument();result->Project=project;result->Path=String::IsNullOrEmpty(path)?"":System::IO::Path::GetFullPath(path);result->SelectedIndex=selected;
        result->Baseline=DialogueProjectSerializer::Serialize(project);
        result->Preview=CopyPreview(selected>=0&&selected<project->Lines->Count?project->Lines[selected]->Animation:nullptr,project->Rig);return result;
    }
    void PreparedDocument::PrepareAudio(PcmAudio^ audio)
    {Audio=audio;Peaks=audio==nullptr?nullptr:audio->Waveform(Math::Min(16000,Math::Max(1,audio->FrameCount)));}
    // The authoring graph must retain the project's track order during speech auditions.
    FacialAnimation^ DocumentSession::CaptureSourceAnimation(){
        if(previewCache_==nullptr||previewSource_!=Animation||previewRevision_!=revision_){previewCache_=CopyPreview(Animation,project_->Rig);previewSource_=Animation;previewRevision_=revision_;}
        return previewCache_->Animation;
    }
    PreviewSample^ DocumentSession::CapturePreview(){
        auto source=CaptureSourceAnimation();
        auto sample=gcnew PreviewSample();sample->Animation=speechPreview_==nullptr?source:speechPreview_;sample->Rig=previewCache_->Rig;sample->Seconds=Position;sample->Upper=upperFacePreview_==nullptr?nullptr:gcnew Dictionary<String^,double>(upperFacePreview_);sample->Layers=layerPreview_==nullptr?nullptr:gcnew Dictionary<String^,double>(layerPreview_);return sample;
    }
    static List<TimelineMarker^>^ CopyMarkers(List<TimelineMarker^>^ source){auto result=gcnew List<TimelineMarker^>();for each(auto marker in source){auto copy=gcnew TimelineMarker();copy->Time=marker->Time;copy->Name=marker->Name;result->Add(copy);}return result;}
    void GenerationEditState::Validate()
    {
        if(FramesPerSecond!=30&&FramesPerSecond!=60)throw gcnew ArgumentException("Choose 30 or 60 FPS.");
        if(Double::IsNaN(AnticipationSeconds)||Double::IsInfinity(AnticipationSeconds)||AnticipationSeconds<0||AnticipationSeconds>.2)throw gcnew ArgumentException("Speech lead must be between 0 and 200 ms.");
        if(!Enum::IsDefined(FacialInterpolation::typeid,Interpolation)||Settings==nullptr)throw gcnew ArgumentException("Invalid interpolation settings.");
        Settings->Validate();
    }
    GenerationEditState^ GenerationEditState::Copy(){auto copy=gcnew GenerationEditState();copy->FramesPerSecond=FramesPerSecond;copy->AnticipationSeconds=AnticipationSeconds;copy->Interpolation=Interpolation;copy->Settings=Settings->Copy();return copy;}
    bool GenerationEditState::Matches(GenerationEditState^ other){return other!=nullptr&&FramesPerSecond==other->FramesPerSecond&&AnticipationSeconds==other->AnticipationSeconds&&Interpolation==other->Interpolation&&Settings->Matches(other->Settings);}
    GenerationEditState^ DocumentSession::CaptureGenerationSettings(){auto state=gcnew GenerationEditState();state->FramesPerSecond=project_->FramesPerSecond;state->AnticipationSeconds=project_->AnticipationSeconds;state->Interpolation=project_->GenerationInterpolation;state->Settings=project_->GenerationSettings->Copy();return state;}
    void DocumentSession::ApplyGenerationSettings(GenerationEditState^ state){project_->FramesPerSecond=state->FramesPerSecond;project_->AnticipationSeconds=state->AnticipationSeconds;project_->GenerationInterpolation=state->Interpolation;project_->GenerationSettings=state->Settings->Copy();editBaseline_=nullptr;GenerationSettingsChanged(this,EventArgs::Empty);}
    void DocumentSession::CommitGenerationSettings(GenerationEditState^ state)
    {
        state->Validate();auto before=CaptureGenerationSettings();if(before->Matches(state))return;
        auto entry=gcnew SessionHistory();entry->Generation=before;entry->Revision=revision_;undo_->Add(entry);redo_->Clear();revision_=++nextRevision_;TrimHistory();ApplyGenerationSettings(state);
    }
    DocumentSession::DocumentSession()
    {
        PreviewFramesPerSecond=60;TimeDisplay=1;ShowSubtitles=true;playbackRate_=1;
        undo_ = gcnew List<SessionHistory^>(); redo_ = gcnew List<SessionHistory^>();
        player_ = gcnew ResponsiveAudioTransport(); clock_ = gcnew System::Diagnostics::Stopwatch();
        NewProject();
    }
    DocumentSession::~DocumentSession() { clock_->Stop(); delete player_; }
    bool DocumentSession::IsDirty::get() { return Snapshot() != baseline_; }
    DialogueLine^ DocumentSession::SelectedLine::get() { return SelectedIndex >= 0 && SelectedIndex < project_->Lines->Count ? project_->Lines[SelectedIndex] : nullptr; }
    double DocumentSession::Duration::get()
    {
        double duration = audio_ == nullptr ? 0 : audio_->Duration;
        if (Animation != nullptr) duration = Math::Max(duration, Animation->Duration);
        if (speechPreview_ != nullptr) duration = Math::Max(duration, speechPreview_->Duration);
        if (SelectedLine != nullptr && SelectedLine->Phonemes != nullptr && SelectedLine->Phonemes->Items->Count > 0)
            duration = Math::Max(duration, SelectedLine->Phonemes->Items[SelectedLine->Phonemes->Items->Count - 1]->End);
        return duration == 0 ? 10 : duration;
    }
    String^ DocumentSession::Diagnostic::get()
    {
        return String::Format("SDK: {0}\r\nProcess: {1}-bit\r\nCLR: {2}\r\nProject: {3}\r\nDialogue lines: {4}\r\nAudio: {5}\r\n\r\nAcoustic word matching: optional local faster-whisper worker.\r\nAcoustic word and phoneme alignment: optional local MFA backend in the production workflow.\r\nUnreal target discovered during audit: 5.6.1.\r\nMetaHuman rendering: external native Unreal RigLogic preview.",
            DialogueProject::typeid->Assembly->FullName, IntPtr::Size * 8, Environment::Version, path_, project_->Lines->Count,
            audio_ == nullptr ? "none" : String::Format("{0} Hz, {1} channels, {2:F3} s", audio_->SampleRate, audio_->Channels, audio_->Duration));
    }
    void DocumentSession::NewProject()
    {
        speechPreview_=nullptr;RangeStart=0;rangeEnd_=0;RangePlayback=false;AutoKey=false;upperFacePreview_=nullptr;layerPreview_=nullptr;
        Stop(); audio_ = nullptr; waveformPeaks_=nullptr; player_->SetAudio(nullptr); matches_=nullptr; project_ = gcnew DialogueProject(); path_ = ""; SelectedIndex = -1;
        undo_->Clear(); redo_->Clear(); baseline_ = Snapshot(); savedRevision_=revision_; Notify();
    }
    void DocumentSession::Open(String^ path)
    { Install(PreparedDocument::Create(DialogueProjectSerializer::Load(path),path,-1)); }
    void DocumentSession::Install(PreparedDocument^ document)
    {
        speechPreview_=nullptr;RangeStart=0;rangeEnd_=0;RangePlayback=false;AutoKey=false;
        if(document==nullptr||document->Project==nullptr||document->Baseline==nullptr)throw gcnew ArgumentException("A prepared project is required.");
        // Publication only: the worker has already validated and copied expensive data.
        playing_=false;paused_=false;clock_->Stop();player_->Stop();position_=startPosition_=0;LoopSelection=false;
        project_=document->Project;path_=document->Path;SelectedIndex=document->SelectedIndex;
        audio_=document->Audio;waveformPeaks_=document->Peaks;matches_=document->Matches;player_->SetAudio(audio_==nullptr?nullptr:gcnew Func<array<Byte>^>(audio_,&PcmAudio::ToWave));
        upperFacePreview_=nullptr;layerPreview_=nullptr;undo_->Clear();redo_->Clear();revision_=++nextRevision_;savedRevision_=revision_;
        baseline_=editBaseline_=document->Baseline;previewCache_=document->Preview;previewSource_=Animation;previewRevision_=revision_;
        Changed(this,EventArgs::Empty);NotifyPosition();
    }
    void DocumentSession::Save(String^ path)
    {
        String^ destination = Path::GetFullPath(path);
        if(String::Equals(Path::GetExtension(destination),".odlg",StringComparison::OrdinalIgnoreCase))
        {
            destination=Path::ChangeExtension(destination,".json");
            if(File::Exists(destination)) throw gcnew IOException("A JSON version already exists. Open that project, or use Save As with a different JSON filename.");
        }
        if (path_->Length != 0 && !String::Equals(Path::GetDirectoryName(path_), Path::GetDirectoryName(destination), StringComparison::OrdinalIgnoreCase))
        {
            for each (DialogueLine^ line in project_->Lines)
                if (line->AudioPath->Length != 0 || line->Takes->Count != 0)
                    throw gcnew InvalidOperationException("Save As with audio references must remain in the project folder. Copy the project folder to relocate it.");
        }
        DialogueProjectSerializer::Save(project_, destination); path_ = destination; baseline_ = Snapshot(); savedRevision_=revision_; Notify();
    }
    String^ DocumentSession::Snapshot() { return DialogueProjectSerializer::Serialize(project_); }
    void DocumentSession::Remember(String^ snapshot)
    {
        auto entry=gcnew SessionHistory();entry->Snapshot=snapshot;entry->Revision=revision_;undo_->Add(entry);redo_->Clear();revision_=++nextRevision_;TrimHistory();
    }
    void DocumentSession::TrimHistory()
    {
        long long size=0;for each(auto entry in undo_){if(entry->Performance!=nullptr)for each(auto curve in entry->Performance->Curves)size+=curve->Keys->Count*80;if(entry->Snapshot!=nullptr)size+=entry->Snapshot->Length*2;if(entry->Curves!=nullptr)for each(auto curve in entry->Curves->Curves->Values)size+=curve->Keys->Count*80;if(entry->NamedCurves!=nullptr)for each(auto curve in entry->NamedCurves->Values)if(curve!=nullptr)size+=curve->Keys->Count*80;}
        while(undo_->Count>1&&(undo_->Count>100||size>64000000)){auto entry=undo_[0];if(entry->Performance!=nullptr)for each(auto curve in entry->Performance->Curves)size-=curve->Keys->Count*80;if(entry->Snapshot!=nullptr)size-=entry->Snapshot->Length*2;if(entry->Curves!=nullptr)for each(auto curve in entry->Curves->Curves->Values)size-=curve->Keys->Count*80;if(entry->NamedCurves!=nullptr)for each(auto curve in entry->NamedCurves->Values)if(curve!=nullptr)size-=curve->Keys->Count*80;undo_->RemoveAt(0);}
    }
    Dictionary<String^,FacialCurve^>^ DocumentSession::CaptureNamedCurves(array<String^>^ names){auto result=gcnew Dictionary<String^,FacialCurve^>();for each(String^ name in names){FacialCurve^ found=nullptr;if(Animation!=nullptr)for each(auto curve in Animation->Curves)if(curve->Channel==name)found=curve;result[name]=found==nullptr?nullptr:FacialAnimationGenerator::Copy(found);}return result;}
    void DocumentSession::ApplyNamedCurves(Dictionary<String^,FacialCurve^>^ curves){for each(auto pair in curves){int index=-1;for(int i=0;i<Animation->Curves->Count;++i)if(Animation->Curves[i]->Channel==pair.Key)index=i;if(pair.Value==nullptr){if(index>=0)Animation->Curves->RemoveAt(index);}else if(index>=0)Animation->Curves[index]=FacialAnimationGenerator::Copy(pair.Value);else Animation->Curves->Add(FacialAnimationGenerator::Copy(pair.Value));}NotifyCurves();}
    void DocumentSession::CommitNamedCurves(Dictionary<String^,FacialCurve^>^ before,Dictionary<String^,FacialCurve^>^ after){if(Animation==nullptr)throw gcnew InvalidOperationException("No animation selected.");auto check=gcnew FacialAnimation();check->Duration=Animation->Duration;for each(auto c in after->Values)if(c!=nullptr)check->Curves->Add(c);check->Validate();auto entry=gcnew SessionHistory();entry->NamedLineId=SelectedLine->Id;entry->NamedCurves=before;entry->Revision=revision_;undo_->Add(entry);redo_->Clear();revision_=++nextRevision_;TrimHistory();ApplyNamedCurves(after);}
    CurveEditState^ DocumentSession::BeginCurveEdit(array<int>^ indices)
    {
        if(Animation==nullptr)throw gcnew InvalidOperationException("No animation selected.");auto state=gcnew CurveEditState();state->LineId=SelectedLine->Id;state->Curves=gcnew Dictionary<int,FacialCurve^>();
        for each(int index in indices){if(index<0||index>=Animation->Curves->Count)throw gcnew ArgumentOutOfRangeException("indices");if(!state->Curves->ContainsKey(index))state->Curves->Add(index,FacialAnimationGenerator::Copy(Animation->Curves[index]));}return state;
    }
    void DocumentSession::NotifyCurves(){previewCache_=nullptr;editBaseline_=nullptr;CurvesChanged(this,EventArgs::Empty);NotifyPosition();}
    void DocumentSession::CancelCurveEdit(CurveEditState^ state)
    {
        if(state==nullptr||SelectedLine==nullptr||SelectedLine->Id!=state->LineId)return;
        for each(auto pair in state->Curves)Animation->Curves[pair.Key]=FacialAnimationGenerator::Copy(pair.Value);NotifyCurves();
    }
    void DocumentSession::CommitCurveEdit(CurveEditState^ state)
    {
        if(state==nullptr||SelectedLine==nullptr||state->LineId!=SelectedLine->Id)throw gcnew InvalidOperationException("Animation changed during the edit.");
        auto check=gcnew FacialAnimation();check->Duration=Animation->Duration;bool changed=false;
        for each(auto pair in state->Curves){auto a=pair.Value;auto b=Animation->Curves[pair.Key];check->Curves->Add(b);
            if(a->Keys->Count!=b->Keys->Count||a->Manual!=b->Manual||a->Locked!=b->Locked||a->Visible!=b->Visible)changed=true;
            else for(int i=0;i<a->Keys->Count&&!changed;++i){auto x=a->Keys[i];auto y=b->Keys[i];changed=x->AutoKeyed!=y->AutoKeyed||x->Time!=y->Time||x->Value!=y->Value||x->Interpolation!=y->Interpolation||x->InWeight!=y->InWeight||x->OutWeight!=y->OutWeight||x->InTangent!=y->InTangent||x->OutTangent!=y->OutTangent;}}
        try{check->Validate();}catch(Exception^){CancelCurveEdit(state);throw;}
        if(!changed)return;auto entry=gcnew SessionHistory();entry->Curves=state;entry->Revision=revision_;undo_->Add(entry);redo_->Clear();revision_=++nextRevision_;TrimHistory();NotifyCurves();
    }

    void DocumentSession::SetScreenplay(String^ text)
    {
        // RichEdit normalizes line endings when displaying text. A focus change
        // must not turn that display conversion into a document edit.
        if (text == project_->Screenplay || text->Replace("\r\n","\n")->Replace("\r","\n") == project_->Screenplay->Replace("\r\n","\n")->Replace("\r","\n")) return;
        Remember(Snapshot()); project_->Screenplay = text; Notify();
    }
    void DocumentSession::ExtractDialogue()
    {
        auto lines = ScreenplayParser::Parse(project_->Screenplay, project_->Lines);
        String^ before = Snapshot(); auto previous = project_->Lines; project_->Lines = lines;
        try { DialogueProjectSerializer::Validate(project_); } catch (Exception^) { project_->Lines = previous; throw; }
        Remember(before); SelectedIndex = lines->Count > 0 ? 0 : -1; Notify();
    }
    void DocumentSession::AdoptTaggedText() { SetScreenplay(ScreenplayParser::ToTaggedText(project_->Lines)); }
    void DocumentSession::AddLine() { Remember(Snapshot()); project_->Lines->Add(gcnew DialogueLine()); SelectedIndex = project_->Lines->Count - 1; Notify(); }
    ManualKeyReset^ DocumentSession::CaptureManualKeyReset(String^ workspace)
    {
        if(Animation==nullptr)throw gcnew InvalidOperationException("Select a recording with animation first.");
        auto work=gcnew ManualKeyReset();
        work->Recording=path_;work->Workspace=workspace;work->Character=SelectedLine->Character;
        work->Source=Animation;work->Revision=revision_;work->Settings=CaptureGenerationSettings();
        work->Sample=CopyPreview(Animation,project_->Rig);
        auto detached=work->Sample->Animation;
        detached->Format=Animation->Format;detached->DialogueId=Animation->DialogueId;
        detached->ArticulationVersion=Animation->ArticulationVersion;
        detached->AnticipationSeconds=Animation->AnticipationSeconds;
        detached->GenerationSettings=Animation->GenerationSettings->Copy();
        detached->GenerationInterpolation=Animation->GenerationInterpolation;
        auto phones=SelectedLine->Phonemes;
        if(phones!=nullptr&&phones->Items->Count>0)
            work->Phones=PerformanceResourceSerializer::ReadPhonemes(PerformanceResourceSerializer::WritePhonemes(phones));
        return work;
    }

    void ManualKeyReset::Rebuild(System::Threading::CancellationToken token)
    {
        using namespace Odyssey::Classes::Systems::Dialogue::Expressions;
        using namespace Odyssey::Classes::Systems::Dialogue::Alignment;
        using namespace Odyssey::Classes::Systems::Dialogue::Characters;
        token.ThrowIfCancellationRequested();
        if(Sample==nullptr)throw gcnew InvalidOperationException("This reset was already applied.");
        auto animation=Sample->Animation;
        DialogueProject^ script=nullptr;
        DialogueAudioMatchReport^ matches=nullptr;
        if(!String::IsNullOrEmpty(Workspace)){
            auto model=ProductionWorkflow::Open(Workspace);
            for each(auto clip in model->Manifest->Clips){
                if(!String::Equals(Recording,model->ClipPath(clip,"recording.json"),StringComparison::OrdinalIgnoreCase))continue;
                if(!model->AnimationCurrent(clip)||model->Manifest->Character!=Character)
                    throw gcnew InvalidOperationException("Rebuild the selected recording for the current character before clearing manual keys.");
                script=DialogueProjectSerializer::Load(model->ScriptPath);
                matches=DialogueAudioMatchReport::FromJson(PerformanceResourceSerializer::ReadFile(model->ClipPath(clip,"matches.json")));
                if(matches->SelectedCharacter!=Character)throw gcnew InvalidOperationException("The recording and screenplay characters differ.");
                break;
            }
        }

        // A control can own both signed endpoints, enables and an axis marker.
        // Preserve the whole group if locked or lacking a source to restore it.
        auto keep=gcnew HashSet<String^>(LipSyncDirectionAuthoring::TimingChannels);
        keep->Add(LipSyncDirectionAuthoring::DisabledChannel);
        auto locked=gcnew HashSet<String^>();auto existing=gcnew HashSet<String^>();
        for each(auto curve in animation->Curves){
            existing->Add(curve->Channel);
            if(curve->Locked)locked->Add(curve->Channel);
        }
        for each(auto control in FacialLayerAuthoring::Controls){
            auto names=FacialLayerAuthoring::ControlChannels(control);
            String^ marker="ODYSSEY_direction_"+control->Positive->Id;
            if(locked->Overlaps(names)||locked->Contains(marker)||(script==nullptr&&existing->Contains(marker))){
                keep->UnionWith(names);keep->Add(marker);
            }
        }
        bool rebake=false;
        for(int i=animation->Curves->Count-1;i>=0;--i){
            auto curve=animation->Curves[i];String^ name=curve->Channel;
            rebake|=curve->RigBaked;
            if(curve->Locked||keep->Contains(name))continue;
            bool control=name->StartsWith("ODYSSEY_layer_")||name->StartsWith("ODYSSEY_axis_")||name->StartsWith("ODYSSEY_influence_");
            if(curve->Manual||curve->RigBaked||control)animation->Curves->RemoveAt(i);
        }
        if(Phones!=nullptr){
            auto generated=FacialAnimationGenerator::Generate(Phones,Settings->FramesPerSecond,1.0,animation,
                Settings->AnticipationSeconds,Settings->Interpolation,Settings->Settings);
            generated->Duration=Math::Max(generated->Duration,animation->Duration);
            generated->DirectionCues=animation->DirectionCues;generated->DialogueId=animation->DialogueId;
            animation=generated;
        }
        token.ThrowIfCancellationRequested();
        if(script!=nullptr){
            int oldCues=animation->DirectionCues->Count;
            LipSyncDirectionAuthoring::Apply(animation,script->Lines,matches,token);
            if(animation->DirectionCues->Count<oldCues)
                throw gcnew InvalidOperationException("The screenplay did not restore the recorded directions. No keys were cleared.");
        }
        if(rebake&&animation->Curves->Count>0){
            auto baked=MetaHumanFaceMap::BakePreview(animation,Sample->Rig,token);
            auto retained=gcnew HashSet<String^>();
            for each(auto curve in animation->Curves)retained->Add(curve->Channel);
            for each(auto curve in baked->Curves)if(retained->Add(curve->Channel))animation->Curves->Add(curve);
        }
        token.ThrowIfCancellationRequested();animation->Validate();Result=animation;
    }
    void DocumentSession::InstallPerformance(FacialAnimation^ value)
    {
        SelectedLine->Animation=value;
        speechPreview_=nullptr;upperFacePreview_=nullptr;layerPreview_=nullptr;
        previewCache_=nullptr;editBaseline_=nullptr;
        Changed(this,EventArgs::Empty);NotifyPosition();
    }
    void DocumentSession::CommitManualKeyReset(ManualKeyReset^ reset)
    {
        if(reset==nullptr||reset->Result==nullptr||reset->Source!=Animation||reset->Revision!=revision_||reset->Recording!=path_)
            throw gcnew InvalidOperationException("The animation changed. No keys were cleared.");
        auto entry=gcnew SessionHistory();entry->NamedLineId=SelectedLine->Id;
        entry->Performance=Animation;entry->Revision=revision_;undo_->Add(entry);redo_->Clear();
        auto result=reset->Result;reset->Result=nullptr;reset->Sample=nullptr;reset->Source=nullptr;
        revision_=++nextRevision_;TrimHistory();InstallPerformance(result);
    }
    void DocumentSession::EnsureManualAnimation()
    {
        if(Animation!=nullptr)return;
        double duration=Duration;
        Remember(Snapshot());
        if(SelectedLine==nullptr){project_->Lines->Add(gcnew DialogueLine());SelectedIndex=project_->Lines->Count-1;}
        auto animation=gcnew FacialAnimation();
        animation->DialogueId=SelectedLine->Id;
        animation->Duration=duration;
        animation->FramesPerSecond=project_->FramesPerSecond;
        SelectedLine->Animation=animation;
        Notify();
    }
    void DocumentSession::DeleteSelectedLine()
    {
        if (SelectedLine == nullptr) return;
        String^ id = SelectedLine->Id;
        for each (DialogueLine^ line in project_->Lines) if (line->Branches->Contains(id)) throw gcnew InvalidOperationException("Remove branches targeting this line before deleting it.");
        Remember(Snapshot()); project_->Lines->RemoveAt(SelectedIndex); SelectedIndex = -1; Notify();
    }
    void DocumentSession::SelectLine(int index) { if (index == SelectedIndex) return; RangeStart=0;rangeEnd_=0;RangePlayback=false;speechPreview_=nullptr;Stop(); audio_ = nullptr; waveformPeaks_=nullptr; player_->SetAudio(nullptr); matches_=nullptr; SelectedIndex = index; previewCache_=nullptr; Changed(this,EventArgs::Empty); }
    void DocumentSession::CommitProperties(String^ before)
    {
        try { DialogueProjectSerializer::Validate(project_); } catch (Exception^) { Restore(before); throw; }
        if (before != Snapshot()) Remember(before); Notify();
    }
    void DocumentSession::ApplySnapshot(String^ snapshot)
    {
        auto next = DialogueProjectSerializer::Deserialize(snapshot); Remember(Snapshot()); project_ = next; Notify();
    }
    void DocumentSession::Restore(String^ snapshot)
    {
        String^ id=SelectedLine==nullptr?"":SelectedLine->Id;
        String^ audioPath=SelectedLine==nullptr?"":SelectedLine->AudioPath;
        project_=DialogueProjectSerializer::Deserialize(snapshot);
        if(SelectedIndex>=project_->Lines->Count)SelectedIndex=-1;
        if(SelectedLine==nullptr||SelectedLine->Id!=id||SelectedLine->AudioPath!=audioPath)
        { Stop();audio_=nullptr;player_->SetAudio(nullptr);matches_=nullptr; }
        Notify();
    }
    void DocumentSession::MoveHistory(List<SessionHistory^>^ from,List<SessionHistory^>^ to)
    {
        if(from->Count==0)return;auto entry=from[from->Count-1];auto reverse=gcnew SessionHistory();reverse->Revision=revision_;
        if(entry->Performance!=nullptr){
            int index=-1;
            for(int i=0;i<project_->Lines->Count;++i)if(project_->Lines[i]->Id==entry->NamedLineId)index=i;
            if(index<0)throw gcnew InvalidOperationException("The recording no longer exists.");
            if(SelectedIndex!=index)SelectLine(index);
            reverse->Performance=Animation;reverse->NamedLineId=entry->NamedLineId;
            from->RemoveAt(from->Count-1);to->Add(reverse);revision_=entry->Revision;
            InstallPerformance(entry->Performance);
        }
        else if(entry->NamedCurves!=nullptr){int index=-1;for(int i=0;i<project_->Lines->Count;++i)if(project_->Lines[i]->Id==entry->NamedLineId)index=i;if(index<0)throw gcnew InvalidOperationException("Edited dialogue no longer exists.");if(SelectedIndex!=index)SelectLine(index);auto names=gcnew array<String^>(entry->NamedCurves->Count);entry->NamedCurves->Keys->CopyTo(names,0);reverse->NamedLineId=entry->NamedLineId;reverse->NamedCurves=CaptureNamedCurves(names);from->RemoveAt(from->Count-1);to->Add(reverse);revision_=entry->Revision;ApplyNamedCurves(entry->NamedCurves);}
        else if(entry->Generation!=nullptr){reverse->Generation=CaptureGenerationSettings();from->RemoveAt(from->Count-1);to->Add(reverse);revision_=entry->Revision;ApplyGenerationSettings(entry->Generation);}
        else if(entry->Markers!=nullptr){
            DialogueLine^ line=nullptr;for each(auto candidate in project_->Lines)if(candidate->Id==entry->MarkerLineId){line=candidate;break;}if(line==nullptr)throw gcnew InvalidOperationException("Marker dialogue no longer exists.");
            reverse->MarkerLineId=line->Id;reverse->Markers=CopyMarkers(line->Markers);line->Markers=entry->Markers;from->RemoveAt(from->Count-1);to->Add(reverse);revision_=entry->Revision;NotifyCurves();
        }
        else if(entry->Curves==nullptr){reverse->Snapshot=Snapshot();from->RemoveAt(from->Count-1);to->Add(reverse);revision_=entry->Revision;Restore(entry->Snapshot);}
        else{
            int index=-1;for(int i=0;i<project_->Lines->Count;++i)if(project_->Lines[i]->Id==entry->Curves->LineId){index=i;break;}if(index<0)throw gcnew InvalidOperationException("The edited dialogue line no longer exists.");
            if(SelectedIndex!=index)SelectLine(index);auto indices=gcnew array<int>(entry->Curves->Curves->Count);entry->Curves->Curves->Keys->CopyTo(indices,0);reverse->Curves=BeginCurveEdit(indices);from->RemoveAt(from->Count-1);to->Add(reverse);revision_=entry->Revision;CancelCurveEdit(entry->Curves);
        }
    }
    void DocumentSession::Undo(){MoveHistory(undo_,redo_);}
    void DocumentSession::Redo(){MoveHistory(redo_,undo_);}
    void DocumentSession::SetAudio(PcmAudio^ audio) { Stop(); LoopSelection=false; matches_=nullptr; audio_ = audio; waveformPeaks_=nullptr; player_->SetAudio(audio==nullptr?nullptr:gcnew Func<array<Byte>^>(audio, &PcmAudio::ToWave)); Changed(this,EventArgs::Empty); }
    void DocumentSession::SetMatches(Odyssey::Classes::Systems::Dialogue::Alignment::DialogueAudioMatchReport^ report) { matches_=report; }
    String^ DocumentSession::Subtitle::get()
    {
        if(!ShowSubtitles||audio_==nullptr || matches_==nullptr)return "";
        for each(auto match in matches_->Matches) if(position_>=match->Start && position_<match->End)
            return match->Character+": "+match->Text;
          return "";
    }
    int DocumentSession::RecognizedWordIndex(double seconds)
    {
        if(audio_==nullptr||matches_==nullptr||matches_->Recognition==nullptr)return -1;
        auto words=matches_->Recognition->Words;int lo=0,hi=words->Count;
        while(lo<hi){int mid=lo+(hi-lo)/2;if(words[mid]->Start<=seconds)lo=mid+1;else hi=mid;}
        int index=lo-1;return index>=0&&seconds<words[index]->End?index:-1;
    }
    void DocumentSession::AssociateAudio(String^ path)
    {
        if (SelectedLine == nullptr || path_->Length == 0) throw gcnew InvalidOperationException("Save the project and select a dialogue line first.");
        String^ root = ProductionWorkflow::ResourceDirectory(path_) + Path::DirectorySeparatorChar;
        String^ full = Path::GetFullPath(path);
        if (!full->StartsWith(root, StringComparison::OrdinalIgnoreCase)) throw gcnew InvalidOperationException("Copy the recording into the project folder before associating it.");
        String^ relative = full->Substring(root->Length)->Replace('\\', '/'); DialogueProjectSerializer::ValidatePath(relative);
        Remember(Snapshot()); if (SelectedLine->AudioPath->Length != 0 && !SelectedLine->Takes->Contains(SelectedLine->AudioPath)) SelectedLine->Takes->Add(SelectedLine->AudioPath);
        SelectedLine->AudioPath = relative; SelectedLine->Status = DialogueStatus::Recorded; Notify();
    }
    void DocumentSession::ResetVisualClock()
    {
        clock_->Restart();
        lastDevice_=player_->Position;
        lastVisualTick_=0;
        trackingDevice_=false;
    }
    double DocumentSession::VisualPosition(double device,double elapsed)
    {
        // Wait for actual audio motion after open/seek/resume. Between the
        // transport's discrete MCI observations advance on the monotonic clock.
        double dt=Math::Max(0.0,elapsed-lastVisualTick_);
        lastVisualTick_=elapsed;
        if(!trackingDevice_){
            if(device<=lastDevice_)return position_;
            trackingDevice_=true;
            lastDevice_=device;
            return Math::Max(position_,device);
        }
        double predicted=position_+dt*playbackRate_;
        if(device!=lastDevice_){
            lastDevice_=device;
            double error=device-predicted;
            // Small phase corrections avoid jumping on quantized observations.
            predicted+=Math::Abs(error)>.080*playbackRate_?error:error*.08;
        }
        // Bound lead on a stalled device. Never interpolate past the audio end.
        return Math::Max(position_,Math::Min(predicted,Math::Min(audio_->Duration,device+.050*playbackRate_)));
    }
    void DocumentSession::Seek(double seconds)
    {
        if (Double::IsNaN(seconds) || Double::IsInfinity(seconds)) throw gcnew ArgumentOutOfRangeException("seconds");
        position_ = Math::Max(0.0, Math::Min(Duration, seconds)); startPosition_ = position_;
        audioTail_=audio_!=nullptr&&position_>=audio_->Duration;player_->Seek(position_);ResetVisualClock();
        NotifyPosition();
    }
    void DocumentSession::PlaybackRate::set(double value){if(Double::IsNaN(value)||value<.25||value>2)throw gcnew ArgumentOutOfRangeException("value");player_->SetRate(value);startPosition_=position_;playbackRate_=value;ResetVisualClock();NotifyPosition();}
    void DocumentSession::SeekDialogue(bool next){if(matches_==nullptr||matches_->Matches->Count==0){Seek(next?Duration:0);return;}double target=next?Duration:0;for each(auto match in matches_->Matches){if(next&&match->Start>position_+.001)target=Math::Min(target,match->Start);if(!next&&match->Start<position_-.001)target=Math::Max(target,match->Start);}Seek(target);}
    void DocumentSession::Play()
    {
        if(playing_)return;
        if(RangePlayback&&(position_<RangeStart||position_>=RangeEnd))Seek(RangeStart);else if(position_ >= Duration)Seek(0);
        player_->SetPlaying(true);startPosition_=position_;ResetVisualClock();playing_=true;paused_=false;
        NotifyPosition();
    }
    void DocumentSession::Pause()
    {
        if(!playing_)return;
        player_->SetPlaying(false);clock_->Stop();playing_=false;paused_=true;
        NotifyPosition();
    }
    void DocumentSession::PlayPause() { if(playing_)Pause();else Play(); }
    void DocumentSession::Stop() { audioTail_=false;playing_=false;paused_=false;clock_->Stop();player_->Stop();position_=startPosition_=0;NotifyPosition(); }
    void DocumentSession::Tick()
    {
        String^ error=player_->TakeError();if(error!=nullptr){Pause();throw gcnew InvalidOperationException(error);}
        if(!playing_)return;
        if(audio_!=nullptr&&!audioTail_&&player_->Ended){audioTail_=true;startPosition_=Math::Max(position_,audio_->Duration);clock_->Restart();}
        position_=audio_==nullptr||audioTail_?startPosition_+clock_->Elapsed.TotalSeconds*playbackRate_:VisualPosition(player_->Position,clock_->Elapsed.TotalSeconds);
        if(RangePlayback&&position_>=RangeEnd){if(LoopPlayback){Seek(RangeStart);player_->SetPlaying(true);}else{Pause();Seek(RangeEnd);}return;}
        if(LoopPlayback&&LoopSelection&&LoopEnd>LoopStart&&position_>=LoopEnd){Seek(LoopStart);player_->SetPlaying(true);return;}
        if(position_>=Duration){if(LoopPlayback){Seek(LoopSelection&&LoopEnd>LoopStart?LoopStart:0);player_->SetPlaying(true);}else Stop();return;}
        NotifyPosition();
    }
    String^ DocumentSession::FormatTime(double seconds){
        int fps=project_->FramesPerSecond;long long frame=static_cast<long long>(Math::Round(seconds*fps));
        if(TimeDisplay==1)return frame.ToString();
        if(TimeDisplay==2)return String::Format("{0:00}:{1:00}:{2:00}:{3:00}",frame/(fps*3600),(frame/(fps*60))%60,(frame/fps)%60,frame%fps);
        return seconds.ToString("F2");
    }
    void DocumentSession::ConfigureTimeline(int fps,int display,double start,double end,double speed,bool loop,bool useRange){
        if((fps!=30&&fps!=60)||display<0||display>2||Double::IsNaN(start)||Double::IsNaN(end)||Double::IsInfinity(start)||Double::IsInfinity(end)||start<0||end<=start||end>86400||Double::IsNaN(speed)||speed<.25||speed>2)throw gcnew ArgumentException("Choose a valid frame rate, speed and increasing time range.");
        Pause();EnsureManualAnimation();auto before=Snapshot();project_->FramesPerSecond=fps;Animation->FramesPerSecond=fps;Animation->Duration=Math::Max(Animation->Duration,end);CommitProperties(before);
        TimeDisplay=display;RangeStart=start;rangeEnd_=end;RangePlayback=useRange;LoopPlayback=loop;PlaybackRate=speed;TimelineSettingsChanged(this,EventArgs::Empty);GenerationSettingsChanged(this,EventArgs::Empty);Seek(Math::Max(start,Math::Min(end,Position)));
    }
    void DocumentSession::StepKey(bool next){
        double target=next?RangeEnd:RangeStart;bool found=false;
        if(Animation!=nullptr)for each(auto curve in Animation->Curves)if(!curve->Channel->StartsWith("ODYSSEY_axis_"))for each(auto key in curve->Keys){if(next&&key->Time>Position+1e-7&&(!found||key->Time<target)){target=key->Time;found=true;}if(!next&&key->Time<Position-1e-7&&(!found||key->Time>target)){target=key->Time;found=true;}}
        Pause();Seek(target);
    }
    void DocumentSession::AddMarker()
    {
        if(SelectedLine==nullptr)return;
        for each(auto existing in SelectedLine->Markers)if(Math::Abs(existing->Time-position_)<.001)return;
        auto entry=gcnew SessionHistory();entry->MarkerLineId=SelectedLine->Id;entry->Markers=CopyMarkers(SelectedLine->Markers);entry->Revision=revision_;auto marker=gcnew TimelineMarker();marker->Time=position_;
        marker->Name="Marker "+(SelectedLine->Markers->Count+1).ToString();SelectedLine->Markers->Add(marker);
        undo_->Add(entry);redo_->Clear();revision_=++nextRevision_;TrimHistory();NotifyCurves();
    }
    void DocumentSession::SetUpperFacePreview(Dictionary<String^, double>^ pose)
    {
        upperFacePreview_ = pose == nullptr ? nullptr : gcnew Dictionary<String^, double>(pose);
        PreviewChanged(this, EventArgs::Empty);
    }
    void DocumentSession::Notify() { previewCache_=nullptr; editBaseline_=Snapshot();if(editBaseline_!=baseline_&&revision_==savedRevision_)revision_=++nextRevision_; Changed(this, EventArgs::Empty); }
}}

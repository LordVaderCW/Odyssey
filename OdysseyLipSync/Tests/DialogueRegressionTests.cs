// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
// Standalone console regression harness, never part of the Windows Forms application.
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Packaging;
using System.Text;
using System.Threading;
using WF = System.Windows.Forms;
using UI = OdysseyLipSync.UI;
using Odyssey.Classes.Systems.Dialogue.Script;
using Odyssey.Classes.Systems.Dialogue.Audio;
using Odyssey.Classes.Systems.Dialogue.Phonetics;
using Odyssey.Classes.Systems.Dialogue.Providers;
using Odyssey.Classes.Systems.Dialogue.Visemes;
using Odyssey.Classes.Systems.Dialogue.Animation;
using Odyssey.Classes.Systems.Dialogue.Serialization;
using Odyssey.Classes.Systems.Dialogue.Characters;
using Odyssey.Classes.Systems.Dialogue.Expressions;
using Odyssey.Classes.Systems.Dialogue.Alignment;

internal static class DialogueRegressionTests
{
    private static int assertions;
    private static void Check(bool condition, string name) { ++assertions; if (!condition) throw new Exception(name); }
    private static void Near(double actual, double expected, double tolerance, string name) { Check(Math.Abs(actual-expected) <= tolerance, name + ": " + actual); }
    private static void Reject(Action action, string name) { bool rejected = false; try { action(); } catch (Exception ex) { if (ex is FormatException || ex is ArgumentException || ex is NotSupportedException || ex is InvalidOperationException || ex is EndOfStreamException) rejected = true; else throw; } Check(rejected, name); }
    private static int ControlSettingsSubscribers()
    {
        int count=0;
        foreach(var field in typeof(UI.OdysseyControlSettings).GetFields(System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic))
        {
            var handler=field.GetValue(null) as Delegate;
            if(handler!=null)count+=handler.GetInvocationList().Length;
        }
        return count;
    }
    private static void Stage(string directory, string name, Action test)
    {
        var clock=System.Diagnostics.Stopwatch.StartNew();
        using(var process=System.Diagnostics.Process.GetCurrentProcess())
        {
            var cpu=process.TotalProcessorTime;
            string path=Path.Combine(directory,"regression-progress.log");
            File.AppendAllText(path,DateTime.UtcNow.ToString("O")+" START "+name+" forms="+WF.Application.OpenForms.Count+" subscribers="+ControlSettingsSubscribers()+Environment.NewLine);
            try { test(); }
            finally
            {
                process.Refresh();
                File.AppendAllText(path,DateTime.UtcNow.ToString("O")+" END "+name+" elapsed="+clock.Elapsed.TotalSeconds.ToString("F2",System.Globalization.CultureInfo.InvariantCulture)+" cpu="+(process.TotalProcessorTime-cpu).TotalSeconds.ToString("F2",System.Globalization.CultureInfo.InvariantCulture)+" forms="+WF.Application.OpenForms.Count+" privateMB="+(process.PrivateMemorySize64/1048576)+" subscribers="+ControlSettingsSubscribers()+Environment.NewLine);
            }
        }
    }
    public static int Main(string[] args)
    {
        try
        {
            if(args.Length>1&&Environment.GetEnvironmentVariable("ODYSSEY_REGRESSION_SUITE")=="Playback")return PlaybackTests.Run(args[0],args[1]);
            if(args.Length>1&&args[1]=="--writer"){
                Console.WriteLine("PASS: "+EditorWorkspaceTests.Writer(args[0])+" screenplay assertions");return 0;
            }
            if(args.Length>1&&args[1]=="--editors"){
                Phonetics();Animation();SpeechPreparation();MouthArticulation();ConnectedSpeech();HmphRecoveryTests();FinalLRelease();PhraseBoundaries();ShortSpeechTransitions();
                DopeTrackAlignment();LiveCurveDragPreview();
                assertions+=EditorWorkspaceTests.Run(args[0]);
                Console.WriteLine("PASS: "+assertions+" speech and editor workspace assertions");return 0;
            }
            if(args.Length>1&&args[1]=="--authoring"){SpeechEnvelopeControls(args[0]);GenerationCurveSettings(args[0]);assertions+=FacialAuthoringTests.Run(args[0]);CenteredExpressionControls(args[0]);AllPairedExpressionControls();FacialSetupLayers(args[0]);AutoKeyAndDirections(args[0]);Console.WriteLine("PASS: "+assertions+" facial authoring assertions");return 0;}
            if(args.Length>1&&args[1]=="--workspace"){
                Stage(args[0],"FixedWorkspace",delegate{assertions+=DockingInteractionTests.RunCharacterPanel(args[0]);});
                Stage(args[0],"GuidedWorkspace",delegate{GuidedWorkspace(args[0]);});
                Stage(args[0],"StartupPresentation",delegate{StartupPresentation(args[0]);});
                Stage(args[0],"WindowMoveUpdates",delegate{WindowMoveUpdates();});
                Stage(args[0],"BackgroundProjectLoading",delegate{BackgroundProjectLoading(args[0]);});
                Stage(args[0],"FacialSetupLayers",delegate{FacialSetupLayers(args[0]);});
                Stage(args[0],"AutoKeyAndDirections",delegate{AutoKeyAndDirections(args[0]);});
                Console.WriteLine("PASS: "+assertions+" workspace and standalone authoring assertions");return 0;
            }
            if(args.Length>1&&args[1]=="--character-panel"){assertions+=DockingInteractionTests.RunCharacterPanel(args[0]);Console.WriteLine("PASS: "+assertions+" fixed character panel assertions");return 0;}
            if(args.Length>1&&args[1]=="--splitter-drag")
            {
                assertions+=DockingInteractionTests.RunSplitters(args[0]);
                assertions+=ScrollbarMetricsTests.Run(args[0]);
                assertions+=ArtworkRendererTests.Run(args[0]);
                Console.WriteLine("PASS: "+assertions+" native splitter layout, scrollbar and artwork assertions");return 0;
            }
            if(args.Length>1&&args[1]=="--docking-interaction"){assertions+=DockingInteractionTests.Run(args[0]);Console.WriteLine("PASS: "+assertions+" docking interaction assertions");return 0;}
            if(args.Length>1&&args[1]=="--desktop-framework"){DesktopFramework(args[0]);Console.WriteLine("PASS: "+assertions+" desktop framework assertions");return 0;}
            if(args.Length>1&&args[1]=="--scrollbar-metrics"){assertions+=ScrollbarMetricsTests.Run(args[0]);Console.WriteLine("PASS: "+assertions+" scrollbar geometry assertions");return 0;}
            if(args.Length>1&&args[1]=="--settings-appearance"){
                assertions+=SettingsAppearanceTests.Run(args[0]);
                ControlCustomisations(args[0]);
                PluginInstallation(args[0]);
                Console.WriteLine("PASS: "+assertions+" application settings assertions");return 0;
            }
            if(args.Length>1&&args[1]=="--appearance"){assertions+=ThemePersistenceTests.Run(args[0]);assertions+=SettingsAppearanceTests.Run(args[0]);assertions+=DockingInteractionTests.Run(args[0]);assertions+=ScrollbarMetricsTests.Run(args[0]);Console.WriteLine("PASS: "+assertions+" appearance and docking assertions");return 0;}
            if(args.Length>1&&args[1]=="--artwork-renderer"){assertions+=ArtworkRendererTests.Run(args[0]);Console.WriteLine("PASS: "+assertions+" artwork renderer assertions");return 0;}
            if(args.Length>1&&args[1]=="--custom-input"){assertions+=CustomControlInputTests.Run(args[0]);Console.WriteLine("PASS: "+assertions+" custom component input assertions");return 0;}
            if(args.Length>1&&args[1]=="--preview-interaction"){FeedbackRecording(args[0]);assertions+=PreviewInteractionTests.Run(args[0]);Console.WriteLine("PASS: "+assertions+" live preview interaction assertions");return 0;}
            if(args.Length>1&&args[1]=="--custom-components"){CustomComponentOwnership(args[0]);Console.WriteLine("PASS: "+assertions+" custom component assertions");return 0;}
            if(args.Length>1&&args[1]=="--background-open"){BackgroundProjectLoading(args[0]);Console.WriteLine("PASS: "+assertions+" background open assertions");return 0;}
            if(args.Length>1&&args[1]=="--chrome-artwork"){ChromeArtworkPresentation(args[0]);Console.WriteLine("PASS: "+assertions+" chrome artwork assertions");return 0;}
            if(args.Length>1&&args[1]=="--layout-artwork"){LayoutArtworkPresentation(args[0]);Console.WriteLine("PASS: "+assertions+" layout artwork assertions");return 0;}
            if(args.Length>1&&args[1]=="--navigation"){NavigationArtworkPresentation(args[0]);Console.WriteLine("PASS: "+assertions+" navigation assertions");return 0;}
            if(args.Length>1&&args[1]=="--standard"){StandardArtworkPresentation(args[0]);Console.WriteLine("PASS: "+assertions+" standard control assertions");return 0;}
            if(args.Length>1&&args[1]=="--combo-fields"){assertions+=CustomComboInputTests.Run(args[0]);FieldArtworkPresentation(args[0]);Console.WriteLine("PASS: "+assertions+" combo artwork and input assertions");return 0;}
            if(args.Length>1&&args[1]=="--fields"){FieldArtworkPresentation(args[0]);Console.WriteLine("PASS: "+assertions+" field assertions");return 0;}
            if(args.Length>1&&args[1]=="--fields-chrome"){FieldArtworkPresentation(args[0]);ChromeArtworkPresentation(args[0]);Console.WriteLine("PASS: "+assertions+" field and subsequent menu lifecycle assertions");return 0;}
            if(args.Length>1&&args[1]=="--scrollbars"){ScrollbarArtworkPresentation(args[0]);Console.WriteLine("PASS: "+assertions+" scrollbar assertions");return 0;}
            if(args.Length>1&&args[1]=="--dialogue"){ScreenplayEdits();DetectedDirectionsTab(args[0]);GuidedWorkspace(args[0]);Console.WriteLine("PASS: "+assertions+" dialogue system assertions");return 0;}
            if(args.Length>1&&args[1]=="--metahuman"){MetaHumanPreview(args[0]);Console.WriteLine("PASS: "+assertions+" local MetaHuman assertions");return 0;}
            if(args.Length>1&&args[1]=="--explorer"){SidebarExplorer(args[0]);Console.WriteLine("PASS: "+assertions+" explorer assertions");return 0;}
            if(args.Length>1&&args[1]=="--controls"){Stage(args[0],"Preview3D",delegate { Preview3D(args[0]); });Stage(args[0],"ControlCustomisations",delegate { ControlCustomisations(args[0]); });Stage(args[0],"GuidedWorkspace",delegate { GuidedWorkspace(args[0]); });Console.WriteLine("PASS: "+assertions+" control settings and workspace assertions");return 0;}
            if(args.Length>1&&args[1]=="--theme"){ThemePresentation(args[0]);Console.WriteLine("PASS: "+assertions+" theme assertions");return 0;}
            if(args.Length>1&&args[1]=="--animation-layout"){AnimationCompositeLayout(args[0]);DopeTrackAlignment();Console.WriteLine("PASS: "+assertions+" animation composite assertions");return 0;}
            if(args.Length>1&&args[1]=="--physical-tabs"){PhysicalAnimationTabs();Console.WriteLine("PASS: "+assertions+" physical Animation tab assertions");return 0;}
            if(args.Length>1&&args[1]=="--animation-plots"){AnimationPlotPresentation(args[0]);Console.WriteLine("PASS: "+assertions+" animation plot assertions");return 0;}
            if(args.Length>1&&args[1]=="--curve-preview"){LiveCurveDragPreview();Console.WriteLine("PASS: "+assertions+" active curve preview assertions");return 0;}
            if(args.Length>1&&args[1]=="--startup"){StartupPresentation(args[0]);Console.WriteLine("PASS: "+assertions+" startup assertions");return 0;}
            if(args.Length>1&&args[1]=="--window-move"){WindowMoveUpdates();Console.WriteLine("PASS: "+assertions+" window move assertions");return 0;}
            if(args.Length>1&&args[1]=="--relocation"){BuildOutputPaths(args[0]);Console.WriteLine("PASS: "+assertions+" relocation assertions");return 0;}
            if(args.Length>1&&args[1]=="--editors"){assertions+=EditorWorkspaceTests.Run(args[0]);Console.WriteLine("PASS: "+assertions+" editor workspace assertions");return 0;}
            if(args.Length>1&&args[1]=="--authoring"){AutoKeyAndDirections(args[0]);Console.WriteLine("PASS: "+assertions+" authoring assertions");return 0;}
            if(args.Length>1&&args[1]=="--directiontiming"){DirectionTiming(args[0]);BasicDirectionAnimation();NamedDirectionControls();Console.WriteLine("PASS: "+assertions+" direction timing assertions");return 0;}
            File.WriteAllText(Path.Combine(args[0],"regression-progress.log"),String.Empty);
            // Keep desktop-input checks together at the start of the idle window.
            string suite=Environment.GetEnvironmentVariable("ODYSSEY_REGRESSION_SUITE")??"All";
            if(suite!="All"&&suite!="Automated"&&suite!="Desktop")throw new ArgumentException("Unknown regression suite: "+suite);
            if(suite!="Automated")
            {
                Stage(args[0],"DockingInteractionTests",delegate { assertions+=DockingInteractionTests.Run(args[0]); });
                Stage(args[0],"CustomControlInputTests",delegate { assertions+=CustomControlInputTests.Run(args[0]); });
            }
            if(suite=="Desktop"){Console.WriteLine("PASS: "+assertions+" desktop input assertions (automated suite not run)");return 0;}
            if(suite=="Automated")Console.WriteLine("Automated suite: desktop input checks must be verified separately.");
            Stage(args[0],"ThemePersistenceTests",delegate { assertions+=ThemePersistenceTests.Run(args[0]); });
            Stage(args[0],"SettingsAppearanceTests",delegate { assertions+=SettingsAppearanceTests.Run(args[0]); });
            Stage(args[0],"ScrollbarMetricsTests",delegate { assertions+=ScrollbarMetricsTests.Run(args[0]); });
            Stage(args[0],"ArtworkRendererTests",delegate { assertions+=ArtworkRendererTests.Run(args[0]); });
            Stage(args[0],"PreviewInteractionTests",delegate { assertions+=PreviewInteractionTests.Run(args[0]); });
            Stage(args[0],"CustomComponentOwnership",delegate { CustomComponentOwnership(args[0]); });
            Stage(args[0],"ScreenplayEdits",delegate { ScreenplayEdits(); });
            Stage(args[0],"WindowMoveUpdates",delegate { WindowMoveUpdates(); });
            Stage(args[0],"NewProjectCreation",delegate { NewProjectCreation(args[0]); });
            Stage(args[0],"SpeechEnvelopeControls",delegate { SpeechEnvelopeControls(args[0]); });
            Stage(args[0],"LinkedExpressionControls",delegate { LinkedExpressionControls(); });
            Stage(args[0],"AllPairedExpressionControls",delegate { AllPairedExpressionControls(); });
            Stage(args[0],"CenteredExpressionControls",delegate { CenteredExpressionControls(args[0]); });
            Stage(args[0],"ImmediateDragFeedback",delegate { ImmediateDragFeedback(args[0]); });
            Stage(args[0],"SliderArtworkPresentation",delegate { SliderArtworkPresentation(args[0]); });
            Stage(args[0],"SelectionArtworkPresentation",delegate { SelectionArtworkPresentation(args[0]); });
            Stage(args[0],"ScrollbarArtworkPresentation",delegate { ScrollbarArtworkPresentation(args[0]); });
            Stage(args[0],"FieldArtworkPresentation",delegate { FieldArtworkPresentation(args[0]); });
            Stage(args[0],"StandardArtworkPresentation",delegate { StandardArtworkPresentation(args[0]); });
            Stage(args[0],"NavigationArtworkPresentation",delegate { NavigationArtworkPresentation(args[0]); });
            Stage(args[0],"LayoutArtworkPresentation",delegate { LayoutArtworkPresentation(args[0]); });
            Stage(args[0],"ChromeArtworkPresentation",delegate { ChromeArtworkPresentation(args[0]); });
            Stage(args[0],"LiveSliderTransport",delegate { LiveSliderTransport(); });
            Stage(args[0],"BuildOutputPaths",delegate { BuildOutputPaths(args[0]); });
            Stage(args[0],"StatusBarUpdates",delegate { StatusBarUpdates(); });
            Stage(args[0],"PluginInstallation",delegate { PluginInstallation(args[0]); });
            Stage(args[0],"BackgroundProjectLoading",delegate { BackgroundProjectLoading(args[0]); });
            Stage(args[0],"GenerationSettingsResponsiveness",delegate { GenerationSettingsResponsiveness(args[0]); });
            Stage(args[0],"FacialSetupLayers",delegate { FacialSetupLayers(args[0]); });
            Stage(args[0],"FeedbackRecording",delegate { FeedbackRecording(args[0]); });
            Stage(args[0],"DesktopFramework",delegate { DesktopFramework(args[0]); });
            Stage(args[0],"GenerationCurveSettings",delegate { GenerationCurveSettings(args[0]); });
            Stage(args[0],"CompactCurveHistory",delegate { CompactCurveHistory(args[0]); });
            Stage(args[0],"SourceCurveEditing",delegate { SourceCurveEditing(args[0]); });
            Stage(args[0],"PreviewEditorDiscovery",delegate { PreviewEditorDiscovery(args[0]); });
            Stage(args[0],"FrameRateDefaults",delegate { FrameRateDefaults(); });
            Stage(args[0],"SpeechPreparation",delegate { SpeechPreparation(); });
            Stage(args[0],"MouthArticulation",delegate { MouthArticulation(); });
            Stage(args[0],"ConnectedSpeech",delegate { ConnectedSpeech();HmphRecoveryTests();FinalLRelease();PhraseBoundaries();ShortSpeechTransitions(); });
            Stage(args[0],"ReadableScreenplay",delegate { ReadableScreenplay(); });
            Stage(args[0],"LegacyLipAndUnrealCsv",delegate { LegacyLipAndUnrealCsv(args[0], args[1]); });
            Stage(args[0],"Audio",delegate { Audio(); });
            Stage(args[0],"Script",delegate { Script(); });
            Stage(args[0],"Phonetics",delegate { Phonetics(); });
            Stage(args[0],"Animation",delegate { Animation(); });
            Stage(args[0],"RigsAndExpressions",delegate { RigsAndExpressions(); });
            Stage(args[0],"Serialization",delegate { Serialization(args[0]); });
            Stage(args[0],"AcousticAlignmentAndWorkflow",delegate { AcousticAlignmentAndWorkflow(args[0]); });
            Stage(args[0],"CharacterSelection",delegate { CharacterSelection(args[0]); });
            Stage(args[0],"RecordingRemoval",delegate { RecordingRemoval(args[0]); });
            Stage(args[0],"WriterDirections",delegate { WriterDirections(); });
            Stage(args[0],"DirectionTiming",delegate { DirectionTiming(args[0]); });
            Stage(args[0],"BasicDirectionAnimation",delegate { BasicDirectionAnimation(); });
            Stage(args[0],"NamedDirectionControls",delegate { NamedDirectionControls(); });
            Stage(args[0],"WordImport",delegate { WordImport(args[0]); });
            Stage(args[0],"Mp3Import",delegate { Mp3Import(args[0], args[1]); });
            Stage(args[0],"WordMatching",delegate { WordMatching(); });
            Stage(args[0],"WordTimedEstimates",delegate { WordTimedEstimates(); });
            Stage(args[0],"UpperFace",delegate { UpperFace(); });
            Stage(args[0],"ExternalProvider",delegate { ExternalProvider(args[0], args[1]); });
            Stage(args[0],"MetaHumanPreview",delegate { MetaHumanPreview(args[0]); });
            Stage(args[0],"Preview3D",delegate { Preview3D(args[0]); });
            Stage(args[0],"ThemePresentation",delegate { ThemePresentation(args[0]); });
            Stage(args[0],"AnimationCompositeLayout",delegate { AnimationCompositeLayout(args[0]); });
            Stage(args[0],"DopeTrackAlignment",delegate { DopeTrackAlignment(); });
            Stage(args[0],"AnimationPlotPresentation",delegate { AnimationPlotPresentation(args[0]); });
            Stage(args[0],"LiveCurveDragPreview",delegate { LiveCurveDragPreview(); });
            Stage(args[0],"StartupPresentation",delegate { StartupPresentation(args[0]); });
            Stage(args[0],"ControlCustomisations",delegate { ControlCustomisations(args[0]); });
            Stage(args[0],"GuidedWorkspace",delegate { GuidedWorkspace(args[0]); });
            Stage(args[0],"SidebarExplorer",delegate { SidebarExplorer(args[0]); });
            Stage(args[0],"DetectedDirectionsTab",delegate { DetectedDirectionsTab(args[0]); });
            Stage(args[0],"DirectionReaderFormatting",delegate { DirectionReaderFormatting(args[0]); });
            Stage(args[0],"AutoKeyAndDirections",delegate { AutoKeyAndDirections(args[0]); });
            Console.WriteLine("PASS: " + assertions + " assertions"); return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
    }
    private static void CustomComponentOwnership(string directory)
    {
        TreeCheckboxLifecycle();
        var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
        var assembly=typeof(UI.OdysseyTextBox).Assembly;
        foreach(var type in assembly.GetTypes())
            if(type.Namespace=="OdysseyLipSync.UI")
                Check(!typeof(WF.NativeWindow).IsAssignableFrom(type)&&!typeof(WF.IMessageFilter).IsAssignableFrom(type),"custom components do not install global/native overlay bindings: "+type.Name);
        var expected=new Dictionary<Type,Type>{
            {typeof(WF.TextBox),typeof(UI.OdysseyTextBox)},{typeof(WF.RichTextBox),typeof(UI.OdysseyRichTextBox)},
            {typeof(WF.ListBox),typeof(UI.OdysseyListBox)},{typeof(WF.ComboBox),typeof(UI.OdysseyComboBox)},
            {typeof(WF.NumericUpDown),typeof(UI.OdysseyNumericUpDown)},{typeof(WF.Panel),typeof(UI.OdysseyPanel)},
            {typeof(WF.PropertyGrid),typeof(UI.OdysseyPropertyInspector)},
            {typeof(WF.GroupBox),typeof(UI.OdysseyGroupBox)},{typeof(WF.SplitContainer),typeof(UI.OdysseySplitContainer)},
            {typeof(WF.Splitter),typeof(UI.OdysseySplitter)},{typeof(WF.ProgressBar),typeof(UI.OdysseyProgressBar)},
            {typeof(WF.DataGridView),typeof(UI.OdysseyGridView)},{typeof(WF.ListView),typeof(UI.OdysseyListView)},
            {typeof(WF.TreeView),typeof(UI.OdysseyTreeView)},{typeof(WF.TabControl),typeof(UI.OdysseyTabControl)},
            {typeof(WF.ToolStrip),typeof(UI.OdysseyToolBar)},{typeof(WF.MenuStrip),typeof(UI.OdysseyMenuBar)},
            {typeof(WF.StatusStrip),typeof(UI.OdysseyStatusBar)},{typeof(WF.Button),typeof(UI.OdysseyButton)}};
        using(var form=new OdysseyLipSync.Forms.MainForm())
        {
            form.GetType().GetField("verificationMode_",flags).SetValue(form,true);
            var pending=new Queue<WF.Control>();pending.Enqueue(form);int custom=0;
            while(pending.Count>0)
            {
                var control=pending.Dequeue();
                Type derived;Check(!expected.TryGetValue(control.GetType(),out derived),"application component is a derived custom control: "+control.GetType().Name+" / "+control.Name);
                foreach(var entry in expected)if(entry.Value.IsInstanceOfType(control)){custom++;break;}
                if(control.ContextMenuStrip!=null)Check(control.ContextMenuStrip is UI.OdysseyContextMenu,"application context menu is an owned custom control");
                foreach(WF.Control child in control.Controls)pending.Enqueue(child);
            }
            Check(custom>30,"main application constructs the custom component family throughout its workspace");
        }
        string previous=UI.OdysseyThemeManager.Preset;
        try
        {
            UI.OdysseyThemeManager.SetPreset("Dark");var background=UI.OdysseyThemeManager.Palette.Panel;
            foreach(var component in new System.Drawing.Image[]{UI.OdysseyIconRegistry.GetFieldComponent("ComboBoxes","ComboBox_Enabled"),UI.OdysseyIconRegistry.GetStandardComponent("TextBoxes","TextBox_Enabled"),UI.OdysseyIconRegistry.GetChromeComponent("ToolbarButtons","ToolbarButton_Enabled")})
            {
                var pixels=(System.Drawing.Bitmap)component;
                Check(pixels.GetPixel(0,0).A==0,"component theme adaptation retains transparent canvas pixels");
                Check(pixels.GetPixel(128,128).ToArgb()==background.ToArgb(),"neutral component face follows the dark panel surface");
            }
            using(var toolbar=new UI.OdysseyToolBar())using(var item=new UI.OdysseyToolbarButton("Open"))
            using(var bitmap=new System.Drawing.Bitmap(48,48))using(var graphics=System.Drawing.Graphics.FromImage(bitmap))
            {
                toolbar.Items.Add(item);item.Image=UI.OdysseyIconRegistry.GetRibbon("open",32);var source=(System.Drawing.Bitmap)item.Image;
                graphics.Clear(background);toolbar.Renderer.DrawItemImage(new WF.ToolStripItemImageRenderEventArgs(graphics,item,item.Image,new System.Drawing.Rectangle(8,8,32,32)));
                int transparent=0,visible=0;
                for(int y=1;y<31;y++)for(int x=1;x<31;x++)
                {
                    if(source.GetPixel(x,y).A==0){transparent++;Check(bitmap.GetPixel(x+8,y+8).ToArgb()==background.ToArgb(),"transparent ribbon pixel preserves the dark underlying surface");}
                    else if(bitmap.GetPixel(x+8,y+8).ToArgb()!=background.ToArgb())visible++;
                }
                Check(transparent>30&&visible>30,"ribbon transparency test covers both empty canvas and visible artwork");
                bitmap.Save(Path.Combine(directory,"custom-transparent-ribbon-dark.png"));
            }
            using(var host=new WF.Form())using(var text=new UI.OdysseyTextBox())using(var rich=new UI.OdysseyRichTextBox())using(var list=new UI.OdysseyListBox())
            {
                host.ShowInTaskbar=false;host.StartPosition=WF.FormStartPosition.Manual;host.Location=new System.Drawing.Point(-30000,-30000);host.ClientSize=new System.Drawing.Size(700,180);
                text.SetBounds(10,10,220,28);text.Text="Editable selection";rich.SetBounds(240,10,220,120);rich.Text="Formatted rich text";rich.Select(0,9);rich.SelectionColor=System.Drawing.Color.Cyan;
                list.SetBounds(470,10,220,120);list.Items.AddRange(new object[]{"First","Second","Third"});list.SelectedIndex=1;
                host.Controls.AddRange(new WF.Control[]{text,rich,list});UI.OdysseyThemeManager.Apply(host);host.Show();WF.Application.DoEvents();string rtf=rich.Rtf;
                foreach(WF.Control control in new WF.Control[]{text,rich,list})
                {
                    for(int i=0;i<3;i++)
                    {
                        control.Focus();control.Width+=7;control.GetType().GetMethod("RecreateHandle",flags).Invoke(control,null);
                        using(var bitmap=new System.Drawing.Bitmap(control.Width,control.Height))control.DrawToBitmap(bitmap,new System.Drawing.Rectangle(System.Drawing.Point.Empty,control.Size));
                        Check(!((bool)control.GetType().GetField("paintingFrame_",flags).GetValue(control)),"nonclient paint releases its reentrancy guard: "+control.GetType().Name);
                        Check(IsWindowVisible(control.Handle),"owned nonclient painting retains the visible native input window");
                    }
                }
                Check(text.Text=="Editable selection"&&rich.Rtf==rtf&&list.SelectedIndex==1,"owned nonclient lifecycle preserves editing, formatting and selection");
            }
        }
        finally{UI.OdysseyThemeManager.SetPreset(previous);}
    }
    [System.Runtime.InteropServices.DllImport("user32.dll",EntryPoint="SendMessageW")]
    private static extern IntPtr ExplorerMessage(IntPtr window,int message,IntPtr parameter,IntPtr data);
    [System.Runtime.InteropServices.DllImport("user32.dll",EntryPoint="PostMessageW")]
    private static extern bool PostExplorerMessage(IntPtr window,int message,IntPtr parameter,IntPtr data);
    [System.Runtime.InteropServices.DllImport("user32.dll",EntryPoint="FindWindowExW",CharSet=System.Runtime.InteropServices.CharSet.Unicode)]
    private static extern IntPtr FindNativeChild(IntPtr parent,IntPtr after,string className,string title);
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern IntPtr ChildWindowFromPointEx(IntPtr parent,System.Drawing.Point point,uint flags);
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern bool ScreenToClient(IntPtr window,ref System.Drawing.Point point);
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern bool SetCursorPos(int x,int y);
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern IntPtr WindowFromPoint(System.Drawing.Point point);
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr window);
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr window,int command);
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern void mouse_event(uint flags,uint x,uint y,uint data,UIntPtr extra);
    private static IntPtr CompositeReceiver(WF.Control root,System.Drawing.Point screen)
    {
        IntPtr current=root.Handle;
        for(int depth=0;depth<30;depth++)
        {
            var point=screen;ScreenToClient(current,ref point);var child=ChildWindowFromPointEx(current,point,3);
            if(child==IntPtr.Zero||child==current)return current;current=child;
        }
        throw new InvalidOperationException("Native composite hit routing exceeded 30 levels.");
    }
    private static void SidebarExplorer(string directory)
    {
        string previous=UI.OdysseyThemeManager.Preset;
        try
        {
            using(var host=new WF.Form())using(var tree=new UI.OdysseySidebarTreeView())
            {
                host.ShowInTaskbar=false;host.StartPosition=WF.FormStartPosition.Manual;host.Location=new System.Drawing.Point(-30000,-30000);host.ClientSize=new System.Drawing.Size(280,600);host.Controls.Add(tree);
                var root=tree.Nodes.Add("Example project");var script=root.Nodes.Add("Script");script.Nodes.Add("Screenplay.docx");
                var audio=root.Nodes.Add("Audio");var clip=audio.Nodes.Add("Dialogue take");clip.Tag="recording-1";
                root.Nodes.Add("Matched dialogue");root.Nodes.Add("Animation Assets");root.Nodes.Add("Characters");root.Nodes.Add("Reference Videos");
                root.Nodes.Add("Exported Assets").Nodes.Add("Dialogue take / curves with a long filename.csv");tree.ExpandAll();tree.SelectedNode=clip;host.Show();WF.Application.DoEvents();
                Check(!tree.ShowLines&&tree.FullRowSelect&&tree.ItemHeight==24,"explorer uses sidebar spacing and omits connector lines");
                Check(clip.Bounds.X>audio.Bounds.X&&audio.Bounds.X>root.Bounds.X,"tree hierarchy retains indentation");
                foreach(string theme in new[]{"Light","Dark"})
                {
                    UI.OdysseyThemeManager.SetPreset(theme);UI.OdysseyThemeManager.Apply(host);WF.Application.DoEvents();
                    using(var bitmap=new System.Drawing.Bitmap(tree.Width,tree.Height))
                    {
                        tree.DrawToBitmap(bitmap,tree.ClientRectangle);int y=clip.Bounds.Y+tree.ItemHeight-5;
                        Check(bitmap.GetPixel(3,y).G>bitmap.GetPixel(3,y).R+60,"selection has supplied green sidebar edge: "+theme);
                        Check(bitmap.GetPixel(tree.ClientSize.Width-5,y).ToArgb()==System.Drawing.Color.FromArgb(13,48,78).ToArgb(),"selection spans the entire row: "+theme);
                        bitmap.Save(Path.Combine(directory,"project-explorer-"+theme+".png"));
                    }
                }
                int arrowX=audio.Bounds.X-tree.Indent/2,arrowY=audio.Bounds.Y+tree.ItemHeight/2;
                Check((tree.HitTest(arrowX,arrowY).Location&WF.TreeViewHitTestLocations.PlusMinus)!=0,"painted disclosure arrow matches native click target");
                // Queue both halves before pumping: native tree drag detection may
                // run a nested message loop while handling the button-down message.
                Action<int,int> click=delegate(int x,int y){var point=new IntPtr((y<<16)|(x&65535));if(!PostExplorerMessage(tree.Handle,0x201,new IntPtr(1),point)||!PostExplorerMessage(tree.Handle,0x202,IntPtr.Zero,point))throw new InvalidOperationException("Could not queue explorer click.");WF.Application.DoEvents();};
                click(arrowX,arrowY);Check(!audio.IsExpanded,"disclosure click collapses a group");
                click(arrowX,arrowY);Check(audio.IsExpanded,"disclosure click expands a group");
                click(tree.ClientSize.Width-8,clip.Bounds.Y+tree.ItemHeight/2);
                Check(tree.SelectedNode==clip&&(string)tree.SelectedNode.Tag=="recording-1","row whitespace selects the original tagged asset");
                tree.SelectedNode=audio;tree.Focus();ExplorerMessage(tree.Handle,0x100,new IntPtr((int)WF.Keys.Left),IntPtr.Zero);Check(!audio.IsExpanded,"keyboard Left collapses groups");
                ExplorerMessage(tree.Handle,0x100,new IntPtr((int)WF.Keys.Right),IntPtr.Zero);Check(audio.IsExpanded,"keyboard Right expands groups");
                host.ClientSize=new System.Drawing.Size(180,350);tree.SelectedNode=clip;WF.Application.DoEvents();
                using(var bitmap=new System.Drawing.Bitmap(tree.Width,tree.Height)){tree.DrawToBitmap(bitmap,tree.ClientRectangle);bitmap.Save(Path.Combine(directory,"project-explorer-narrow.png"));}
                Check(tree.SelectedNode==clip,"narrow explorer preserves asset selection");
            }
        }
        finally{UI.OdysseyThemeManager.SetPreset(previous);}
    }
    private static void AnimationCompositeLayout(string directory)
    {
        var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
        using(var form=new OdysseyLipSync.Forms.MainForm())
        {
            form.GetType().GetField("verificationMode_",flags).SetValue(form,true);
            form.ShowInTaskbar=false;form.StartPosition=WF.FormStartPosition.Manual;form.Location=new System.Drawing.Point(-30000,-30000);form.Show();
            ((WF.Timer)Field(form,"timer_")).Stop();
            var workflow=(OdysseyLipSync.Controls.ProductionWorkflowControl)Field(form,"production_");workflow.ShowAnimation();
            var tabs=(UI.OdysseyTabControl)Field(workflow,"animationModes_");
            var graph=(OdysseyLipSync.Controls.AnimationGraphControl)Field(workflow,"graph_");
            var dock=(UI.OdysseyDockManager)Field(workflow,"dock_");
            var upper=(WF.ScrollableControl)Field(dock,"upperViewport_");
            var upperHost=UI.OdysseyScrollHost.Find(upper);
            foreach(int width in new[]{1024,1366,1680})
            {
                form.Size=new System.Drawing.Size(width,950);tabs.SelectedIndex=1;form.PerformLayout();WF.Application.DoEvents();
                Check(dock.Right<=dock.Parent.ClientSize.Width&&tabs.Width<=form.ClientSize.Width,"actual workspace and Animation tabs fit the window at "+width);
                Check(upperHost!=null&&upperHost.Parent.ClientRectangle.Contains(upperHost.Bounds),"upper workspace scroll host remains inside its panel at "+width);
                if(upper.ClientSize.Width<upper.AutoScrollMinSize.Width)
                {
                    Check(!upperHost.HorizontalBar.Visible&&!upperHost.VerticalBar.Enabled&&upperHost.HorizontalBar.ReachableMaximum>upperHost.HorizontalBar.Minimum,"narrow workspace retains native horizontal navigation without a visible track");
                    ExplorerMessage(upper.Handle,0x114,new IntPtr(7),IntPtr.Zero);WF.Application.DoEvents();
                    Check(upper.AutoScrollPosition.X<0,"native horizontal scrollbar reaches the clipped workspace controls");
                    ExplorerMessage(upper.Handle,0x114,new IntPtr(6),IntPtr.Zero);WF.Application.DoEvents();
                    Check(upper.AutoScrollPosition.X==0,"native horizontal scrollbar returns to the workspace start");
                }
                else Check(!!upperHost.HorizontalBar.Visible&&!upperHost.VerticalBar.Enabled&&upperHost.HorizontalBar.ReachableMaximum>upperHost.HorizontalBar.Minimum&&upper.AutoScrollPosition.X==0,"wide workspace disables scrolling and resets its origin");
                var main=(WF.ToolStrip)Field(graph,"mainBar_");var values=(WF.ToolStrip)Field(graph,"valuesBar_");
                var headerWidth=tabs.GetType().GetMethod("HeaderWidth",flags);int totalHeaderWidth=0;for(int index=0;index<tabs.TabCount;index++)totalHeaderWidth+=(int)headerWidth.Invoke(tabs,new object[]{index});
                Check(main.Bottom<=values.Top&&!main.Bounds.IntersectsWith(values.Bounds),"actual Animation editor toolbar rows do not overlap at "+width);
                var graphMetrics=UI.OdysseyControlSettings.Current;
                Check(main.Top==UI.OdysseyThemeManager.Scale(graph,graphMetrics.CommandPadding)&&values.Top-main.Bottom==UI.OdysseyThemeManager.Scale(graph,graphMetrics.ContentInset),"Animation toolbars follow configured inset and row separation; main="+main.Bounds+", values="+values.Bounds+", graphPadding="+graph.Padding+", DPI="+graph.DeviceDpi);
                int commandMinimum=UI.OdysseyThemeManager.Scale(graph,graphMetrics.CommandRowHeight);
                Check(main.Height==Math.Max(commandMinimum,main.GetPreferredSize(new System.Drawing.Size(graph.ClientSize.Width,0)).Height)&&values.Height==Math.Max(commandMinimum,values.GetPreferredSize(new System.Drawing.Size(values.Width,0)).Height),"Animation toolbar rows follow configured minimum and measured field height");
                Check(graph.ClientRectangle.Contains(values.Bounds),"actual Animation value toolbar stays inside the graph at "+width);
                Check(values.Height>=values.GetPreferredSize(new System.Drawing.Size(values.Width,0)).Height,"actual value toolbar accommodates its native text fields at "+width);
                int plotTop=(int)graph.GetType().GetMethod("PlotTop",flags).Invoke(graph,null);
                Check(plotTop*graph.DeviceDpi/96.0>=values.Bottom+graph.Font.Height,"graph labels and plot remain below both toolbar rows at "+width);
                foreach(WF.ToolStripItem item in values.Items)
                {
                    if(!item.Available||item.Placement!=WF.ToolStripItemPlacement.Main)continue;
                    var center=new System.Drawing.Point(item.Bounds.Left+item.Bounds.Width/2,item.Bounds.Top+item.Bounds.Height/2);
                    Check(values.ClientRectangle.Contains(item.Bounds)&&Object.ReferenceEquals(values.GetItemAt(center),item),"actual value toolbar retains visible item hit area: "+item.Text);
                }
                for(int target=0;target<tabs.TabCount;target++)
                {
                    tabs.SelectedIndex=target==1?0:1;WF.Application.DoEvents();var hit=tabs.GetHeaderHitBounds(target);
                    Check(hit.Width>2&&hit.Height>2,"actual Animation header is visible: "+tabs.TabPages[target].Text);
                    foreach(int edge in new[]{0,1})
                    {
                        tabs.SelectedIndex=target==1?0:1;WF.Application.DoEvents();
                        hit=tabs.GetHeaderHitBounds(target);var point=new System.Drawing.Point(edge==0?hit.Left+1:hit.Right-1,hit.Top+hit.Height/2);
                        var screen=tabs.PointToScreen(point);var receiver=CompositeReceiver(form,screen);
                        var nativeHit=ExplorerMessage(tabs.Handle,0x84,IntPtr.Zero,new IntPtr((screen.Y<<16)|(screen.X&65535)));
                        Check(nativeHit.ToInt64()==1,"Windows nonclient hit testing accepts the painted Animation header edge: "+tabs.TabPages[target].Text);
                        Check(receiver==tabs.Handle,"native routing through the actual MainForm reaches the Animation header edge: "+tabs.TabPages[target].Text);
                        var client=screen;ScreenToClient(receiver,ref client);var click=new IntPtr((client.Y<<16)|(client.X&65535));ExplorerMessage(receiver,0x201,new IntPtr(1),click);ExplorerMessage(receiver,0x202,IntPtr.Zero,click);WF.Application.DoEvents();
                        Check(tabs.SelectedIndex==target&&tabs.SelectedTab.Bounds==tabs.DisplayRectangle,"actual Animation header edge selects its page: "+tabs.TabPages[target].Text);
                        if(totalHeaderWidth<=tabs.ClientSize.Width)Check(!tabs.GetHeaderHitBounds(0).IsEmpty,"selecting a fitting Animation header does not create unnecessary overflow");
                        else Check(tabs.GetHeaderHitBounds(target).Width==(int)headerWidth.Invoke(tabs,new object[]{target}),"a selected Animation header stays fully visible when the narrower dock shell requires overflow");
                    }
                }
                tabs.SelectedIndex=6;WF.Application.DoEvents();
                var timeline=tabs.SelectedTab.Controls[0];var timelinePoint=new System.Drawing.Point(timeline.Width/4,timeline.Height/2);
                var timelineScreen=timeline.PointToScreen(timelinePoint);var timelineReceiver=CompositeReceiver(form,timelineScreen);
                Check(timelineReceiver==timeline.Handle,"native MainForm hit routing reaches the actual Timeline canvas");
                var timelineClient=timelineScreen;ScreenToClient(timelineReceiver,ref timelineClient);
                var timelineClick=new IntPtr((timelineClient.Y<<16)|(timelineClient.X&65535));ExplorerMessage(timelineReceiver,0x201,new IntPtr(1),timelineClick);ExplorerMessage(timelineReceiver,0x202,IntPtr.Zero,timelineClick);
                var session=(OdysseyLipSync.Application.DocumentSession)Field(form,"session_");
                Near(session.Position,session.Duration*timelinePoint.X/timeline.Width,.001,"actual Timeline mouse input seeks the shared document session");
                Check(!timeline.Capture,"actual Timeline releases mouse capture after scrubbing");
                tabs.SelectedIndex=7;WF.Application.DoEvents();
                var feedback=tabs.SelectedTab.Controls[0];var returned=(UI.OdysseyTabControl)Field(feedback,"views_");returned.SelectedIndex=0;WF.Application.DoEvents();
                var capturedHit=returned.GetHeaderHitBounds(1);var capturedPoint=new System.Drawing.Point(capturedHit.Right-1,capturedHit.Top+capturedHit.Height/2);
                var capturedScreen=returned.PointToScreen(capturedPoint);var capturedReceiver=CompositeReceiver(form,capturedScreen);
                Check(capturedReceiver==returned.Handle,"actual Unreal return content exposes its nested Captured take header");
                var capturedClient=capturedScreen;ScreenToClient(capturedReceiver,ref capturedClient);var capturedClick=new IntPtr((capturedClient.Y<<16)|(capturedClient.X&65535));
                ExplorerMessage(capturedReceiver,0x201,new IntPtr(1),capturedClick);ExplorerMessage(capturedReceiver,0x202,IntPtr.Zero,capturedClick);WF.Application.DoEvents();
                Check(returned.SelectedIndex==1&&returned.SelectedTab.Controls[0].Visible,"actual Unreal return nested header opens its captured-animation editor");
                tabs.SelectedIndex=1;WF.Application.DoEvents();
                using(var capture=new System.Drawing.Bitmap(graph.Width,graph.Height)){graph.DrawToBitmap(capture,graph.ClientRectangle);capture.Save(Path.Combine(directory,"animation-composite-"+width+".png"));}
            }
        }
    }
    private static void PhysicalAnimationTabs()
    {
        var cursor=WF.Cursor.Position;var foreground=GetForegroundWindow();
        var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
        Action pump=delegate{var timer=System.Diagnostics.Stopwatch.StartNew();do{WF.Application.DoEvents();Thread.Sleep(2);}while(timer.ElapsedMilliseconds<80);};
        try
        {
            using(var form=new OdysseyLipSync.Forms.MainForm())
            {
                form.GetType().GetField("verificationMode_",flags).SetValue(form,true);
                var workflow=(OdysseyLipSync.Controls.ProductionWorkflowControl)Field(form,"production_");
                ((UI.OdysseyDockManager)Field(workflow,"dock_")).PersistenceEnabled=false;
                form.StartPosition=WF.FormStartPosition.Manual;form.Location=WF.Screen.PrimaryScreen.WorkingArea.Location;
                form.Size=new System.Drawing.Size(Math.Min(1366,WF.Screen.PrimaryScreen.WorkingArea.Width),Math.Min(900,WF.Screen.PrimaryScreen.WorkingArea.Height));
                form.Show();ShowWindow(form.Handle,5);form.TopMost=true;workflow.ShowAnimation();form.Activate();SetForegroundWindow(form.Handle);pump();
                ((WF.Timer)Field(form,"timer_")).Stop();
                var tabs=(UI.OdysseyTabControl)Field(workflow,"animationModes_");
                for(int target=0;target<tabs.TabCount;target++)
                {
                    tabs.SelectedIndex=target==1?0:1;pump();
                    var bounds=tabs.GetHeaderHitBounds(target);Check(bounds.Width>4,"physical tab test has a visible header: "+tabs.TabPages[target].Text);
                    foreach(int x in new[]{bounds.Left+2,bounds.Left+bounds.Width/2,bounds.Right-3})
                    {
                        tabs.SelectedIndex=target==1?0:1;pump();
                        var screen=tabs.PointToScreen(new System.Drawing.Point(x,bounds.Top+bounds.Height/2));
                        Check(SetCursorPos(screen.X,screen.Y),"physical cursor moves to the visible Animation header");pump();
                        Check(WindowFromPoint(screen)==tabs.Handle,"Windows targets the actual Animation tab under the physical cursor: "+tabs.TabPages[target].Text);
                        Check((int)Field(tabs,"hotTab_")==target,"physical pointer movement hovers the visible Animation header: "+tabs.TabPages[target].Text);
                        mouse_event(2,0,0,0,UIntPtr.Zero);mouse_event(4,0,0,0,UIntPtr.Zero);pump();
                        Check(tabs.SelectedIndex==target&&!tabs.Capture,"physical mouse click selects and releases the Animation header: "+tabs.TabPages[target].Text);
                    }
                }
                form.Close();
            }
        }
        finally{SetCursorPos(cursor.X,cursor.Y);if(foreground!=IntPtr.Zero)SetForegroundWindow(foreground);}
    }
    private static void DopeTrackAlignment()
    {
        var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
        using(var session=new OdysseyLipSync.Application.DocumentSession())using(var host=new WF.Form())using(var graph=new OdysseyLipSync.Controls.AnimationGraphControl(session))
        {
            session.AddLine();var animation=new FacialAnimation{Duration=2,DialogueId=session.SelectedLine.Id};
            for(int i=0;i<100;i++){var curve=new FacialCurve{Channel="CTRL_expressions_track"+i};curve.Keys.Add(new FacialKey{Time=.5,Value=.5});animation.Curves.Add(curve);}session.SelectedLine.Animation=animation;session.Notify();
            host.ShowInTaskbar=false;host.StartPosition=WF.FormStartPosition.Manual;host.Location=new System.Drawing.Point(-30000,-30000);host.ClientSize=new System.Drawing.Size(1000,480);host.Controls.Add(graph);graph.UseWorkspaceTabs();graph.SetView(true,false,"");host.Show();WF.Application.DoEvents();
            var list=(WF.ListBox)Field(graph,"channels_");var scroll=UI.OdysseyScrollHost.Find(list);var keyPoint=graph.GetType().GetMethod("TrackKeyPoint",flags);var hit=graph.GetType().GetMethod("DopeTrackAt",flags);
            foreach(int height in new[]{300,480,620})foreach(int target in new[]{0,40,90})
            {
                host.ClientSize=new System.Drawing.Size(1000,height);graph.PerformLayout();list.TopIndex=target;scroll.SyncFromContent();WF.Application.DoEvents();
                for(int row=list.TopIndex;row<Math.Min(list.Items.Count,list.TopIndex+3);row++)
                {
                    var bounds=list.GetItemRectangle(row);var label=graph.PointToClient(list.PointToScreen(new System.Drawing.Point(bounds.Left,bounds.Top+bounds.Height/2)));
                    var key=(System.Drawing.PointF)keyPoint.Invoke(graph,new object[]{row,animation.Curves[row].Keys[0]});
                    Near(label.Y,key.Y*graph.DeviceDpi/96.0,1,"Dope row label and key remain aligned after resize and native scrolling");
                    Check((int)hit.Invoke(graph,new object[]{(int)key.Y})==row,"Dope key row hit test selects the row shown beside it");
                }
            }
        }
    }
    private static void LiveCurveDragPreview()
    {
        var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
        using(var session=new OdysseyLipSync.Application.DocumentSession())
        {
            session.AddLine();var animation=new FacialAnimation{Duration=2,DialogueId=session.SelectedLine.Id};
            var curve=new FacialCurve{Channel="jawOpen"};curve.Keys.Add(new FacialKey{Time=.5,Value=.25});curve.Keys.Add(new FacialKey{Time=1.5,Value=.75});animation.Curves.Add(curve);session.SelectedLine.Animation=animation;session.Notify();session.Seek(.5);
            using(var host=new WF.Form())using(var graph=new OdysseyLipSync.Controls.AnimationGraphControl(session))
            {
                host.ShowInTaskbar=false;host.StartPosition=WF.FormStartPosition.Manual;host.Location=new System.Drawing.Point(-30000,-30000);host.ClientSize=new System.Drawing.Size(1000,500);host.Controls.Add(graph);host.Show();WF.Application.DoEvents();graph.Focus();
                var initial=session.CapturePreview();int updates=0;OdysseyLipSync.Application.PreviewSample during=null;
                session.PreviewChanged+=delegate{updates++;during=session.CapturePreview();};
                int undoBefore=((System.Collections.ICollection)Field(session,"undo_")).Count;
                var point=(System.Drawing.PointF)graph.GetType().GetMethod("KeyPoint",flags).Invoke(graph,new object[]{curve.Keys[0]});
                int x=(int)Math.Round(point.X*graph.DeviceDpi/96.0),y=(int)Math.Round(point.Y*graph.DeviceDpi/96.0),step=UI.OdysseyThemeManager.Scale(graph,20);
                ExplorerMessage(graph.Handle,0x201,new IntPtr(1),new IntPtr((y<<16)|(x&65535)));
                ExplorerMessage(graph.Handle,0x200,new IntPtr(1),new IntPtr(((y-step)<<16)|(x&65535)));
                Check(graph.Capture&&(bool)Field(graph,"dragging_"),"curve drag remains active while its preview is published");
                Check(updates>0&&during!=null&&during.Animation.Curves[0].Keys[0].Value>.25,"curve drag publishes changed preview values before mouse release");
                double first=during.Animation.Curves[0].Keys[0].Value;
                ExplorerMessage(graph.Handle,0x200,new IntPtr(1),new IntPtr(((y-2*step)<<16)|(x&65535)));
                Check(updates>=2&&during.Animation.Curves[0].Keys[0].Value>first,"continued mouse drag publishes the newest curve preview");
                Near(initial.Animation.Curves[0].Keys[0].Value,.25,0,"published preview snapshots stay immutable during curve editing");
                Near(during.Evaluate()["CTRL_expressions_jawOpen"],curve.Keys[0].Value,1e-6,"active drag preview evaluates the current edited facial channel");
                Check(((System.Collections.ICollection)Field(session,"undo_")).Count==undoBefore,"preview refresh does not commit intermediate drag history");
                ExplorerMessage(graph.Handle,0x202,IntPtr.Zero,new IntPtr(((y-2*step)<<16)|(x&65535)));
                Check(!graph.Capture&&((System.Collections.ICollection)Field(session,"undo_")).Count==undoBefore+1,"mouse release commits exactly one curve edit transaction");
                session.Undo();Near(session.Animation.Curves[0].Keys[0].Value,.25,0,"single undo restores the entire live curve gesture");
            }
        }
    }
    private static void AnimationPlotPresentation(string directory)
    {
        string previous=UI.OdysseyThemeManager.Preset;
        var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
        try
        {
            foreach(string theme in new[]{"Light","Dark"})
            {
                UI.OdysseyThemeManager.SetPreset(theme);
                var background=System.Drawing.ColorTranslator.FromHtml(theme=="Dark"?"#082437":"#F7FAFC");
                var grid=System.Drawing.ColorTranslator.FromHtml(theme=="Dark"?"#29465B":"#CCD9E3");
                var primary=System.Drawing.ColorTranslator.FromHtml(theme=="Dark"?"#40BFEF":"#00658C");
                using(var session=new OdysseyLipSync.Application.DocumentSession())
                using(var graph=new OdysseyLipSync.Controls.AnimationGraphControl(session))
                {
                    graph.Size=new System.Drawing.Size(1000,500);graph.PerformLayout();
                    using(var bitmap=new System.Drawing.Bitmap(1000,500))using(var graphics=System.Drawing.Graphics.FromImage(bitmap))
                    {
                        graph.GetType().GetMethod("DrawPlot",flags).Invoke(graph,new object[]{graphics});
                        Check(bitmap.GetPixel(900,400).ToArgb()==background.ToArgb(),"empty animation plot uses the specified viewport background in "+theme);
                    }
                    var track=graph.GetType().GetMethod("TrackColor",flags);
                    Check(((System.Drawing.Color)track.Invoke(graph,new object[]{0})).ToArgb()==primary.ToArgb(),"primary animation track retains theme contrast in "+theme);
                    if(theme=="Dark")
                    {
                        Check(((System.Drawing.Color)track.Invoke(graph,new object[]{1})).ToArgb()==System.Drawing.ColorTranslator.FromHtml("#32D583").ToArgb(),"secondary animation track matches the reference green");
                        Check(((System.Drawing.Color)track.Invoke(graph,new object[]{2})).ToArgb()==System.Drawing.ColorTranslator.FromHtml("#D88CDE").ToArgb(),"tertiary animation track matches the reference purple");
                    }
                    foreach(FacialInterpolation interpolation in Enum.GetValues(typeof(FacialInterpolation)))
                    using(var plain=new System.Drawing.Bitmap(25,25))using(var selected=new System.Drawing.Bitmap(25,25))
                    using(var plainGraphics=System.Drawing.Graphics.FromImage(plain))using(var selectedGraphics=System.Drawing.Graphics.FromImage(selected))
                    using(var brush=new System.Drawing.SolidBrush(primary))
                    {
                        plainGraphics.Clear(background);selectedGraphics.Clear(background);var key=new FacialKey{Interpolation=interpolation};
                        var draw=graph.GetType().GetMethod("DrawKey",flags);var point=new System.Drawing.PointF(12,12);
                        draw.Invoke(graph,new object[]{plainGraphics,key,point,false,brush});draw.Invoke(graph,new object[]{selectedGraphics,key,point,true,brush});
                        int markerPixels=0;
                        for(int y=9;y<=15;y++)for(int x=9;x<=15;x++){Check(plain.GetPixel(x,y).ToArgb()==selected.GetPixel(x,y).ToArgb(),"selection preserves the original key shape in "+theme);if(selected.GetPixel(x,y).ToArgb()==primary.ToArgb())markerPixels++;}
                        Check(markerPixels>0,"selected "+interpolation+" key retains its colored marker in "+theme);
                        Check(selected.GetPixel(12,5).ToArgb()!=background.ToArgb()&&plain.GetPixel(12,5).ToArgb()==background.ToArgb(),"selected key adds its ring outside the original marker in "+theme);
                    }
                    var audio=new PcmAudio(8000,1,new float[8000]);session.SetAudio(audio);session.CacheWaveform(audio,new[]{.6f,.6f,.6f,.6f});
                    using(var timeline=new OdysseyLipSync.Controls.TimelineControl(session,"Waveform",true))
                    using(var bitmap=new System.Drawing.Bitmap(600,120))using(var graphics=System.Drawing.Graphics.FromImage(bitmap))
                    {
                        timeline.Size=bitmap.Size;timeline.GetType().GetMethod("DrawPlot",flags).Invoke(timeline,new object[]{graphics});
                        int top=(int)timeline.GetType().GetMethod("PlotTop",flags).Invoke(timeline,null),middle=top+(120-top)/2;
                        Check(bitmap.GetPixel(30,middle).ToArgb()==System.Drawing.ColorTranslator.FromHtml("#527F9F").ToArgb(),"waveform bar uses the reference waveform color in "+theme);
                        Check(bitmap.GetPixel(31,middle).ToArgb()==background.ToArgb()&&bitmap.GetPixel(32,middle).ToArgb()==background.ToArgb(),"waveform bars remain thin and visibly separated in "+theme);
                        Check(bitmap.GetPixel(60,top+1).ToArgb()==grid.ToArgb(),"waveform grid uses the viewport grid color in "+theme);
                        bitmap.Save(Path.Combine(directory,"animation-waveform-"+theme+".png"));
                    }
                }
            }
        }
        finally{UI.OdysseyThemeManager.SetPreset(previous);}
    }
    private static void TreeCheckboxLifecycle()
    {
        string previous=UI.OdysseyThemeManager.Preset;
        var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
        var draw=typeof(UI.OdysseyTreeView).GetMethod("OnDrawNode",flags);
        try
        {
            foreach(string theme in new[]{"Light","Dark"})
            {
                UI.OdysseyThemeManager.SetPreset(theme);
                using(var host=new WF.Form())using(var tree=new UI.OdysseyTreeView())
                {
                    host.ShowInTaskbar=false;host.StartPosition=WF.FormStartPosition.Manual;host.Location=new System.Drawing.Point(-30000,-30000);host.ClientSize=new System.Drawing.Size(300,240);
                    tree.CheckBoxes=true;
                    for(int index=0;index<100;index++)tree.Nodes.Add(new WF.TreeNode("Checked before parenting "+index){Checked=index%2==0});
                    host.Controls.Add(tree);host.Show();WF.Application.DoEvents();var node=tree.Nodes[0];tree.SelectedNode=node;
                    Check(node.Checked&&tree.StateImageList.Images.Count==2,"checked tree nodes initialize safely before parenting: "+theme+", checked="+node.Checked+", images="+(tree.StateImageList==null?-1:tree.StateImageList.Images.Count)+", handle="+tree.IsHandleCreated);
                    int size=tree.StateImageList.ImageSize.Width;
                    using(var expected=new System.Drawing.Bitmap(size,size))
                    {
                        for(int count=2;count>=0;count--)
                        {
                            if(count<2)
                            {
                                tree.StateImageList.Images.Clear();
                                if(count==1)using(var blank=new System.Drawing.Bitmap(size,size))tree.StateImageList.Images.Add(blank);
                                Check(tree.StateImageList.Images.Count==count,"checkbox lifecycle reproduces a partially rebuilt native state list");
                            }
                            using(var bitmap=new System.Drawing.Bitmap(tree.ClientSize.Width,tree.ClientSize.Height))using(var graphics=System.Drawing.Graphics.FromImage(bitmap))
                            {
                                graphics.Clear(tree.BackColor);
                                draw.Invoke(tree,new object[]{new WF.DrawTreeNodeEventArgs(graphics,node,new System.Drawing.Rectangle(0,node.Bounds.Y,tree.ClientSize.Width,tree.ItemHeight),WF.TreeNodeStates.Checked)});
                                int left=node.Bounds.X-size,top=node.Bounds.Y+(tree.ItemHeight-size)/2,visible=0;bool matches=true;
                                for(int y=0;y<size;y++)for(int x=0;x<size;x++)
                                {
                                    var color=bitmap.GetPixel(left+x,top+y);
                                    if(count==2)expected.SetPixel(x,y,color);
                                    else if(color.ToArgb()!=expected.GetPixel(x,y).ToArgb())matches=false;
                                    if(color.ToArgb()!=tree.BackColor.ToArgb())visible++;
                                }
                                if(count<2)Check(matches,"owned checked artwork is independent of transient state image entries: "+theme);
                                Check(visible>size,"transient state image lists retain visible checkbox artwork: "+theme);
                            }
                        }
                    }
                    bool selectedBeforeRecreation=tree.SelectedNode==node,createdBeforeRecreation=tree.IsHandleCreated;int recreated=0;
                    tree.HandleCreated+=delegate{recreated++;};
                    tree.GetType().GetMethod("RecreateHandle",flags).Invoke(tree,null);WF.Application.DoEvents();
                    var ownedImages=(WF.ImageList)tree.GetType().GetField("checkImages_",flags).GetValue(tree);
                    Check(node.Checked&&tree.SelectedNode==node&&tree.StateImageList.Images.Count==2,"checked tree recreation restores native state geometry without losing selection: "+theme+", checked="+node.Checked+", selected before="+selectedBeforeRecreation+", selected after="+(tree.SelectedNode==node)+", images="+tree.StateImageList.Images.Count+", owned="+ownedImages.Images.Count+", same="+ReferenceEquals(ownedImages,tree.StateImageList)+", created before="+createdBeforeRecreation+", after="+tree.IsHandleCreated+", recreated="+recreated);
                    var point=new System.Drawing.Point(node.Bounds.X-tree.StateImageList.ImageSize.Width/2,node.Bounds.Y+tree.ItemHeight/2);
                    Check((tree.HitTest(point).Location&WF.TreeViewHitTestLocations.StateImage)!=0,"owned checkbox painting retains the native checkbox hit area after recreation");
                    int changes=0;tree.AfterCheck+=delegate{changes++;};var coordinates=new IntPtr((point.Y<<16)|(point.X&65535));
                    ExplorerMessage(tree.Handle,0x201,new IntPtr(1),coordinates);ExplorerMessage(tree.Handle,0x202,IntPtr.Zero,coordinates);WF.Application.DoEvents();
                    Check(!node.Checked&&changes==1,"native checkbox hit toggles the checked node once after state image recreation");
                }
            }
        }
        finally{UI.OdysseyThemeManager.SetPreset(previous);}
    }
    private static void ThemePresentation(string directory)
    {
        string previous=OdysseyLipSync.UI.OdysseyThemeManager.Preset;
        var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
        try
        {
            OdysseyLipSync.UI.OdysseyThemeManager.SetPreset("Light");
            var palette=OdysseyLipSync.UI.OdysseyThemeManager.Palette;
            string[] tokens={"Navy:0D304E","BrandWhite:FCFCFC","LipSyncGreen:16B85C","Background:F0F3F5","Panel:FCFCFC","Secondary:F5F7F9","Header:E8EDF1","Status:E8EDF1","Border:B8C4CE","Separator:D0D9E0","Text:182B3A","SecondaryText:526575","Muted:788B99","Accent:0D304E","ActiveText:FCFCFC","Icon:0D304E","Selected:D5E5EF","Hover:DCE7EF","Pressed:C4D7E5","Disabled:EDF0F2","DisabledText:98A5AF","Focus:07506A","Viewport:082437","ViewportGrid:29465B","Wireframe:8CA5B8","ViewportText:DCE7EF","Geometry:40BFEF","Playhead:E5B95C","Waveform:527F9F","Success:087A58","Warning:B7791F","Error:C03939"};
            foreach(string token in tokens)
            {
                string[] parts=token.Split(':');var actual=(System.Drawing.Color)palette.GetType().GetField(parts[0]).GetValue(palette);
                Check(actual.ToArgb()==System.Drawing.ColorTranslator.FromHtml("#"+parts[1]).ToArgb(),"specified colour token "+parts[0]);
            }
            Check(palette.Tracks[0]==palette.Geometry&&palette.Tracks[1].ToArgb()==System.Drawing.ColorTranslator.FromHtml("#32D583").ToArgb()&&palette.Tracks[2].ToArgb()==System.Drawing.ColorTranslator.FromHtml("#D88CDE").ToArgb(),"animation channel colours remain distinct from status colours");
            using(var host=new System.Windows.Forms.Form())using(var button=new OdysseyLipSync.UI.OdysseyButton())
            using(var sheet=new System.Drawing.Bitmap(1000,95))using(var graphics=System.Drawing.Graphics.FromImage(sheet))
            {
                host.ShowInTaskbar=false;host.StartPosition=System.Windows.Forms.FormStartPosition.Manual;host.Location=new System.Drawing.Point(-30000,-30000);
                button.Size=new System.Drawing.Size(110,32);button.Text="Action";host.Controls.Add(button);OdysseyLipSync.UI.OdysseyThemeManager.Apply(host);host.Show();
                var bounds=button.Bounds;var font=button.Font;int sample=0;
                graphics.Clear(palette.Panel);
                Action<string,System.Drawing.Color> capture=delegate(string name,System.Drawing.Color expected)
                {
                    using(var bitmap=new System.Drawing.Bitmap(button.Width,button.Height))
                    {
                        button.DrawToBitmap(bitmap,button.ClientRectangle);
                        Check(bitmap.GetPixel(5,button.Height-6).ToArgb()==expected.ToArgb(),"button paints "+name+" surface");
                        graphics.DrawImageUnscaled(bitmap,sample*124+5,34);
                        System.Windows.Forms.TextRenderer.DrawText(graphics,name,button.Font,new System.Drawing.Rectangle(sample*124+5,7,120,24),palette.Text);
                        sample++;
                    }
                    Check(button.Bounds==bounds&&object.ReferenceEquals(button.Font,font),"colour state preserves button geometry and font: "+name);
                };
                capture("Default",palette.BrandWhite);
                button.GetType().GetMethod("OnMouseEnter",flags).Invoke(button,new object[]{EventArgs.Empty});capture("Hover",palette.Focus);
                button.GetType().GetMethod("OnMouseDown",flags).Invoke(button,new object[]{new System.Windows.Forms.MouseEventArgs(System.Windows.Forms.MouseButtons.Left,1,12,12,0)});capture("Pressed",palette.Navy);
                button.GetType().GetMethod("OnMouseUp",flags).Invoke(button,new object[]{new System.Windows.Forms.MouseEventArgs(System.Windows.Forms.MouseButtons.Left,1,12,12,0)});
                button.GetType().GetMethod("OnMouseLeave",flags).Invoke(button,new object[]{EventArgs.Empty});button.Primary=true;capture("Active",palette.Accent);
                button.Enabled=false;capture("Disabled",System.Drawing.Color.FromArgb(245,247,248));button.Enabled=true;button.Primary=false;
                button.BackColor=palette.Success;capture("AutoKey",palette.Success);
                button.BackColor=palette.Error;capture("Recording",palette.Error);
                button.BackColor=palette.Secondary;button.Focus();capture("Focus",palette.BrandWhite);
                using(var bitmap=new System.Drawing.Bitmap(button.Width,button.Height)){button.DrawToBitmap(bitmap,button.ClientRectangle);Check(bitmap.GetPixel(1,button.Height/2).G>bitmap.GetPixel(1,button.Height/2).R+60,"focused button border uses supplied green");}
                sheet.Save(Path.Combine(directory,"theme-button-states.png"));
            }
            using(var tabs=new OdysseyLipSync.UI.OdysseyTabControl())using(var host=new System.Windows.Forms.Form())
            {
                host.ShowInTaskbar=false;host.StartPosition=System.Windows.Forms.FormStartPosition.Manual;host.Location=new System.Drawing.Point(-30000,-30000);
                host.ClientSize=new System.Drawing.Size(450,100);host.Controls.Add(tabs);tabs.TabPages.Add("Active");tabs.TabPages.Add("Inactive");host.Show();
                var tabBounds=tabs.GetHeaderHitBounds(1);var activeBounds=tabs.GetHeaderHitBounds(0);
                int sampleY=tabBounds.Top+Math.Max(4,tabBounds.Height/6),sampleX=tabBounds.Left+tabBounds.Width/2;
                using(var bitmap=new System.Drawing.Bitmap(tabs.Width,tabs.Height))
                {
                    tabs.DrawToBitmap(bitmap,tabs.ClientRectangle);Check(bitmap.GetPixel(activeBounds.Left+activeBounds.Width/2,sampleY).ToArgb()==palette.Accent.ToArgb(),"active tab paints navy");
                    Check(bitmap.GetPixel(sampleX,sampleY).ToArgb()==palette.BrandWhite.ToArgb(),"inactive tab interior paints supplied light surface");
                    tabs.GetType().GetMethod("OnMouseMove",flags).Invoke(tabs,new object[]{new System.Windows.Forms.MouseEventArgs(System.Windows.Forms.MouseButtons.None,0,sampleX,tabBounds.Top+tabBounds.Height/2,0)});
                    tabs.DrawToBitmap(bitmap,tabs.ClientRectangle);Check(bitmap.GetPixel(sampleX,sampleY).ToArgb()==palette.Focus.ToArgb(),"tab hover paints supplied teal without selecting the tab");
                    Check(tabs.SelectedIndex==0,"tab colour change preserves selection");
                }
            }
            using(var strip=new OdysseyLipSync.UI.OdysseyToolBar())using(var item=new UI.OdysseyToolbarButton("MMMM"))
            using(var bitmap=new System.Drawing.Bitmap(130,40))using(var graphics=System.Drawing.Graphics.FromImage(bitmap))
            {
                strip.Items.Add(item);item.AutoSize=false;item.Size=new System.Drawing.Size(130,40);item.Enabled=false;
                graphics.Clear(palette.Disabled);
                strip.Renderer.DrawItemText(new System.Windows.Forms.ToolStripItemTextRenderEventArgs(graphics,item,item.Text,new System.Drawing.Rectangle(0,0,130,40),palette.Text,strip.Font,System.Windows.Forms.TextFormatFlags.HorizontalCenter|System.Windows.Forms.TextFormatFlags.VerticalCenter));
                bool found=false;for(int y=0;y<40;y++)for(int x=0;x<130;x++)if(bitmap.GetPixel(x,y).ToArgb()==palette.DisabledText.ToArgb())found=true;
                Check(found,"disabled toolbar text uses the readable theme disabled-text color");
                item.Enabled=true;item.Checked=true;item.Tag="recording";
                strip.Renderer.DrawButtonBackground(new System.Windows.Forms.ToolStripItemRenderEventArgs(graphics,item));
                Check(bitmap.GetPixel(5,5).ToArgb()==palette.Error.ToArgb(),"recording toolbar state uses red");
                item.Tag=null;strip.Renderer.DrawButtonBackground(new System.Windows.Forms.ToolStripItemRenderEventArgs(graphics,item));
                Check(bitmap.GetPixel(5,5).ToArgb()==palette.Accent.ToArgb(),"ordinary checked toolbar state uses navy");
            }
            using(var form=new OdysseyLipSync.Forms.MainForm())
            {
                form.GetType().GetField("verificationMode_",flags).SetValue(form,true);
                form.ShowInTaskbar=false;form.StartPosition=System.Windows.Forms.FormStartPosition.Manual;form.Location=new System.Drawing.Point(-30000,-30000);
                form.Size=new System.Drawing.Size(1680,950);form.Show();System.Windows.Forms.Application.DoEvents();
                var workflow=(System.Windows.Forms.Control)Field(form,"production_");var original=workflow.Bounds;
                foreach(string preset in new[]{"Light","Dark","Light"})
                {
                    OdysseyLipSync.UI.OdysseyThemeManager.SetPreset(preset);OdysseyLipSync.UI.OdysseyThemeManager.Apply(form);
                    ((OdysseyLipSync.Controls.ProductionWorkflowControl)workflow).RefreshTransport(false,"");System.Windows.Forms.Application.DoEvents();
                    Check(workflow.Bounds==original,"theme switch preserves workspace geometry: "+preset);
                    using(var bitmap=new System.Drawing.Bitmap(form.Width,form.Height)){form.DrawToBitmap(bitmap,new System.Drawing.Rectangle(0,0,bitmap.Width,bitmap.Height));bitmap.Save(Path.Combine(directory,"theme-workspace-"+preset+".png"));}
                }
            }
        }
        finally {OdysseyLipSync.UI.OdysseyThemeManager.SetPreset(previous);}
    }
    private static void GuidedWorkspace(string directory)
    {
        var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
        using(var form=new OdysseyLipSync.Forms.MainForm())
        {
            form.GetType().GetField("verificationMode_",flags).SetValue(form,true);
            form.ShowInTaskbar=false;form.StartPosition=WF.FormStartPosition.Manual;form.Location=new System.Drawing.Point(-30000,-30000);form.Show();
            var workflow=(OdysseyLipSync.Controls.ProductionWorkflowControl)Field(form,"production_");
            Check(Field(workflow,"assets_") is UI.OdysseySidebarTreeView,"guided project explorer uses the sidebar presentation");
            var tabs=(WF.TabControl)Field(workflow,"tabs_");var menu=(WF.MenuStrip)Field(form,"menu_");
            foreach(WF.ToolStripMenuItem category in menu.Items)foreach(WF.ToolStripItem item in category.DropDownItems)
                Check((string)item.Tag!="advanced"&&item.Text!="Guided production workflow","menus have no workspace mode switch");
            Check(!(bool)form.GetType().GetMethod("CanCommand",flags).Invoke(form,new object[]{"advanced"})&&!workflow.CanCommand("advanced"),"retired advanced commands are unavailable");
            Action<string> execute=delegate(string command){form.GetType().GetMethod("Execute",flags).Invoke(form,new object[]{command});WF.Application.DoEvents();};
            int initial=tabs.TabPages.Count;
            execute("find");var page=tabs.SelectedTab;
            Check(page.Text=="Dialogue resources"&&((WF.Control)Field(form,"filter_")).Focused,"Find opens the guided dialogue tab and focuses search");
            execute("find");Check(tabs.TabPages.Count==initial+1&&tabs.SelectedTab==page,"dialogue tab is created once and reused");
            execute("projectProperties");Check(((UI.OdysseyPropertyInspector)Field(form,"properties_")).Visible,"project properties remain editable in the guided tab");
            execute("characters");Check(workflow.PanelVisible("character"),"character selection remains accessible");
            execute("output");Check(!((WF.SplitContainer)Field(workflow,"dialogueSplit_")).Panel2Collapsed&&tabs.SelectedTab==page,"Output command opens the bottom log without switching documents");execute("output");Check(((WF.SplitContainer)Field(workflow,"dialogueSplit_")).Panel2Collapsed,"Output command toggles the bottom log closed");
            execute("advanced");Check(workflow.Visible&&!((WF.Control)Field(form,"outer_")).Visible,"obsolete command cannot reveal the retired workspace");
            workflow.SetWorkspace("Default");
            var dock=(UI.OdysseyDockManager)Field(workflow,"dock_");
            var animation=(WF.Control)Field(workflow,"animationModes_");
            Action checkLayout=delegate
            {
                dock.ShowPanel("preview");WF.Application.DoEvents();
                var previewBar=(WF.ToolStrip)Field(workflow,"viewportBar_");int lodButtons=0;
                var preview=(OdysseyLipSync.Controls.FacialPreviewControl)Field(workflow,"face_");int previousDetailLevel=preview.DetailLevel;
                Check(!previewBar.ShowItemToolTips,"preview toolbar does not obscure the viewport with tooltips");
                try
                {
                    foreach(WF.ToolStripItem item in previewBar.Items)if(item.Tag!=null&&item.Tag.ToString().StartsWith("LOD"))
                    {
                        int targetSize=UI.OdysseyThemeManager.Scale(previewBar,UI.OdysseyControlSettings.Current.ToolbarButtonSize),level=Int32.Parse(item.Tag.ToString().Substring(3));
                        Check(item.Width==targetSize&&item.Height==targetSize,"LOD command retains its configured target dimensions: "+item.Tag);
                        WF.ToolStrip commandParent;
                        if(item.Placement==WF.ToolStripItemPlacement.Main)
                        {
                            commandParent=previewBar;
                            Check(item.GetCurrentParent()==previewBar&&item.Visible&&previewBar.ClientRectangle.Contains(item.Bounds),"inline LOD target remains inside the viewport toolbar: "+item.Tag);
                        }
                        else
                        {
                            Check(item.Placement==WF.ToolStripItemPlacement.Overflow&&previewBar.OverflowButton.Visible,"LOD command remains accessible through toolbar overflow: "+item.Tag);
                            previewBar.OverflowButton.DropDown.Opacity=0;previewBar.OverflowButton.ShowDropDown();WF.Application.DoEvents();
                            commandParent=previewBar.OverflowButton.DropDown;
                            Check(commandParent.Visible&&item.Visible&&item.GetCurrentParent()==commandParent&&commandParent.ClientRectangle.Contains(item.Bounds),"open overflow owns the visible LOD target: "+item.Tag);
                        }
                        var bounds=item.Bounds;var point=new System.Drawing.Point(bounds.Left+bounds.Width/2,bounds.Top+bounds.Height/2);
                        Check(bounds.Width==targetSize&&bounds.Height==targetSize&&commandParent.GetItemAt(point)==item&&commandParent.GetItemAt(new System.Drawing.Point(bounds.Left+1,bounds.Top+1))==item&&commandParent.GetItemAt(new System.Drawing.Point(bounds.Right-2,bounds.Bottom-2))==item,"LOD painting and hit areas cover the same configured target: "+item.Tag);
                        int commandCount=0;EventHandler clicked=delegate{commandCount++;};item.Click+=clicked;
                        try
                        {
                            IntPtr location=new IntPtr((point.Y<<16)|(point.X&65535));
                            ExplorerMessage(commandParent.Handle,0x0200,IntPtr.Zero,location);
                            ExplorerMessage(commandParent.Handle,0x0201,new IntPtr(1),location);
                            ExplorerMessage(commandParent.Handle,0x0202,IntPtr.Zero,location);
                            Check(commandCount==1&&preview.DetailLevel==level,"LOD target dispatches once and selects its actual detail level: "+item.Tag);
                        }
                        finally{item.Click-=clicked;previewBar.OverflowButton.DropDown.Close();}
                        lodButtons++;
                    }
                }
                finally{previewBar.OverflowButton.DropDown.Close();preview.SelectDetailLevel(previousDetailLevel);workflow.GetType().GetMethod("ViewportLevelsChanged",flags).Invoke(workflow,new object[]{null,EventArgs.Empty});}
                Check(lodButtons==4,"all four LOD controls are present");
                workflow.ShowAnimation();var editor=(WF.Form)Field(workflow,"animationWindow_");
                Check(editor.Visible&&editor.TopLevel&&!editor.Modal&&animation.FindForm()==editor,"animation tabs occupy their modeless top-level window at "+form.Size);
                var content=System.Drawing.Rectangle.FromLTRB(editor.Padding.Left,editor.Padding.Top,
                    editor.ClientSize.Width-editor.Padding.Right,editor.ClientSize.Height-editor.Padding.Bottom);
                Check(animation.Bounds==content&&dock.Documents.Panel2Collapsed,"animation fills its padded window and reserves no bottom workspace");
                Check(!dock.Panels.ContainsKey("speech")&&Field(workflow,"speechWindow_") is WF.Form,
                    "Speech editing uses the separate editor window");
                foreach(string id in new[]{"project","preview","inspector"})
                {
                    var panel=dock.Panels[id];var bounds=dock.RectangleToClient(panel.RectangleToScreen(panel.ClientRectangle));
                    Check(bounds.Bottom<=dock.ClientSize.Height,"workspace panel stays within the main window: "+id);
                    var header=(WF.Control)Field(panel,"header_");var body=(WF.Control)Field(panel,"body_");
                    Check(((WF.Control)panel).Region!=null&&!((WF.Control)panel).Region.IsVisible(panel.Width-1,0)&&((WF.Control)panel).Region.IsVisible(2,header.Top+header.Height/2),"rounded title cutout is outside the window region: "+id);
                    int headerInset=UI.OdysseyThemeManager.Scale(panel,UI.OdysseyControlSettings.Current.HeaderInset);
                    Check(header.Top==headerInset&&header.Left==0&&header.Width==panel.ClientSize.Width&&body.Top==header.Bottom+headerInset,"title follows configured top and bottom gutters: "+id);
                    var group=panel.Parent.Parent as UI.OdysseyTabControl;
                    if(group!=null)Check(panel.PointToScreen(System.Drawing.Point.Empty)==group.PointToScreen(group.DisplayRectangle.Location),"dock title begins below the group tab strip: "+id);
                }
            };
            foreach(var size in new[]{new System.Drawing.Size(1680,950),new System.Drawing.Size(1280,720),new System.Drawing.Size(1024,640)}){form.Size=size;workflow.SetWorkspace("Default");checkLayout();}
            form.Size=new System.Drawing.Size(1680,950);workflow.SetWorkspace("Default");checkLayout();
            dock.Documents.SplitterDistance=dock.Documents.Height*55/100;checkLayout();
            dock.HidePanel("project");dock.ShowPanel("project");checkLayout();
            string savedLayout=Path.Combine(directory,"full-width-workspace.json");dock.LayoutPath=savedLayout;dock.PersistenceEnabled=true;
            dock.SaveLayout();workflow.SetWorkspace("Screenplay Editing");Check(dock.Documents.Panel2Collapsed,"screenplay preset still expands the upper workspace");dock.RestoreLayout();checkLayout();dock.PersistenceEnabled=false;
            foreach(string preset in new[]{"Animation Authoring","Character Preview","Phonetic Analysis"}){workflow.SetWorkspace(preset);workflow.SetWorkspace("Default");checkLayout();}
            ((WF.TabControl)animation).SelectedIndex=1;form.Refresh();WF.Application.DoEvents();
            using(var bitmap=new System.Drawing.Bitmap(form.Width,form.Height)){form.DrawToBitmap(bitmap,new System.Drawing.Rectangle(0,0,bitmap.Width,bitmap.Height));bitmap.Save(Path.Combine(directory,"guided-workspace.png"));}
            using(var bitmap=new System.Drawing.Bitmap(dock.Panels["project"].Width,dock.Panels["project"].Height))
            {
                var panel=dock.Panels["project"];panel.DrawToBitmap(bitmap,panel.ClientRectangle);
                bitmap.Save(Path.Combine(directory,"flush-project-title.png"));
                var titleHeader=(WF.Control)Field(panel,"header_");int blended=0;
                for(int y=titleHeader.Top;y<titleHeader.Top+10;y++)for(int x=panel.Width-12;x<panel.Width;x++){
                    var pixel=bitmap.GetPixel(x,y);var navy=UI.OdysseyThemeManager.Palette.Navy;var back=UI.OdysseyThemeManager.Palette.Separator;
                    if(((WF.Control)panel).Region.IsVisible(x,y)&&pixel.R>navy.R&&pixel.R<back.R&&pixel.G>navy.G&&pixel.G<back.G)blended++;
                }
                Check(blended>2,"rounded title edge retains antialiased pixels inside its window region");
                int accentWidth=UI.OdysseyThemeManager.Scale(titleHeader,3);
                int sampleY=titleHeader.Top+titleHeader.Height/2;
                var palette=UI.OdysseyThemeManager.Palette;
                for(int x=0;x<accentWidth;x++)
                    Check(bitmap.GetPixel(x,sampleY).ToArgb()==palette.LipSyncGreen.ToArgb(),"green accent starts at the panel edge");
                var start=bitmap.GetPixel(accentWidth,sampleY);
                Check(Math.Abs(start.R-palette.Navy.R)<=2&&Math.Abs(start.G-palette.Navy.G)<=2&&Math.Abs(start.B-palette.Navy.B)<=2,"navy gradient starts beside the accent");
                var body=(WF.Control)Field(panel,"body_");int borderPixels=0;
                for(int x=0;x<4;x++){var pixel=bitmap.GetPixel(x,body.Top+15);if(pixel.B>pixel.R+20&&pixel.G>pixel.R+10)borderPixels++;}
                Check(body.Top==titleHeader.Bottom+UI.OdysseyThemeManager.Scale(panel,UI.OdysseyControlSettings.Current.HeaderInset)&&borderPixels>0,"supplied navy content frame begins below the title gutter");
            }
        }
    }
    private static string PreviewPixels(OdysseyLipSync.Controls.FacialPreviewControl face, Dictionary<string,double> values, string file)
    {
        face.GetType().GetField("controls_",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).SetValue(face,values);
        using(var bitmap=new System.Drawing.Bitmap(face.Width,face.Height))using(var stream=new MemoryStream())
        {face.DrawToBitmap(bitmap,new System.Drawing.Rectangle(0,0,bitmap.Width,bitmap.Height));if(file!=null)bitmap.Save(file);bitmap.Save(stream,System.Drawing.Imaging.ImageFormat.Png);return Convert.ToBase64String(stream.ToArray());}
    }
    private static void MetaHumanPreview(string directory)
    {
        string dna=OdysseyLipSync.Rendering.MetaHumanModel.DefaultPath();
        Check(File.Exists(dna),"local template DNA is packaged beside the application");
        var previous=UI.OdysseyControlSettings.Current;
        try
        {
            var preferences=UI.OdysseyControlSettings.Current;preferences.PreviewDnaPath=dna;UI.OdysseyControlSettings.Apply(preferences);
            using(var session=new OdysseyLipSync.Application.DocumentSession())
            using(var face=new OdysseyLipSync.Controls.FacialPreviewControl(session))
            using(var host=new WF.Form())
            {
                Check(!face.UseSchematic,"actual MetaHuman geometry is the default preview");
                host.ShowInTaskbar=false;host.StartPosition=WF.FormStartPosition.Manual;host.Location=new System.Drawing.Point(-30000,-30000);host.ClientSize=new System.Drawing.Size(540,640);host.Controls.Add(face);face.ShowOverlays=false;face.ShowBoneMap=false;host.Show();
                var mesh=(OdysseyLipSync.Rendering.MetaHumanModel)Field(face,"mesh_");
                var watch=System.Diagnostics.Stopwatch.StartNew();
                while((!mesh.Ready||((System.ComponentModel.BackgroundWorker)Field(face,"worker_")).IsBusy)&&watch.ElapsedMilliseconds<15000){WF.Application.DoEvents();Thread.Sleep(10);}
                Check(mesh.Ready,"preview worker loads local DNA: "+mesh.Status);
                Check(!face.ShowMesh&&face.ShowTopology&&!face.ShowEyelashes&&face.DetailLevel==3&&mesh.DetailLevelCount==4,"preview defaults to LOD 3 wireframe with eyelashes hidden");
                string defaultWire=PreviewPixels(face,new Dictionary<string,double>(),Path.Combine(directory,"metahuman-default-preview.png"));
                face.ShowEyelashes=true;
                Check(PreviewPixels(face,new Dictionary<string,double>(),Path.Combine(directory,"metahuman-default-with-lashes.png"))!=defaultWire,"eyelash toggle changes the visible geometry");
                face.ShowEyelashes=false;
                Check(PreviewPixels(face,new Dictionary<string,double>(),null)==defaultWire,"hiding eyelashes restores the exact wireframe");
                face.ShowMesh=true;mesh.DetailLevel=1;mesh.Evaluate(dna,new Dictionary<string,double>());
                string neutral=PreviewPixels(face,new Dictionary<string,double>(),Path.Combine(directory,"metahuman-desktop-neutral.png"));
                using(var frame=mesh.Capture(540,640,new OdysseyLipSync.Rendering.SchematicCamera(),true,false))
                {
                    Check(frame!=null,"hidden OpenGL surface captures successfully: "+mesh.Status);
                    int changed=0;int background=frame.GetPixel(0,0).ToArgb();
                    for(int y=40;y<600;y+=8)for(int x=20;x<520;x+=8)if(frame.GetPixel(x,y).ToArgb()!=background)changed++;
                    Check(changed>100,"captured frame contains visible mesh geometry");
                }
                foreach(string control in new[]{"CTRL_expressions_jawOpen","CTRL_expressions_eyeBlinkL","CTRL_expressions_browRaiseInL","ODYSSEY_head_HeadDirection_Lookleft","ODYSSEY_head_HeadDirection_Lookup","ODYSSEY_head_HeadAngle_Tiltright","ODYSSEY_head_HeadPosition_Forward"})
                {
                    mesh.Evaluate(dna,new Dictionary<string,double>{{control,.8}});
                    Check(mesh.Ready&&PreviewPixels(face,new Dictionary<string,double>(),null)!=neutral,"real mesh responds to "+control);
                }
                mesh.Evaluate(dna,new Dictionary<string,double>{{"CTRL_expressions_jawOpen",.5},{"ODYSSEY_head_HeadDirection_Lookleft",.5}});
                var camera=(OdysseyLipSync.Rendering.SchematicCamera)Field(face,"camera_");camera.Orbit(70,-10);
                string orbit=PreviewPixels(face,new Dictionary<string,double>(),Path.Combine(directory,"metahuman-desktop-orbit.png"));
                camera.Pan(30,15,540,640);Check(PreviewPixels(face,new Dictionary<string,double>(),null)!=orbit,"real mesh viewport pans");
                camera.Lens(120);Check(PreviewPixels(face,new Dictionary<string,double>(),null)!=orbit,"real mesh viewport changes field of view");
                face.ResetCamera();mesh.Evaluate(dna,new Dictionary<string,double>());
                Check(PreviewPixels(face,new Dictionary<string,double>(),null)==neutral,"neutral pose and camera reset restore exact frame");
                face.ShowMesh=false;
                string wire=PreviewPixels(face,new Dictionary<string,double>(),Path.Combine(directory,"metahuman-topology-only.png"));
                Check(wire!=neutral,"surface toggle leaves a distinct topology-only frame");
                face.ShowMesh=true;
                Check(PreviewPixels(face,new Dictionary<string,double>(),null)==neutral,"surface toggle restores exact frame");
                for(int level=2;level<=4;level++){
                    mesh.DetailLevel=level;mesh.Evaluate(dna,new Dictionary<string,double>());
                    Check(mesh.Ready&&mesh.Status.EndsWith("LOD "+level),"LOD selection is evaluated and displayed: "+level);
                    Check(PreviewPixels(face,new Dictionary<string,double>(),Path.Combine(directory,"metahuman-lod-"+level+".png"))!=neutral,"LOD changes rendered topology: "+level);
                }
                mesh.DetailLevel=1;mesh.Evaluate(dna,new Dictionary<string,double>());
                Check(PreviewPixels(face,new Dictionary<string,double>(),null)==neutral,"switching through all LODs preserves the camera and returns to the original pose");
                mesh.Evaluate(dna,new Dictionary<string,double>{{"CTRL_expressions_eyeLookLeftL",1},{"CTRL_expressions_eyeLookLeftR",1}});
                Check(PreviewPixels(face,new Dictionary<string,double>(),Path.Combine(directory,"metahuman-eye-look-left.png"))!=neutral,"textured eyes move with rig gaze controls");
                mesh.Evaluate(Path.Combine(directory,"missing-head.dna"),new Dictionary<string,double>());
                Check(!mesh.Ready&&mesh.Status.Contains("Local DNA is missing"),"missing asset reports a useful error");
                mesh.Evaluate(dna,new Dictionary<string,double>());Check(mesh.Ready,"valid local DNA recovers after a missing asset");
            }
        }
        finally{UI.OdysseyControlSettings.Apply(previous);}
        string invalid=Path.Combine(directory,"invalid-head.dna");File.WriteAllBytes(invalid,new byte[256]);
        try{Reject(delegate{OdysseyLipSync.Rendering.MetaHumanModel.Import(invalid);},"invalid DNA is rejected before import");}finally{File.Delete(invalid);}
        string source=Path.Combine(directory,"import-source-"+Guid.NewGuid().ToString("N")+".dna"),imported=null;
        try
        {
            File.Copy(dna,source);imported=OdysseyLipSync.Rendering.MetaHumanModel.Import(source);File.Delete(source);
            Check(Path.GetFullPath(imported).StartsWith(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"OdysseyLipSync","Characters")+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase),"import uses the independent local Characters library");
            using(var model=new OdysseyLipSync.Rendering.MetaHumanModel()){model.Evaluate(imported,new Dictionary<string,double>());Check(model.Ready,"import remains usable after its source file is removed");}
        }
        finally{if(File.Exists(source))File.Delete(source);if(imported!=null&&File.Exists(imported))File.Delete(imported);}
    }
    private static void Preview3D(string directory)
    {
        var camera=new OdysseyLipSync.Rendering.SchematicCamera();var origin=new OdysseyLipSync.Rendering.SchematicPoint(0,0,0);
        var pivot=camera.Project(origin,400,500);camera.Orbit(100,50);var rotated=camera.Project(origin,400,500);
        Near(pivot.X,rotated.X,.001,"orbit keeps the head centre fixed horizontally");Near(pivot.Y,rotated.Y,.001,"orbit keeps the head centre fixed vertically");
        camera.Pan(40,-20,400,500);var moved=camera.Project(origin,400,500);Check(moved.X>pivot.X&&moved.Y<pivot.Y,"camera pans independently of orbit");
        camera.Lens(120000);Near(camera.FieldOfView,15,0,"FOV lower bound");camera.Lens(-120000);Near(camera.FieldOfView,90,0,"FOV upper bound");camera.Reset();
        var near=camera.Project(new OdysseyLipSync.Rendering.SchematicPoint(.1,0,.3),400,500);var far=camera.Project(new OdysseyLipSync.Rendering.SchematicPoint(.1,0,-.3),400,500);Check(near.X>far.X,"perspective projects nearer geometry larger");
        using(var session=new OdysseyLipSync.Application.DocumentSession())using(var face=new OdysseyLipSync.Controls.FacialPreviewControl(session))
        {
            face.UseSchematic=true;face.ResetCamera();face.Size=new System.Drawing.Size(360,460);face.ShowOverlays=false;
            var baseline=new Dictionary<string,double>{{"CTRL_expressions_jawOpen",.3}};string neutral=PreviewPixels(face,baseline,Path.Combine(directory,"preview-3d-front.png"));
            foreach(var definition in FacialLayerAuthoring.Definitions)
            {
                if(definition.Id=="Neutral")continue;
                var controls=new Dictionary<string,double>(baseline);foreach(var pair in definition.Pose)controls[pair.Key]=pair.Value;
                Check(PreviewPixels(face,controls,null)!=neutral,"3D preview responds to expression: "+definition.Id);
            }
            var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
            var view=(OdysseyLipSync.Rendering.SchematicCamera)Field(face,"camera_");view.Orbit(85,-15);
            string orbit=PreviewPixels(face,baseline,Path.Combine(directory,"preview-3d-orbit.png"));Check(orbit!=neutral,"orbit renders a distinct 3D view");
            view.Orbit(230,0);PreviewPixels(face,baseline,Path.Combine(directory,"preview-3d-back.png"));
            face.ResetCamera();Check(PreviewPixels(face,baseline,null)==neutral,"Reset restores complete camera state");
            face.GetType().GetMethod("OnMouseDown",flags).Invoke(face,new object[]{new WF.MouseEventArgs(WF.MouseButtons.Right,1,100,100,0)});
            face.GetType().GetMethod("OnMouseMove",flags).Invoke(face,new object[]{new WF.MouseEventArgs(WF.MouseButtons.Right,0,140,120,0)});
            Check(view.PanX>0&&view.PanY>0,"right mouse drag pans preview");
            face.GetType().GetMethod("OnMouseUp",flags).Invoke(face,new object[]{new WF.MouseEventArgs(WF.MouseButtons.Right,1,140,120,0)});
            Check((int)Field(face,"dragMode_")==0,"mouse release ends camera capture");face.ResetCamera();
            face.GetType().GetMethod("OnMouseDown",flags).Invoke(face,new object[]{new WF.MouseEventArgs(WF.MouseButtons.Middle,1,100,100,0)});
            face.GetType().GetMethod("OnMouseMove",flags).Invoke(face,new object[]{new WF.MouseEventArgs(WF.MouseButtons.Middle,0,140,120,0)});
            Check(view.PanX==0&&view.PanY==0&&(int)Field(face,"dragMode_")==0,"middle mouse no longer pans the preview");
            var cycle=new Dictionary<string,double>(baseline){{"ODYSSEY_head_HeadDirection_Lookleft",.65},{"ODYSSEY_head_HeadAngle_Tiltright",.4},{"ODYSSEY_head_HeadPosition_Up",.5}};
            string posed=PreviewPixels(face,cycle,Path.Combine(directory,"preview-3d-head-motion.png"));Check(posed!=neutral,"combined head and neck pose renders");
            using(var bitmap=new System.Drawing.Bitmap(face.Width,face.Height))
            {
                var watch=System.Diagnostics.Stopwatch.StartNew();
                for(int i=0;i<60;i++){var sample=new Dictionary<string,double>(baseline){{"ODYSSEY_head_HeadDirection_Lookleft",i/60.0}};face.GetType().GetField("controls_",flags).SetValue(face,sample);face.DrawToBitmap(bitmap,face.ClientRectangle);}
                Console.WriteLine("3D schematic: 60 changed 360 x 460 frames, mean "+(watch.Elapsed.TotalMilliseconds/60).ToString("F2")+" ms (offscreen render)");
            }
        }
    }
    private static void ControlCustomisations(string directory)
    {
        string previousPath=UI.OdysseyControlSettings.StoragePath,previousTheme=UI.OdysseyThemeManager.Preset;
        var previous=UI.OdysseyControlSettings.Current;var previousPalette=UI.OdysseyThemeManager.CaptureTheme();string previousThemeLibrary=UI.OdysseyThemeManager.ThemeStorageDirectory;
        string path=Path.Combine(directory,"controls-"+Guid.NewGuid().ToString("N")+".json");
        var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
        try
        {
            UI.OdysseyControlSettings.StoragePath=path;UI.OdysseyControlSettings.Load();UI.OdysseyThemeManager.ThemeStorageDirectory=path+"-themes";
            var defaults=UI.OdysseyControlSettings.Current;
            Check(defaults.ShowPanelIcons&&defaults.ShowPanelMenus&&defaults.ShowPanelCloseButtons,"missing preferences show panel icons, options and close buttons");
            defaults.ShowPanelMenus=false;
            Check(UI.OdysseyControlSettings.Current.ShowPanelMenus,"current preferences are a defensive copy");
            foreach(string invalid in new[]{"{broken","null","{\"Version\":99,\"ShowPanelMenus\":true}",new string('x',65537)})
            {
                File.WriteAllText(path,invalid);UI.OdysseyControlSettings.Load();
                Check(UI.OdysseyControlSettings.Current.ShowPanelMenus&&UI.OdysseyControlSettings.Current.ShowPanelCloseButtons&&UI.OdysseyControlSettings.Current.ShowPanelIcons,"unreadable or unsupported preferences fall back safely");
            }
            File.Delete(path);
            using(var dock=new UI.OdysseyDockManager(new UI.OdysseyPanel(),new UI.OdysseyPanel()))
            using(var session=new OdysseyLipSync.Application.DocumentSession())
            {
                dock.PersistenceEnabled=false;dock.DockingEnabled=false;
                var panel=dock.AddPanel("project","Project",new UI.OdysseyPanel(),"Left");
                var header=(WF.ToolStrip)Field(panel,"header_");var menu=(WF.ToolStripItem)Field(panel,"menu_");var close=(WF.ToolStripItem)Field(panel,"close_");var title=(WF.ToolStripItem)Field(panel,"title_");
                Check(menu.Available&&close.Available&&!header.CanOverflow,"default headers expose options and close without overflow");
                var prefs=new UI.OdysseyControlPreferences{ShowPanelMenus=true,ShowPanelCloseButtons=false,ShowPanelIcons=false};UI.OdysseyControlSettings.Apply(prefs);
                Check(menu.Available&&!close.Available&&title.DisplayStyle==WF.ToolStripItemDisplayStyle.Text,"menu and title icon visibility update independently");
                prefs.ShowPanelMenus=false;prefs.ShowPanelCloseButtons=true;UI.OdysseyControlSettings.Apply(prefs);
                Check(!menu.Available&&close.Available,"close visibility updates independently");
                dock.HidePanel("project");UI.OdysseyControlSettings.Apply(new UI.OdysseyControlPreferences{ShowPanelMenus=false,ShowPanelCloseButtons=false});dock.ShowPanel("project");
                Check(!menu.Available&&!close.Available&&dock.IsPanelVisible("project"),"hidden panels keep preferences and remain restorable");
                int originalFps=session.Project.FramesPerSecond,originalPreview=session.PreviewFramesPerSecond;
                string previewPath=Path.Combine(directory,"controls-preview-"+Guid.NewGuid().ToString("N")+".json");
                var preview=new OdysseyLipSync.Unreal.PreviewSettings(previewPath);
                using(var settings=new OdysseyLipSync.Forms.ApplicationSettingsForm(session,preview))
                {
                    settings.ShowInTaskbar=false;settings.StartPosition=WF.FormStartPosition.Manual;settings.Location=new System.Drawing.Point(-30000,-30000);settings.Show();
                    var sidebar=(WF.ListBox)Field(settings,"groups_");var pages=(Dictionary<string,WF.Control>)Field(settings,"pages_");
                    var navigation=(Dictionary<string,string>)Field(settings,"navigation_");var sections=(HashSet<string>)Field(settings,"sections_");
                    string[] roots={"Application Settings","Appearance Settings","Unreal Engine","LipSync Settings"};int[] counts={1,2,4,3};int offset=0;
                    Check(sections.Count==4&&sidebar.Items.Count==14,"four expanded sections retain one entry per settings page");
                    for(int i=0;i<roots.Length;i++){Check((string)sidebar.Items[offset]==roots[i]&&sections.Contains(roots[i]),"settings section: "+roots[i]);offset+=counts[i]+1;}
                    for(int index=0;index<sidebar.Items.Count;index++)
                    {
                        string name=(string)sidebar.Items[index];int selectedBefore=sidebar.SelectedIndex;
                        sidebar.SelectedItem=name;WF.Application.DoEvents();
                        if(sections.Contains(name)){Check(sidebar.SelectedIndex==selectedBefore,"settings section is not selectable: "+name);continue;}
                        Check(pages[navigation[name]].Visible,"settings page opens: "+name);
                        int visible=0;foreach(var page in pages.Values)if(page.Visible)visible++;
                        Check(visible==1,"only the selected settings page is visible: "+name);
                    }
                    Check(!sidebar.Items.Contains("Bindings")&&navigation["RigLogic Bindings"]==navigation["Bindings"],"Bindings remains an alias without a duplicate sidebar entry");settings.ShowGroup("Bindings");Check((string)sidebar.SelectedItem=="RigLogic Bindings","legacy Bindings navigation opens the retained editor");
                    settings.ShowGroup("Character Preview");WF.Application.DoEvents();
                    using(var bitmap=new System.Drawing.Bitmap(settings.Width,settings.Height)){settings.DrawToBitmap(bitmap,new System.Drawing.Rectangle(0,0,bitmap.Width,bitmap.Height));bitmap.Save(Path.Combine(directory,"settings-character-preview.png"));}
                    settings.ShowGroup("Control Customisations");
                    foreach(string theme in new[]{"Light","Dark"})
                    {
                        UI.OdysseyThemeManager.SetPreset(theme);UI.OdysseyThemeManager.Apply(settings);WF.Application.DoEvents();
                        var samplePane=(WF.Control)Field(settings,"controlPreview_");
                        var tools=(WF.ToolStrip)Field(samplePane,"toolbar_");
                        var scaled=(UI.OdysseyControlPreferences)Field(samplePane,"draft_");
                        Check(tools.Visible&&samplePane.ClientRectangle.Contains(tools.Bounds)&&tools.Items[0].Width==UI.OdysseyThemeManager.Scale(settings,scaled.ToolbarButtonSize),
                            "theme refresh preserves the compact toolbar in "+theme);
                        using(var bitmap=new System.Drawing.Bitmap(settings.Width,settings.Height)){settings.DrawToBitmap(bitmap,new System.Drawing.Rectangle(0,0,bitmap.Width,bitmap.Height));bitmap.Save(Path.Combine(directory,"settings-controls-"+theme+".png"));}
                    }
                    UI.OdysseyThemeManager.ApplyTheme(previousPalette);UI.OdysseyThemeManager.Apply(settings);
                    settings.Size=settings.MinimumSize;WF.Application.DoEvents();
                    var checkbox=(WF.CheckBox)Field(settings,"showPanelClose_");
                    Check(checkbox.ClientSize.Width>160&&checkbox.Visible,"control switches fit at minimum window size");
                    using(var bitmap=new System.Drawing.Bitmap(settings.Width,settings.Height)){settings.DrawToBitmap(bitmap,new System.Drawing.Rectangle(0,0,bitmap.Width,bitmap.Height));bitmap.Save(Path.Combine(directory,"settings-controls-minimum.png"));}
                    ((WF.CheckBox)Field(settings,"showPanelMenus_")).Checked=true;
                    ((WF.ComboBox)Field(settings,"frameRate_")).SelectedItem=originalFps==60?"30":"60";
                    ((WF.ComboBox)Field(settings,"previewRate_")).SelectedItem=originalPreview==60?"30":"60";
                    Check(!menu.Available&&session.Project.FramesPerSecond==originalFps,"panel options and frame rate stay local until Save");
                    var themeChoice=(WF.ComboBox)Field(settings,"theme_");var baseChoice=(WF.ComboBox)Field(settings,"baseTheme_");Check(themeChoice.Items.Contains("Light")&&themeChoice.Items.Contains("Dark")&&baseChoice.Items.Count==2&&baseChoice.Items.Contains("Light")&&baseChoice.Items.Contains("Dark"),"saved theme choices retain the two supported cloning bases");
                    themeChoice.SelectedItem=previousPalette.BasePreset=="Dark"?"Light":"Dark";Check(UI.OdysseyThemeManager.Preset==(string)themeChoice.SelectedItem,"theme previews before Save");
                    ((WF.ComboBox)Field(settings,"titleAlignment_")).SelectedItem="Right";
                    ((WF.ComboBox)Field(settings,"iconAlignment_")).SelectedItem="Center";
                    ((WF.NumericUpDown)Field(settings,"titleHeight_")).Value=48;
                    ((WF.TextBox)Field(settings,"dna_")).Text=OdysseyLipSync.Rendering.MetaHumanModel.DefaultPath();
                    Check(UI.OdysseyControlSettings.Current.PreviewDnaPath==OdysseyLipSync.Rendering.MetaHumanModel.DefaultPath(),"DNA selection previews immediately");
                    Check(UI.OdysseyControlSettings.Current.TitleAlignment=="Left"&&header.Height<48&&!menu.Available,
                        "DNA and theme previews do not publish pending control changes");
                    settings.CancelButton.PerformClick();
                }
                Check(UI.OdysseyThemeManager.Preset==previousTheme&&UI.OdysseyControlSettings.Current.TitleHeight==24,"Cancel restores original theme and dimensions");
                var restoredPalette=UI.OdysseyThemeManager.CaptureTheme();foreach(var role in previousPalette.Colors)Check(restoredPalette.Colors[role.Key]==role.Value,"Cancel restores custom palette role: "+role.Key);
                Check(string.IsNullOrEmpty(UI.OdysseyControlSettings.Current.PreviewDnaPath),"Cancel restores the previous DNA selection");
                Check(!File.Exists(path)&&!menu.Available&&session.Project.FramesPerSecond==originalFps&&session.PreviewFramesPerSecond==originalPreview,"Cancel leaves persisted and live settings unchanged");
                using(var settings=new OdysseyLipSync.Forms.ApplicationSettingsForm(session,preview))
                {
                    ((WF.CheckBox)Field(settings,"showPanelMenus_")).Checked=true;((WF.CheckBox)Field(settings,"showPanelClose_")).Checked=true;((WF.CheckBox)Field(settings,"showPanelIcons_")).Checked=false;
                    ((WF.ComboBox)Field(settings,"frameRate_")).SelectedItem=originalFps==60?"30":"60";
                    ((WF.ComboBox)Field(settings,"previewRate_")).SelectedItem=originalPreview==60?"30":"60";
                    ((WF.NumericUpDown)Field(settings,"iconWidth_")).Value=24;((WF.NumericUpDown)Field(settings,"headerMargin_")).Value=3;
                    ((WF.TextBox)Field(settings,"dna_")).Text=OdysseyLipSync.Rendering.MetaHumanModel.DefaultPath();
                    settings.GetType().GetMethod("Save",flags).Invoke(settings,new object[]{null,EventArgs.Empty});
                    Check(settings.DialogResult==WF.DialogResult.OK,"settings Save succeeds");
                }
                Check(File.Exists(path)&&menu.Available&&close.Available&&title.DisplayStyle==WF.ToolStripItemDisplayStyle.Text,"Save persists and immediately updates existing headers");
                Check(session.Project.FramesPerSecond!=originalFps&&session.PreviewFramesPerSecond!=originalPreview,"Save commits project and preview frame rates");
                Check(!File.Exists(previewPath),"unchanged Unreal paths are not rewritten");
                UI.OdysseyControlSettings.Apply(new UI.OdysseyControlPreferences());UI.OdysseyControlSettings.Load();
                Check(menu.Available&&close.Available&&!UI.OdysseyControlSettings.Current.ShowPanelIcons,"preferences round trip and update open panels");
                Check(UI.OdysseyControlSettings.Current.IconWidth==24&&UI.OdysseyControlSettings.Current.HeaderMargin==3,"header dimensions persist");
                Check(UI.OdysseyControlSettings.Current.PreviewDnaPath==OdysseyLipSync.Rendering.MetaHumanModel.DefaultPath(),"DNA selection persists across settings reload");
                for(int dismiss=0;dismiss<2;dismiss++)using(var cancelled=new OdysseyLipSync.Forms.ApplicationSettingsForm(session,preview))
                {
                    cancelled.ShowInTaskbar=false;cancelled.StartPosition=WF.FormStartPosition.Manual;cancelled.Location=new System.Drawing.Point(-30000,-30000);cancelled.Show();
                    ((WF.NumericUpDown)Field(cancelled,"iconWidth_")).Value=32;
                    ((WF.TextBox)Field(cancelled,"dna_")).Text="";
                    if(dismiss==0)cancelled.GetType().GetMethod("ProcessDialogKey",flags).Invoke(cancelled,new object[]{WF.Keys.Escape});else cancelled.Close();
                    Check(UI.OdysseyControlSettings.Current.IconWidth==24,"Escape and close both roll back graphics");
                    Check(UI.OdysseyControlSettings.Current.PreviewDnaPath==OdysseyLipSync.Rendering.MetaHumanModel.DefaultPath(),"Escape and close restore DNA selection");
                }
                var second=dock.AddPanel("inspector","Inspector",new UI.OdysseyPanel(),"LowerRight");
                Check(((WF.ToolStripItem)Field(second,"menu_")).Available,"new panels inherit saved settings");
                using(var reopened=new OdysseyLipSync.Forms.ApplicationSettingsForm(session,preview))
                    Check(((WF.CheckBox)Field(reopened,"showPanelMenus_")).Checked&&((WF.CheckBox)Field(reopened,"showPanelClose_")).Checked&&!((WF.CheckBox)Field(reopened,"showPanelIcons_")).Checked,"reopened settings reflect saved choices");
            }
            UI.OdysseyControlSettings.Apply(new UI.OdysseyControlPreferences());
            Check(true,"preferences may change after subscribed panels are disposed");
        }
        finally{UI.OdysseyControlSettings.StoragePath=previousPath;UI.OdysseyControlSettings.Apply(previous);UI.OdysseyThemeManager.ThemeStorageDirectory=previousThemeLibrary;UI.OdysseyThemeManager.ApplyTheme(previousPalette);if(File.Exists(path))File.Delete(path);}
    }
    private static void StartupPresentation(string directory)
    {
        var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
        string layoutPath=Path.Combine(directory,"startup-layout.json");
        // Exercise normal startup without reading or overwriting the user's workspace.
        var layout=new OdysseyLipSync.UI.DockLayout{Preset="Screenplay Editing"};
        layout.Panels.Add(new OdysseyLipSync.UI.DockPlacement{Id="inspector",Region="LowerRight",Hidden=true});
        File.WriteAllText(layoutPath,new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(layout));
        var watch=System.Diagnostics.Stopwatch.StartNew();
        using(var form=new OdysseyLipSync.Forms.MainForm())
        {
            long constructed=watch.ElapsedMilliseconds;
            var workflow=(OdysseyLipSync.Controls.ProductionWorkflowControl)form.GetType().GetField("production_",flags).GetValue(form);
            var dock=(OdysseyLipSync.UI.OdysseyDockManager)workflow.GetType().GetField("dock_",flags).GetValue(workflow);
            dock.LayoutPath=layoutPath;
            form.ShowInTaskbar=false;form.StartPosition=System.Windows.Forms.FormStartPosition.Manual;form.Location=new System.Drawing.Point(-30000,-30000);
            bool visible=false,restoredBeforeVisible=false;int lateLayouts=0;
            form.VisibleChanged+=delegate
            {
                if(!form.Visible)return;
                visible=true;
                restoredBeforeVisible=dock.Preset=="Screenplay Editing"&&dock.IsPanelVisible("inspector")&&dock.Panels["inspector"].Region=="LowerRight"&&!dock.Panels["inspector"].Fixed&&!dock.IsPanelVisible("animation")&&dock.Documents.Panel2Collapsed;
            };
            workflow.Layout+=delegate{if(visible)lateLayouts++;};
            form.Show();System.Windows.Forms.Application.DoEvents();
            Console.WriteLine("Startup: constructor "+constructed+" ms; through first display "+watch.ElapsedMilliseconds+" ms; workspace layouts after visible "+lateLayouts);
            Check(visible&&restoredBeforeVisible,"saved workspace is restored before the main window becomes visible");
            dock.ShowPanel("inspector");dock.HidePanel("inspector");
            Check(dock.Documents.Panel2Collapsed&&!dock.IsPanelVisible("animation"),"unrelated dock visibility changes preserve the screenplay preset's hidden animation");
            Check(!((System.Windows.Forms.Control)form.GetType().GetField("outer_",flags).GetValue(form)).Visible,"startup keeps the advanced editor hidden");
            var project=dock.Panels["project"];var column=project.Parent;
            dock.Move("project","Left");dock.HidePanel("project");dock.FloatPanel("project");
            Check(project.Fixed&&project.Visible&&project.Floating==null&&project.Parent==column,"project explorer cannot move or hide");
            form.Hide();form.Show();System.Windows.Forms.Application.DoEvents();
            Check(project.Region=="Fixed"&&project.Bottom==column.ClientSize.Height,"reshowing keeps the explorer fixed at full height");
            workflow.SetWorkspace("Animation Authoring");
            Check(!dock.Documents.Panel1Collapsed&&workflow.PanelVisible("animation")&&dock.IsPanelVisible("project")&&dock.IsPanelVisible("dialogue"),"animation preset opens the editor and keeps the main workspace available");
            dock.ShowPanel("project");
            Check(!dock.Documents.Panel1Collapsed&&dock.IsPanelVisible("project"),"showing a dock panel reveals its previously collapsed workspace region");
        }
    }
    private static void NewProjectCreation(string directory)
    {
        string root=Path.Combine(directory,"project-creation-"+Guid.NewGuid().ToString("N").Substring(0,8));Directory.CreateDirectory(root);
        foreach(string invalid in new[]{"", "..", "../outside", "CON", "NUL.txt", "COM1", "name.", " name", "bad:name"})
            Reject(delegate{OdysseyLipSync.Application.ProductionWorkflow.PlanNewProject(root,invalid,true);},"invalid project name "+invalid);
        Reject(delegate{OdysseyLipSync.Application.ProductionWorkflow.PlanNewProject("C:relative","Valid",true);},"drive-relative project location rejected");
        string target=OdysseyLipSync.Application.ProductionWorkflow.PlanNewProject(root,"Vitiate",true);
        Check(!Directory.Exists(target),"project preview has no disk side effects");
        using(var form=new OdysseyLipSync.Forms.NewProjectForm(root))
        {
            var name=(System.Windows.Forms.TextBox)form.Controls.Find("ProjectName",true)[0];
            var create=(System.Windows.Forms.Button)form.Controls.Find("CreateProject",true)[0];
            name.Text="../outside";Check(!create.Enabled,"invalid destination disables Create");name.Text="Vitiate";
            Check(create.Enabled && form.Controls.Find("DestinationPreview",true)[0].Text.Contains(target),"dialog previews named project destination");
            form.StartPosition=System.Windows.Forms.FormStartPosition.Manual;form.Location=new System.Drawing.Point(-10000,-10000);form.Show();System.Windows.Forms.Application.DoEvents();
            using(var bitmap=new System.Drawing.Bitmap(form.Width,form.Height)){form.DrawToBitmap(bitmap,new System.Drawing.Rectangle(0,0,bitmap.Width,bitmap.Height));bitmap.Save(Path.Combine(directory,"new-project-dialog.png"));}
            ((System.Windows.Forms.Button)form.Controls.Find("CancelProject",true)[0]).PerformClick();
            Check(form.CreatedProject==null&&!Directory.Exists(target),"cancel creates no project");
        }
        Directory.CreateDirectory(Path.Combine(target,"Script"));Directory.CreateDirectory(Path.Combine(target,"Audio"));
        string script=Path.Combine(target,"Script","Vitiate.txt");File.WriteAllText(script,"VITIATE: You have returned.");
        string audio=Path.Combine(target,"Audio","take.wav");File.WriteAllBytes(audio,new PcmAudio(8000,1,new float[8000]).ToWave());
        using(var form=new OdysseyLipSync.Forms.NewProjectForm(target))
        {
            ((System.Windows.Forms.CheckBox)form.Controls.Find("CreateProjectDirectory",true)[0]).Checked=false;
            Check(!form.Controls.Find("ProjectName",true)[0].Enabled,"existing-folder mode uses folder name");
            form.StartPosition=System.Windows.Forms.FormStartPosition.Manual;form.Location=new System.Drawing.Point(-10000,-10000);form.Show();
            ((System.Windows.Forms.Button)form.Controls.Find("CreateProject",true)[0]).PerformClick();
            Check(form.CreatedProject!=null && form.CreatedProject.DirectoryPath==target,"Create initializes existing source folder");
        }
        var model=OdysseyLipSync.Application.ProductionWorkflow.Open(Path.Combine(target,"Vitiate.odyl"));
        Check(!File.Exists(Path.Combine(target,"production.json"))&&model.Manifest.Version==2,"one named project file with versioned folder layout");
        foreach(string folder in new[]{"Script","Audio","Animation Assets","Characters","Reference Videos","Exported Assets"})Check(Directory.Exists(Path.Combine(target,folder)),"native project folder "+folder);
        Check(File.ReadAllText(script)=="VITIATE: You have returned."&&File.Exists(audio),"existing source files retained");
        model.ImportScript(script,CancellationToken.None);model.AddAudio(new[]{audio},CancellationToken.None);var clip=model.Manifest.Clips[0];
        Check(model.ScriptPath==Path.Combine(target,"Script","screenplay.json"),"screenplay stored under Script");
        Check(model.ClipPath(clip,clip.AudioFile)==Path.Combine(target,"Audio",clip.Id,"audio.wav"),"imported audio stored under Audio");
        Check(model.ClipPath(clip,"recording.json")==Path.Combine(target,"Animation Assets",clip.Id,"recording.json"),"animation stored under Animation Assets");
        Check(model.ClipPath(clip,"curves.csv")==Path.Combine(target,"Exported Assets",clip.Id,"curves.csv"),"exports stored under Exported Assets");
        Check(!Directory.Exists(Path.Combine(target,"Clips")),"new layout does not create legacy Clips");
        string manifest=File.ReadAllText(Path.Combine(target,"Vitiate.odyl"));bool refused=false;
        try{OdysseyLipSync.Application.ProductionWorkflow.Create(target);}catch(IOException){refused=true;}
        Check(refused&&File.ReadAllText(Path.Combine(target,"Vitiate.odyl"))==manifest,"new project never replaces existing manifest");
        string moved=Path.Combine(root,"Relocated");Directory.Move(target,moved);model=OdysseyLipSync.Application.ProductionWorkflow.Open(Path.Combine(moved,"Vitiate.odyl"));
        Check(File.Exists(model.ScriptPath)&&File.Exists(model.ClipPath(model.Manifest.Clips[0],clip.AudioFile)),"organized project resolves sources after relocation");
        model.Save();Check(!File.Exists(Path.Combine(moved,"production.json"))&&Path.GetFileName(model.ProjectFilePath)=="Vitiate.odyl","save retains project filename after relocation");
        string legacy=Path.Combine(root,"Legacy");Directory.CreateDirectory(legacy);
        File.WriteAllText(Path.Combine(legacy,"production.json"),"{\"Format\":\"odyssey.production\",\"Version\":1,\"ScriptName\":\"\",\"Clips\":[]}");
        var old=OdysseyLipSync.Application.ProductionWorkflow.Open(Path.Combine(legacy,"production.json"));old.ImportScript(script.Replace(target,moved),CancellationToken.None);old.AddAudio(new[]{audio.Replace(target,moved)},CancellationToken.None);
        Check(old.ScriptPath==Path.Combine(legacy,"screenplay.json")&&old.ClipPath(old.Manifest.Clips[0],"").StartsWith(Path.Combine(legacy,"Clips")),"legacy layout remains readable and writable");
    }
    private static void SpeechEnvelopeControls(string directory)
    {
        var settings=new CurveGenerationSettings{InWeight=.2,OutWeight=.4};settings.Vowels.InWeight=settings.Consonants.InWeight=.2;settings.Vowels.OutWeight=settings.Consonants.OutWeight=.4;settings.Vowels.Mode=FacialInterpolation.EaseIn;settings.Consonants.Mode=FacialInterpolation.EaseOut;
        Near(settings.Vowels.CreateCurve().Evaluate(.25),.015625,1e-12,"vowel curve uses generator evaluator");Near(settings.Consonants.CreateCurve().Evaluate(.25),.578125,1e-12,"consonant curve independent");
        var copy=settings.Copy();copy.Vowels.Mode=FacialInterpolation.Bezier;Check(settings.Vowels.Mode==FacialInterpolation.EaseIn&&!copy.Matches(settings),"nested speech settings deep copy and equality");
        copy.Vowels.OutSlope=double.NaN;Reject(delegate{copy.Validate();},"invalid vowel handle rejected");copy=settings.Copy();copy.Consonants.Mode=(FacialInterpolation)900;Reject(delegate{copy.Validate();},"invalid consonant mode rejected");
        Check(FacialAnimationGenerator.IsVowel("AH1")&&!FacialAnimationGenerator.IsVowel("SH"),"ARPABET classification includes stress");
        foreach(string symbol in new[]{"AA","F"}){
            var phones=new PhonemeResource();phones.Items.Add(new TimedPhoneme{Symbol=symbol,Start=.2,End=.5});
            var baseline=FacialAnimationGenerator.Generate(phones,60,1,null,.08,FacialInterpolation.Linear,new CurveGenerationSettings());
            var changed=FacialAnimationGenerator.Generate(phones,60,1,null,.08,FacialInterpolation.Linear,settings);
            string channel=symbol=="AA"?"jawOpen":"lowerLipBite";
            Check(Math.Abs(baseline.Evaluate(channel,.15)-changed.Evaluate(channel,.15))>.001,"speech envelope reaches actual generated "+symbol+" curve");
            if(symbol=="AA"){
                var optIn=settings.Copy();optIn.SmoothVowelEntry=true;
                Check(!settings.SmoothVowelEntry&&!settings.Matches(optIn),"vowel entry smoothing defaults off and participates in change detection");
                var smoothed=FacialAnimationGenerator.Generate(phones,60,1,null,.08,FacialInterpolation.Linear,optIn);
                Near(smoothed.Evaluate(channel,.15),baseline.Evaluate(channel,.15),1e-12,"explicit smoothing restores engine phrase entry");
                Check(PerformanceResourceSerializer.ReadAnimation(PerformanceResourceSerializer.WriteAnimation(smoothed)).GenerationSettings.SmoothVowelEntry,"vowel override persists in animation");
            }
            var unrelated=new CurveGenerationSettings();if(symbol=="AA")unrelated.Consonants.Mode=FacialInterpolation.Constant;else unrelated.Vowels.Mode=FacialInterpolation.Constant;
            var isolated=FacialAnimationGenerator.Generate(phones,60,1,null,.08,FacialInterpolation.Linear,unrelated);Near(isolated.Evaluate(channel,.15),baseline.Evaluate(channel,.15),1e-12,"other phoneme class does not alter "+symbol);
            var round=PerformanceResourceSerializer.ReadAnimation(PerformanceResourceSerializer.WriteAnimation(changed));Check(round.GenerationSettings.Matches(settings),"animation speech curves round trip");
        }
        using(var session=new OdysseyLipSync.Application.DocumentSession()){
            session.AddLine();var state=session.CaptureGenerationSettings();state.Settings=settings;session.CommitGenerationSettings(state);session.Save(Path.Combine(directory,"speech-curves.json"));Check(DialogueProjectSerializer.Load(Path.Combine(directory,"speech-curves.json")).GenerationSettings.Matches(settings),"project speech curves round trip");session.Undo();Check(session.Project.GenerationSettings.Vowels.Mode==FacialInterpolation.SmoothStep,"speech envelope undo");session.Redo();Check(session.Project.GenerationSettings.Matches(settings),"speech envelope redo");
            using(var setup=new OdysseyLipSync.Controls.FacialSetupControl(session)){
                setup.BindGeneration(60,.08,FacialInterpolation.Bezier,settings);Check(setup.GenerationSettings.Matches(settings),"all speech controls bind without losing data");
                var vowels=(OdysseyLipSync.Controls.SpeechCurveEditor)Field(setup,"vowels_");var consonants=(OdysseyLipSync.Controls.SpeechCurveEditor)Field(setup,"consonants_");int edits=0;setup.GenerationChanged+=delegate{edits++;};
                var opt=(WF.CheckBox)Field(setup,"smoothVowelEntry_");Check(!opt.Checked,"smoothing checkbox starts off");opt.Checked=true;
                Check(edits==1&&setup.GenerationSettings.SmoothVowelEntry&&setup.GenerationSettings.Vowels.Mode==FacialInterpolation.EaseIn,"opt-in preserves selected vowel mode");
                setup.BindGeneration(60,.08,FacialInterpolation.Bezier,settings);Check(!opt.Checked,"rebind restores project preference");edits=0;
                ((System.Windows.Forms.ComboBox)Field(vowels,"mode_")).SelectedIndex=(int)FacialInterpolation.EaseOut;Check(edits==1&&setup.GenerationSettings.Vowels.Mode==FacialInterpolation.EaseOut,"vowel control publishes generation change immediately");Near(((OdysseyLipSync.Controls.InterpolationPreview)Field(vowels,"preview_")).Curve.Evaluate(.25),.578125,1e-12,"visible vowel graph refreshes on edit");
                using(var host=new System.Windows.Forms.Form()){
                    host.ShowInTaskbar=false;host.StartPosition=System.Windows.Forms.FormStartPosition.Manual;host.Location=new System.Drawing.Point(-30000,-30000);host.ClientSize=new System.Drawing.Size(390,350);host.Controls.Add(vowels);host.Show();OdysseyLipSync.UI.OdysseyThemeManager.Apply(host);
                    foreach(var control in new[]{vowels,consonants}){host.Controls.Clear();host.Controls.Add(control);System.Windows.Forms.Application.DoEvents();using(var bitmap=new System.Drawing.Bitmap(host.Width,host.Height)){host.DrawToBitmap(bitmap,new System.Drawing.Rectangle(0,0,bitmap.Width,bitmap.Height));bitmap.Save(Path.Combine(directory,control==vowels?"vowel-curve.png":"consonant-curve.png"));}host.Controls.Remove(control);}
                }
                vowels.Dispose();consonants.Dispose();
            }
            var manifest=new OdysseyLipSync.Application.ProductionManifest();manifest.GenerationSettings=settings;using(var dialog=new OdysseyLipSync.Forms.AnimationGenerationForm(manifest,null,null))Check(dialog.Settings.Matches(settings),"generation dialog preserves speech controls");
        }
        var legacy=new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<CurveGenerationSettings>("{\"ReductionTolerance\":0.0025}");Check(legacy.Vowels.Mode==FacialInterpolation.SmoothStep&&legacy.Consonants.Mode==FacialInterpolation.SmoothStep,"older files retain default speech envelopes");
    }
    private static object Field(object target,string name){return target.GetType().GetField(name,System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Public).GetValue(target);}
    private static void WaitForKey(OdysseyLipSync.Controls.FacialSetupControl setup){var clock=System.Diagnostics.Stopwatch.StartNew();while(setup.IsBusy&&clock.ElapsedMilliseconds<3000){System.Windows.Forms.Application.DoEvents();Thread.Sleep(2);}System.Windows.Forms.Application.DoEvents();Check(!setup.IsBusy,"paired key worker completes");}
    private static void LinkedExpressionControls()
    {
        using(var session=new OdysseyLipSync.Application.DocumentSession())using(var host=new System.Windows.Forms.Form()){
            session.AddLine();session.SelectedLine.Animation=new FacialAnimation{Duration=1,DialogueId=session.SelectedLine.Id};session.SetAudio(new PcmAudio(8000,1,new float[8000]));session.Notify();session.Seek(.5);
            using(var setup=new OdysseyLipSync.Controls.FacialSetupControl(session)){
                host.ShowInTaskbar=false;host.StartPosition=System.Windows.Forms.FormStartPosition.Manual;host.Location=new System.Drawing.Point(-30000,-30000);host.Size=new System.Drawing.Size(400,800);host.Controls.Add(setup);host.Show();
                var sections=(System.Windows.Forms.FlowLayoutPanel)Field(setup,"sections_");foreach(System.Windows.Forms.Control group in sections.Controls)foreach(System.Windows.Forms.Control control in group.Controls){var b=control as System.Windows.Forms.Button;if(b!=null&&b.Text.EndsWith("Eyelids"))b.PerformClick();}
                object left=null;foreach(object row in (System.Collections.IEnumerable)Field(setup,"rows_"))if(((FacialLayerDefinition)Field(row,"Definition")).Id=="Eyelids_eyeBlinkL")left=row;
                var right=Field(left,"Pair");var l=(FacialLayerDefinition)Field(left,"Definition");var r=(FacialLayerDefinition)Field(right,"Definition");var link=(System.Windows.Forms.CheckBox)Field(left,"Link");var enabled=(System.Windows.Forms.CheckBox)Field(left,"Enabled");var slider=(OdysseyLipSync.Controls.OdysseyStrengthSlider)Field(left,"Slider");var other=(OdysseyLipSync.Controls.OdysseyStrengthSlider)Field(right,"Slider");
                enabled.Checked=true;link.Checked=true;slider.Value=65;var preview=setup.GetType().GetMethod("PreviewLayer",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);preview.Invoke(setup,new object[]{slider,EventArgs.Empty});Near(session.LayerPreview[l.WeightChannel],.3,1e-12,"linked left strength");Near(session.LayerPreview[r.WeightChannel],.3,1e-12,"linked right strength");Check(session.Animation.Curves.Count==0,"linked audition never writes keys");
                other.Value=42;preview.Invoke(setup,new object[]{other,EventArgs.Empty});Check(slider.Value==42,"either side drives linked pair");
                ((System.Windows.Forms.Button)Field(left,"Key")).PerformClick();WaitForKey(setup);Near(FacialLayerAuthoring.Strength(session.Animation,l,.5),0,0,"paired left key");Near(FacialLayerAuthoring.Strength(session.Animation,r,.5),0,0,"paired right key");Check(session.LayerPreview==null,"both auditions clear after paired key");session.Undo();Check(session.Animation.Curves.Count==0,"paired insertion undone as one operation");session.Redo();
                ((System.Windows.Forms.Button)Field(left,"Remove")).PerformClick();WaitForKey(setup);Check(!session.Animation.Curves.Find(c=>c.Channel==l.WeightChannel).Keys.Exists(k=>Math.Abs(k.Time-.5)<1e-8)&&!session.Animation.Curves.Find(c=>c.Channel==r.WeightChannel).Keys.Exists(k=>Math.Abs(k.Time-.5)<1e-8),"paired removal removes both sides");session.Undo();
                link.Checked=false;slider.Value=90;preview.Invoke(setup,new object[]{slider,EventArgs.Empty});Check(other.Value==42&&!session.LayerPreview.ContainsKey(r.WeightChannel),"unlink permits independent movement");link.Checked=true;
                session.Animation.Curves.Find(c=>c.Channel==r.WeightChannel).Locked=true;((System.Windows.Forms.Button)Field(left,"Key")).PerformClick();WaitForKey(setup);Near(FacialLayerAuthoring.Strength(session.Animation,l,.5),0,0,"locked opposite side rejects entire paired edit");
            }
        }
    }
    private static void AllPairedExpressionControls()
    {
        using(var session=new OdysseyLipSync.Application.DocumentSession()){
            session.AddLine();session.SelectedLine.Animation=new FacialAnimation{Duration=1,DialogueId=session.SelectedLine.Id};session.Notify();
            using(var setup=new OdysseyLipSync.Controls.FacialSetupControl(session)){
                var rows=(System.Collections.IEnumerable)Field(setup,"rows_");var groups=new HashSet<string>();int pairs=0;
                var preview=setup.GetType().GetMethod("PreviewLayer",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);
                foreach(object left in rows){
                    var definition=(FacialLayerDefinition)Field(left,"Definition");var right=Field(left,"Pair");if(right==null||!definition.Id.EndsWith("L",StringComparison.Ordinal))continue;
                    ++pairs;groups.Add(definition.Group);
                    foreach(object row in rows)row.GetType().GetField("Audition").SetValue(row,false);
                    var axis=(FacialControlDefinition)Field(left,"Control");var otherAxis=(FacialControlDefinition)Field(right,"Control");
                    var link=(System.Windows.Forms.CheckBox)Field(left,"Link");var enabled=(System.Windows.Forms.CheckBox)Field(left,"Enabled");
                    var slider=(OdysseyLipSync.Controls.OdysseyStrengthSlider)Field(left,"Slider");var other=(OdysseyLipSync.Controls.OdysseyStrengthSlider)Field(right,"Slider");
                    enabled.Checked=true;link.Checked=true;
                    foreach(int position in new[]{0,25,50,75,100})foreach(bool driveRight in new[]{false,true}){
                        var source=driveRight?other:slider;source.Value=position;preview.Invoke(setup,new object[]{source,EventArgs.Empty});
                        Check(slider.Value==position&&other.Value==position,definition.Id+" linked UI follows either side");
                        var values=MetaHumanFaceMap.EvaluatePreview(session.Animation,0,null,null,session.LayerPreview);
                        foreach(var endpoint in new[]{axis.Positive,axis.Negative})if(endpoint!=null)foreach(var pose in endpoint.Pose){
                            double expected=endpoint==axis.Positive?axis.PositiveStrength(position/100.0):axis.NegativeStrength(position/100.0);
                            string opposite=pose.Key.Substring(0,pose.Key.Length-1)+"R";
                            Near(values[pose.Key],expected,1e-8,definition.Id+" requested endpoint strength");Near(values[opposite],expected,1e-8,definition.Id+" equal paired FDS strength");
                        }
                    }
                    enabled.Checked=false;Near(session.LayerPreview[axis.Positive.WeightChannel],0,0,"paired disable left");Near(session.LayerPreview[otherAxis.Positive.WeightChannel],0,0,"paired disable right");
                    link.Checked=false;enabled.Checked=true;slider.Value=25;preview.Invoke(setup,new object[]{slider,EventArgs.Empty});Check(other.Value==100,"unlinked opposite slider stays independent");
                }
                Check(pairs>=15,"all paired expression rows audited");foreach(string group in new[]{"Eyes","Eyelids","Brows","Mouth","Cheek","Forehead"})Check(groups.Contains(group),group+" paired controls covered");
                Check(session.Animation.Curves.Count==0,"audition audit creates no animation keys");
            }
        }
    }
    private static void CenteredExpressionControls(string directory)
    {
        var controls=new List<FacialControlDefinition>(FacialLayerAuthoring.Controls);
        var covered=new HashSet<string>();
        foreach(var control in controls){Check(covered.Add(control.Positive.Id),"positive endpoint occurs once");if(control.Negative==null)continue;Check(covered.Add(control.Negative.Id),"negative endpoint occurs once");
            Near(control.PositiveStrength(.5),0,0,"center has no positive motion");Near(control.NegativeStrength(.5),0,0,"center has no negative motion");Near(control.NegativeStrength(0),1,0,"left endpoint full strength");Near(control.PositiveStrength(1),1,0,"right endpoint full strength");
            var sample=new FacialAnimation{Duration=1};FacialLayerAuthoring.SetControlKey(sample,control,0,0,true,FacialInterpolation.Linear);FacialLayerAuthoring.SetControlKey(sample,control,1,1,true,FacialInterpolation.Linear);
            var midpoint=MetaHumanFaceMap.EvaluatePreview(sample,.5,null,null);foreach(var pose in control.Positive.Pose)Near(midpoint[pose.Key],0,1e-8,"interpolation through center is neutral");foreach(var pose in control.Negative.Pose)Near(midpoint[pose.Key],0,1e-8,"opposing endpoint cancels through center");
        }
        Check(covered.Count==FacialLayerAuthoring.Definitions.Count,"every existing expression remains available");
        var head=controls.Find(c=>c.Positive.Id=="HeadDirection_Lookright");var neck=controls.Find(c=>c.Positive.Id=="HeadPosition_Right");var eye=controls.Find(c=>c.Positive.Id=="Eyes_eyeLookRightL");var jaw=controls.Find(c=>c.Positive.Id=="Jaw_jawOpen");
        var animation=new FacialAnimation{Duration=1};FacialLayerAuthoring.SetControlKey(animation,head,0,.9,true,FacialInterpolation.Linear);
        foreach(var curve in FacialLayerAuthoring.InfluenceCurves(head,neck,.25).Values)if(curve!=null)animation.Curves.Add(curve);
        foreach(var curve in FacialLayerAuthoring.InfluenceCurves(neck,eye,1).Values)if(curve!=null)animation.Curves.Add(curve);
        foreach(var curve in FacialLayerAuthoring.InfluenceCurves(neck,head,1).Values)if(curve!=null)animation.Curves.Add(curve);
        var values=MetaHumanFaceMap.EvaluatePreview(animation,0,null,null);Near(values["ODYSSEY_head_HeadPosition_Right"],.2,1e-8,"head drives neck by selected strength");Near(values["ODYSSEY_head_HeadDirection_Lookright"],.8,1e-8,"cycle cannot amplify head");Near(values["CTRL_expressions_eyeLookRightL"],0,0,"influence chains do not recursively propagate");
        var preview=new Dictionary<string,double>{{head.Positive.WeightChannel,0},{head.Negative.WeightChannel,1}};values=MetaHumanFaceMap.EvaluatePreview(animation,0,null,null,preview);Near(values["ODYSSEY_head_HeadPosition_Left"],.25,1e-8,"negative direction influences matching endpoint");
        var inverse=FacialLayerAuthoring.InfluenceCurves(head,neck,-.5);animation.Curves.RemoveAll(c=>inverse.ContainsKey(c.Channel));foreach(var curve in inverse.Values)if(curve!=null)animation.Curves.Add(curve);values=MetaHumanFaceMap.EvaluatePreview(animation,0,null,null);Near(values["ODYSSEY_head_HeadPosition_Left"],.4,1e-8,"negative strength reverses influence");
        var round=PerformanceResourceSerializer.ReadAnimation(PerformanceResourceSerializer.WriteAnimation(animation));var baked=MetaHumanFaceMap.BakePreview(round,null,CancellationToken.None);Near(baked.Evaluate("ODYSSEY_head_HeadPosition_Left",0),.4,1e-8,"saved influence survives native animation baking");
        Check(Odyssey.Classes.Systems.Dialogue.Export.UnrealCurveTableExporter.Write(baked,CancellationToken.None).Contains("ODYSSEY_head_HeadPosition_Left"),"influenced controls reach Unreal export");
        foreach(double invalid in new[]{double.NaN,double.PositiveInfinity,1.1})Reject(delegate{FacialLayerAuthoring.InfluenceCurves(head,neck,invalid);},"invalid influence rejected");Reject(delegate{FacialLayerAuthoring.InfluenceCurves(head,jaw,-.5);},"cannot reverse a one-way target");Reject(delegate{FacialLayerAuthoring.InfluenceCurves(head,head,1);},"self influence rejected");
        using(var session=new OdysseyLipSync.Application.DocumentSession()){
            session.AddLine();animation.DialogueId=session.SelectedLine.Id;session.SelectedLine.Animation=animation;session.Notify();var before=session.CaptureNamedCurves(FacialLayerAuthoring.InfluenceChannels(head,neck));session.CommitNamedCurves(before,FacialLayerAuthoring.InfluenceCurves(head,neck,0));Check(!session.Animation.Curves.Exists(c=>before.ContainsKey(c.Channel)),"disabling removes the selected influence");session.Undo();Near(MetaHumanFaceMap.EvaluatePreview(session.Animation,0,null,null)["ODYSSEY_head_HeadPosition_Left"],.4,1e-8,"influence undo");session.Redo();Check(!session.Animation.Curves.Exists(c=>before.ContainsKey(c.Channel)),"influence redo");
        }
    }
    private static void ImmediateDragFeedback(string directory)
    {
        var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
        using(var session=new OdysseyLipSync.Application.DocumentSession())using(var host=new System.Windows.Forms.Form()){
            session.AddLine();session.SelectedLine.Animation=new FacialAnimation{Duration=10,DialogueId=session.SelectedLine.Id};session.Notify();host.ShowInTaskbar=false;host.StartPosition=System.Windows.Forms.FormStartPosition.Manual;host.Location=new System.Drawing.Point(-30000,-30000);host.ClientSize=new System.Drawing.Size(900,600);host.Show();
            using(var setup=new OdysseyLipSync.Controls.FacialSetupControl(session)){
                host.Controls.Add(setup);var sections=(System.Windows.Forms.FlowLayoutPanel)Field(setup,"sections_");bool neck=false;foreach(System.Windows.Forms.Control group in sections.Controls)foreach(System.Windows.Forms.Control child in group.Controls){var button=child as System.Windows.Forms.Button;if(button==null)continue;if(button.Text.EndsWith("Neck Position"))neck=true;if(button.Text.EndsWith("Eyes"))button.PerformClick();}Check(neck,"neck position has the corrected visible label");
                object eye=null;foreach(object row in (System.Collections.IEnumerable)Field(setup,"rows_"))if(((FacialLayerDefinition)Field(row,"Definition")).Id=="Eyes_eyeLookRightL")eye=row;
                var slider=(OdysseyLipSync.Controls.OdysseyStrengthSlider)Field(eye,"Slider");var enabled=(System.Windows.Forms.CheckBox)Field(eye,"Enabled");var value=(System.Windows.Forms.Label)Field(eye,"Value");var area=(System.Windows.Forms.TableLayoutPanel)slider.Parent;
                Check(slider.Value==50&&slider.Centered,"directional slider starts centered");Check(area.GetColumn(value)>area.GetColumn(slider)&&area.GetRow(value)==area.GetRow(slider),"percentage sits on slider right");Check(area.GetColumn(enabled)<area.GetColumn(slider)&&area.GetRow(enabled)==area.GetRow(slider)&&enabled.Text=="","unlabelled checkbox precedes the slider");enabled.Checked=true;
                sections.ScrollControlIntoView(area.Parent.Parent);System.Windows.Forms.Application.DoEvents();int positions=0,previews=0,paints=0;EventHandler position=delegate{positions++;};EventHandler preview=delegate{previews++;};session.PositionChanged+=position;session.PreviewChanged+=preview;slider.Invalidated+=delegate{paints++;};
                var move=slider.GetType().GetMethod("MoveValue",flags);int initial=paints;move.Invoke(slider,new object[]{6});Check(paints>initial&&slider.Value==0&&value.Text=="0%","thumb and percentage update synchronously during drag");Near(session.LayerPreview["ODYSSEY_layer_Eyes_eyeLookLeftL"],1,0,"left endpoint drives left gaze");move.Invoke(slider,new object[]{slider.Width-6});Near(session.LayerPreview["ODYSSEY_layer_Eyes_eyeLookRightL"],1,0,"right endpoint drives right gaze");Check(positions==0&&previews==2,"slider audition does not refresh playback UI");session.PositionChanged-=position;session.PreviewChanged-=preview;
                slider.GetType().GetMethod("OnKeyDown",flags).Invoke(slider,new object[]{new System.Windows.Forms.KeyEventArgs(System.Windows.Forms.Keys.Home)});Check(slider.Value==50&&value.Text=="50%","Home restores neutral on a centered axis");
                using(var bitmap=new System.Drawing.Bitmap(setup.Width,setup.Height)){setup.DrawToBitmap(bitmap,setup.ClientRectangle);bitmap.Save(Path.Combine(directory,"centered-expression-controls.png"));}
                Exception dialogError=null;using(var timer=new System.Windows.Forms.Timer()){
                    timer.Interval=40;timer.Tick+=delegate{timer.Stop();System.Windows.Forms.Form dialog=null;try{
                        var targets=(System.Windows.Forms.ComboBox)Field(setup,"influenceTarget_");dialog=targets.FindForm();var options=(List<FacialControlDefinition>)targets.Tag;int index=options.FindIndex(c=>c.Positive.Id=="HeadPosition_Right");targets.SelectedIndex=index;
                        var amount=(System.Windows.Forms.NumericUpDown)Field(setup,"influenceAmount_");var active=(System.Windows.Forms.CheckBox)Field(setup,"influenceEnabled_");amount.Value=35;active.Checked=true;setup.GetType().GetMethod("SaveInfluence",flags).Invoke(setup,new object[]{null,EventArgs.Empty});
                        var source=(FacialControlDefinition)Field(eye,"Control");Near(session.Animation.Evaluate(FacialLayerAuthoring.InfluenceChannel(source.Positive,options[index].Positive),0),.35,1e-8,"influence dialog commits chosen amount");
                        using(var bitmap=new System.Drawing.Bitmap(dialog.Width,dialog.Height)){dialog.DrawToBitmap(bitmap,new System.Drawing.Rectangle(0,0,bitmap.Width,bitmap.Height));bitmap.Save(Path.Combine(directory,"expression-influence.png"));}
                        targets.SelectedIndex=index==0?1:0;targets.SelectedIndex=index;Check(active.Checked&&amount.Value==35,"selecting a saved influence restores controls");active.Checked=false;setup.GetType().GetMethod("SaveInfluence",flags).Invoke(setup,new object[]{null,EventArgs.Empty});Near(session.Animation.Evaluate(FacialLayerAuthoring.InfluenceChannel(source.Positive,options[index].Positive),0),0,0,"dialog disables influence");
                    }catch(Exception error){dialogError=error;}finally{if(dialog!=null)dialog.Close();}};
                    timer.Start();setup.GetType().GetMethod("ShowInfluence",flags).Invoke(setup,new object[]{slider,EventArgs.Empty});if(dialogError!=null)throw dialogError;
                }host.Controls.Remove(setup);
            }
            using(var timeline=new OdysseyLipSync.Controls.TimelineControl(session,"Audio",true))using(var graph=new OdysseyLipSync.Controls.AnimationGraphControl(session)){
                timeline.Dock=System.Windows.Forms.DockStyle.Top;timeline.Height=100;host.Controls.Add(graph);host.Controls.Add(timeline);timeline.BringToFront();System.Windows.Forms.Application.DoEvents();int wavePaints=0,graphPaints=0;timeline.Invalidated+=delegate{wavePaints++;};graph.Invalidated+=delegate{graphPaints++;};
                int w=wavePaints,g=graphPaints;session.Seek(2);Check(wavePaints>w&&graphPaints>g,"both playheads invalidate before seek returns");
                graph.GetType().GetField("master_",flags).SetValue(graph,true);var down=graph.GetType().GetMethod("OnMouseDown",flags);var move=graph.GetType().GetMethod("OnMouseMove",flags);var up=graph.GetType().GetMethod("OnMouseUp",flags);down.Invoke(graph,new object[]{new System.Windows.Forms.MouseEventArgs(System.Windows.Forms.MouseButtons.Left,1,300,150,0)});double first=session.Position;move.Invoke(graph,new object[]{new System.Windows.Forms.MouseEventArgs(System.Windows.Forms.MouseButtons.Left,0,500,150,0)});Check(session.Position>first,"master track keeps scrubbing while dragging");up.Invoke(graph,new object[]{new System.Windows.Forms.MouseEventArgs(System.Windows.Forms.MouseButtons.Left,1,500,150,0)});Check(!graph.Capture,"scrub releases mouse capture");host.Controls.Remove(graph);host.Controls.Remove(timeline);
            }
        }
    }
    private static void ChromeArtworkPresentation(string directory)
    {
        string previous=UI.OdysseyThemeManager.Preset;var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
        try{foreach(string theme in new[]{"Light","Dark"})using(var host=new WF.Form())using(var tip=new UI.OdysseyToolTip())using(var context=new UI.OdysseyContextMenu())
        {
            UI.OdysseyThemeManager.SetPreset(theme);host.ShowInTaskbar=false;host.StartPosition=WF.FormStartPosition.Manual;host.Location=new System.Drawing.Point(-30000,-30000);host.ClientSize=new System.Drawing.Size(820,260);
            var menu=new UI.OdysseyMenuBar();var file=new UI.OdysseyMenuItem("&File");var run=new UI.OdysseyMenuItem("&Run command"){ShortcutKeys=WF.Keys.Control|WF.Keys.K};int commands=0;run.Click+=delegate{commands++;};file.DropDownItems.Add(run);menu.Items.Add(file);menu.Items.Add("&Edit");host.Controls.Add(menu);host.MainMenuStrip=menu;
            var bar=new UI.OdysseyToolBar{Dock=WF.DockStyle.None,Location=new System.Drawing.Point(10,40),Width=790};var normal=new UI.OdysseyToolbarButton("Normal"){ToolTipText="A native toolbar tooltip"};var toggle=new UI.OdysseyToolbarButton("Checked"){CheckOnClick=true};var disabled=new UI.OdysseyToolbarButton("Disabled"){Enabled=false};var dropdown=new UI.OdysseyToolbarDropDownButton("Options");dropdown.DropDownItems.Add("Child option");bar.Items.AddRange(new WF.ToolStripItem[]{normal,toggle,disabled,new UI.OdysseyMenuSeparator(),dropdown});host.Controls.Add(bar);int toggles=0;toggle.CheckedChanged+=delegate{toggles++;};
            var overflow=new UI.OdysseyToolBar{Dock=WF.DockStyle.None,AutoSize=false,Height=38,Location=new System.Drawing.Point(10,85),Width=250};int overflowCommands=0;WF.ToolStripButton last=null;for(int i=0;i<8;i++){last=new UI.OdysseyToolbarButton("Action "+i);last.Click+=delegate{overflowCommands++;};overflow.Items.Add(last);}host.Controls.Add(overflow);
            var input=new UI.OdysseyTextBox{Text="Tooltip target",Location=new System.Drawing.Point(10,140),Width=250};host.Controls.Add(input);tip.InitialDelay=700;tip.ReshowDelay=120;tip.AutoPopDelay=4500;string text="Native tooltip text with & characters\r\nSecond line remains readable.";tip.SetToolTip(input,text);
            var status=new UI.OdysseyStatusBar();var ready=new UI.OdysseyStatusItem("Ready"){Spring=true,TextAlign=System.Drawing.ContentAlignment.MiddleLeft};var details=new UI.OdysseyStatusItem("Status details"){BorderSides=WF.ToolStripStatusLabelBorderSides.Left};status.Items.Add(ready);status.Items.Add(details);host.Controls.Add(status);
            var first=new UI.OdysseyMenuItem("First command");var check=new UI.OdysseyMenuItem("Checked command"){CheckOnClick=true,Checked=true};var unavailable=new UI.OdysseyMenuItem("Unavailable"){Enabled=false};var nested=new UI.OdysseyMenuItem("Submenu");nested.DropDownItems.Add("Nested command");context.Items.AddRange(new WF.ToolStripItem[]{first,check,unavailable,new UI.OdysseyMenuSeparator(),nested});input.ContextMenuStrip=context;
            UI.OdysseyThemeManager.Apply(host);host.Show();WF.Application.DoEvents();UI.OdysseyChromeArtwork.Attach(context);
            toggle.PerformClick();Check(toggle.Checked&&toggles==1,"toolbar check-on-click toggles exactly once");disabled.Click+=delegate{commands++;};disabled.PerformClick();Check(commands==0,"disabled toolbar command stays disabled");
            object[] keyArgs={WF.Message.Create(host.Handle,0,IntPtr.Zero,IntPtr.Zero),WF.Keys.Control|WF.Keys.K};typeof(WF.Form).GetMethod("ProcessCmdKey",flags).Invoke(host,keyArgs);Check(commands==1,"native menu keyboard shortcut dispatches once");
            normal.Select();Check(UI.OdysseyChromeArtwork.State(normal)=="Focused","keyboard-selected toolbar item receives focus artwork");Check(UI.OdysseyChromeArtwork.State(toggle)=="Selected","checked toolbar item receives selected artwork");
            Check(last.Placement==WF.ToolStripItemPlacement.Overflow,"native toolbar overflow placement retained");overflow.OverflowButton.DropDown.Opacity=0;overflow.OverflowButton.ShowDropDown();WF.Application.DoEvents();Check(overflow.OverflowButton.DropDown.Visible&&last.GetCurrentParent()==overflow.OverflowButton.DropDown,"native overflow opens populated menu");last.PerformClick();Check(overflowCommands==1,"overflow command dispatches exactly once");overflow.OverflowButton.HideDropDown();
            context.Opacity=0;context.Show(input,new System.Drawing.Point(0,input.Height));WF.Application.DoEvents();first.Select();typeof(WF.ToolStripDropDownMenu).GetMethod("ProcessDialogKey",flags).Invoke(context,new object[]{WF.Keys.Down});Check(check.Selected,"context keyboard navigation selects next enabled command");nested.Select();nested.DropDown.Opacity=0;typeof(WF.ToolStripDropDownMenu).GetMethod("ProcessDialogKey",flags).Invoke(context,new object[]{WF.Keys.Right});WF.Application.DoEvents();Check(nested.DropDown.Visible,"native keyboard opens submenu");nested.HideDropDown();
            int checkChanges=0;check.CheckedChanged+=delegate{checkChanges++;};check.PerformClick();Check(!check.Checked&&checkChanges==1,"context check command toggles once");context.Close();check.Checked=true;check.Select();
            Check(tip.OwnerDraw&&tip.GetToolTip(input)==text,"tooltip styling retains exact native text");Check(tip.InitialDelay==700&&tip.ReshowDelay==120&&tip.AutoPopDelay==4500,"tooltip styling retains timing settings");var ownedTip=(WF.ToolTip)typeof(WF.ToolStrip).GetProperty("ToolTip",flags).GetValue(bar,null);Check(ownedTip.OwnerDraw&&bar.ShowItemToolTips,"native ToolStrip tooltip is owner drawn without suppressing it");
            var popup=new WF.PopupEventArgs(input,input,false,new System.Drawing.Size(260,44));typeof(WF.ToolTip).GetMethod("OnPopup",flags).Invoke(tip,new object[]{popup});Check(popup.ToolTipSize.Width>=272&&popup.ToolTipSize.Height>=54,"tooltip layout reserves text padding");
            using(var sheet=new System.Drawing.Bitmap(1020,800))using(var g=System.Drawing.Graphics.FromImage(sheet)){
                g.Clear(UI.OdysseyThemeManager.Palette.Panel);host.DrawToBitmap(sheet,new System.Drawing.Rectangle(0,0,host.Width,host.Height));
                context.Size=context.GetPreferredSize(System.Drawing.Size.Empty);context.PerformLayout();using(var capture=new System.Drawing.Bitmap(context.Width,context.Height)){context.DrawToBitmap(capture,context.ClientRectangle);g.DrawImageUnscaled(capture,10,310);}
                var tipBounds=new System.Drawing.Rectangle(340,310,360,60);var args=new WF.DrawToolTipEventArgs(g,input,input,tipBounds,text,System.Drawing.Color.White,System.Drawing.Color.Black,host.Font);typeof(WF.ToolTip).GetMethod("OnDraw",flags).Invoke(tip,new object[]{args});Check(sheet.GetPixel(345,320).B>sheet.GetPixel(345,320).R,"tooltip paints supplied navy surface");
                string[] states={"Enabled","Disabled","Hovered","Focused","Selected"};for(int i=0;i<states.Length;i++){
                    int x=10+i*200;using(var brush=new System.Drawing.SolidBrush(UI.OdysseyThemeManager.Palette.Text))g.DrawString(states[i],host.Font,brush,x,500);
                    UI.OdysseyChromeArtwork.Surface(g,new System.Drawing.Rectangle(x,525,185,30),"MenuBarItem",states[i]);
                    UI.OdysseyChromeArtwork.Surface(g,new System.Drawing.Rectangle(x,565,185,30),"ContextMenuItem",states[i]);UI.OdysseyChromeArtwork.Symbol(g,new System.Drawing.Rectangle(x+166,573,8,14),"ContextSubmenuArrow",states[i],false,false);
                    UI.OdysseyChromeArtwork.Surface(g,new System.Drawing.Rectangle(x,605,75,40),"ToolbarButton",states[i]);UI.OdysseyChromeArtwork.Symbol(g,new System.Drawing.Rectangle(x+100,615,20,20),"ToolbarOverflow",states[i],false,false);
                    UI.OdysseyChromeArtwork.Surface(g,new System.Drawing.Rectangle(x,655,185,24),"StatusItem",states[i]);UI.OdysseyChromeArtwork.Symbol(g,new System.Drawing.Rectangle(x+150,692,16,16),"StatusResizeGrip",i==1?"Disabled":"Enabled",false,false);
                    UI.OdysseyChromeArtwork.Surface(g,new System.Drawing.Rectangle(x,720,185,50),i%2==0?"TooltipPointerTop":"TooltipPointerBottom",i==1?"Disabled":"Enabled");
                }
                sheet.Save(Path.Combine(directory,"chrome-controls-"+theme+".png"));
            }
            // Check the real native resize target remains available beneath the artwork.
            var hitPoint=status.PointToScreen(new System.Drawing.Point(status.Width-3,status.Height-3));var packed=new IntPtr((hitPoint.Y<<16)|(hitPoint.X&65535));int hit=ExplorerMessage(status.Handle,0x84,IntPtr.Zero,packed).ToInt32();var renderer=status.Renderer;status.Renderer=new WF.ToolStripProfessionalRenderer();int nativeHit=ExplorerMessage(status.Handle,0x84,IntPtr.Zero,packed).ToInt32();status.Renderer=renderer;Check(hit==nativeHit&&status.SizingGrip,"status grip artwork retains native hit testing");
            status.RightToLeft=WF.RightToLeft.Yes;Check(status.SizingGrip,"right-to-left status retains resize grip");
            bar.GetType().GetMethod("RecreateHandle",flags).Invoke(bar,null);Check(toggle.Checked&&bar.Items.Count==5,"toolbar handle recreation retains commands and checked state");
            bar.Enabled=menu.Enabled=status.Enabled=false;WF.Application.DoEvents();using(var bitmap=new System.Drawing.Bitmap(host.Width,host.Height)){host.DrawToBitmap(bitmap,new System.Drawing.Rectangle(System.Drawing.Point.Empty,host.Size));bitmap.Save(Path.Combine(directory,"chrome-disabled-"+theme+".png"));}
        }}finally{UI.OdysseyThemeManager.SetPreset(previous);}
    }
    private static int ProgressGreen(WF.Control control, out double center)
    {
        int count=0;long sum=0;
        using(var bitmap=new System.Drawing.Bitmap(control.Width,control.Height)){
            control.DrawToBitmap(bitmap,control.ClientRectangle);
            for(int x=0;x<bitmap.Width;x++)for(int y=0;y<bitmap.Height;y++){
                var color=bitmap.GetPixel(x,y);if(color.G>color.R+65&&color.G>color.B+35){count++;sum+=x;}
            }
        }
        center=count==0?0:(double)sum/count;return count;
    }
    private static void LayoutArtworkPresentation(string directory)
    {
        var previous=UI.OdysseyThemeManager.Preset;var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
        try {foreach(string theme in new[]{"Light","Dark"})using(var host=new WF.Form()){
            UI.OdysseyThemeManager.SetPreset(theme);host.ShowInTaskbar=false;host.StartPosition=WF.FormStartPosition.Manual;host.Location=new System.Drawing.Point(-30000,-30000);host.ClientSize=new System.Drawing.Size(800,440);
            var group=new UI.OdysseyGroupBox{Text="&Processing settings",TabIndex=0};group.SetBounds(10,10,320,110);host.Controls.Add(group);
            var input=new UI.OdysseyTextBox{Text="Editable group content",TabIndex=0};input.SetBounds(12,30,280,25);group.Controls.Add(input);
            var panel=new UI.OdysseyPanel{Tag="artwork-panel",Padding=new WF.Padding(2)};panel.SetBounds(345,10,440,110);host.Controls.Add(panel);panel.Controls.Add(new WF.Label{Text="Framed panel content",AutoSize=true,Location=new System.Drawing.Point(12,30)});
            var split=new UI.OdysseySplitContainer{Size=new System.Drawing.Size(775,150),SplitterDistance=280,SplitterWidth=6,Location=new System.Drawing.Point(10,135)};host.Controls.Add(split);split.Panel1.Controls.Add(new WF.Label{Text="Resize left / right",AutoSize=true});split.Panel2.Controls.Add(new UI.OdysseyTextBox{Text="Native splitter child",Dock=WF.DockStyle.Top});
            var progress=new UI.OdysseyProgressBar{Minimum=20,Maximum=120,Value=20,Style=WF.ProgressBarStyle.Continuous};progress.SetBounds(10,305,320,24);host.Controls.Add(progress);
            var status=new UI.OdysseyStatusBar();var stripProgress=new UI.OdysseyToolStripProgressBar{Minimum=0,Maximum=200,Value=100,Width=180};status.Items.Add(stripProgress);host.Controls.Add(status);
            UI.OdysseyThemeManager.Apply(host);host.Show();WF.Application.DoEvents();input.Focus();
            double center;Check(ProgressGreen(progress,out center)==0,"zero progress draws no fill for a nonzero minimum");progress.Value=70;int half=ProgressGreen(progress,out center);Check(half>100&&center<progress.Width*.4,"native halfway progress maps the supplied fill to its range");
            progress.Value=120;int full=ProgressGreen(progress,out center);Check(full>half*1.9&&full<half*2.1,"full progress has twice the halfway fill");progress.Step=-25;progress.PerformStep();Check(progress.Value==95,"native progress stepping preserved");progress.Increment(500);Check(progress.Value==120,"native progress increment clamps to maximum");
            Check(ProgressGreen(stripProgress.ProgressBar,out center)>100,"ToolStrip progress receives supplied fill");
            progress.Value=45;progress.RightToLeft=WF.RightToLeft.Yes;ProgressGreen(progress,out center);Check(center<progress.Width*.35,"right-to-left text alone retains left-to-right progress geometry");
            progress.RightToLeftLayout=true;ProgressGreen(progress,out center);Check(center>progress.Width*.65,"right-to-left progress fills from the right");
            progress.GetType().GetMethod("RecreateHandle",flags).Invoke(progress,null);ProgressGreen(progress,out center);Check(progress.Value==45&&center>progress.Width*.65,"mirrored progress remains right-aligned after handle recreation");progress.RightToLeft=WF.RightToLeft.No;progress.RightToLeftLayout=false;
            progress.GetType().GetMethod("RecreateHandle",flags).Invoke(progress,null);Check(progress.Value==45&&ProgressGreen(progress,out center)>0,"progress handle recreation retains value and artwork");
            using(var vertical=new UI.OdysseyProgressBar{Vertical=true,Minimum=20,Maximum=120,Value=45,RightToLeft=WF.RightToLeft.Yes,RightToLeftLayout=true}){
                vertical.SetBounds(750,305,24,100);host.Controls.Add(vertical);
                using(var pixels=new System.Drawing.Bitmap(vertical.Width,vertical.Height)){
                    vertical.DrawToBitmap(pixels,new System.Drawing.Rectangle(System.Drawing.Point.Empty,vertical.Size));int count=0;double total=0;
                    for(int verticalY=0;verticalY<pixels.Height;verticalY++)for(int verticalX=0;verticalX<pixels.Width;verticalX++){var color=pixels.GetPixel(verticalX,verticalY);if(color.G>100&&color.R<65&&color.B<145){count++;total+=verticalY;}}
                    Check(count>0&&total/count>vertical.Height*.65,"vertical progress keeps bottom-to-top fill in a mirrored layout");
                }
            }
            progress.Style=WF.ProgressBarStyle.Marquee;progress.MarqueeAnimationSpeed=30;WF.Application.DoEvents();double before;ProgressGreen(progress,out before);var watch=System.Diagnostics.Stopwatch.StartNew();while(watch.ElapsedMilliseconds<240){WF.Application.DoEvents();Thread.Sleep(5);}ProgressGreen(progress,out center);Check(Math.Abs(center-before)>12,"indeterminate indicator moves while native value stays unchanged");Check(progress.Value==45,"marquee never changes progress value");
            progress.Visible=false;WF.Application.DoEvents();int invalidations=0;progress.Invalidated+=delegate{invalidations++;};watch.Restart();while(watch.ElapsedMilliseconds<120){WF.Application.DoEvents();Thread.Sleep(5);}Check(invalidations==0,"hidden marquee stops artwork animation");progress.Visible=true;progress.Style=WF.ProgressBarStyle.Continuous;progress.Value=70;
            int start=split.SplitterDistance;int moved=0;split.SplitterMoved+=delegate{moved++;};int x=split.SplitterRectangle.X+2;int y=60;
            typeof(WF.SplitContainer).GetMethod("OnMouseDown",flags).Invoke(split,new object[]{new WF.MouseEventArgs(WF.MouseButtons.Left,1,x,y,0)});
            typeof(WF.SplitContainer).GetMethod("OnMouseMove",flags).Invoke(split,new object[]{new WF.MouseEventArgs(WF.MouseButtons.Left,0,x+45,y,0)});
            typeof(WF.SplitContainer).GetMethod("OnMouseUp",flags).Invoke(split,new object[]{new WF.MouseEventArgs(WF.MouseButtons.Left,1,x+45,y,0)});
            Check(split.SplitterDistance>start&&moved>0,"native splitter drag still resizes panels and raises movement event");Check(!split.Capture,"native splitter releases drag capture");
            split.Panel1Collapsed=true;Check(split.Panel2.Width==split.ClientSize.Width,"collapsed panel removes splitter space");split.Panel1Collapsed=false;
            input.Focus();input.SelectAll();input.SelectedText="Preserved editing";Check(input.Text=="Preserved editing"&&group.ContainsFocus,"group frame preserves child focus and editing");group.Text="A much longer group caption that is measured";
            using(var sheet=new System.Drawing.Bitmap(1000,760))using(var g=System.Drawing.Graphics.FromImage(sheet)){
                g.Clear(UI.OdysseyThemeManager.Palette.Panel);host.DrawToBitmap(sheet,new System.Drawing.Rectangle(0,0,host.Width,host.Height));
                string[] states={"Enabled","Disabled","Hovered","Focused","Dragging"};for(int i=0;i<states.Length;i++){
                    int px=10+i*195;using(var brush=new System.Drawing.SolidBrush(UI.OdysseyThemeManager.Palette.Text))g.DrawString(states[i],host.Font,brush,px,490);
                    if(i<4){UI.OdysseyLayoutArtwork.Frame(g,new System.Drawing.Rectangle(px,515,180,65),"GroupBox",states[i]);UI.OdysseyLayoutArtwork.Frame(g,new System.Drawing.Rectangle(px,590,180,65),"Panel",states[i]);}
                    UI.OdysseyLayoutArtwork.Splitter(g,new System.Drawing.Rectangle(px,670,180,8),false,states[i]);UI.OdysseyLayoutArtwork.Splitter(g,new System.Drawing.Rectangle(px+182,515,6,140),true,states[i]);
                    UI.OdysseyLayoutArtwork.Progress(g,new System.Drawing.Rectangle(px,695,180,22),false,i!=1,0,100,i==0?0:i==1?50:100,i==3,.4,false);
                    UI.OdysseyLayoutArtwork.Separator(g,new System.Drawing.Rectangle(px,730,180,4),false,i!=1);
                }
                UI.OdysseyLayoutArtwork.Progress(g,new System.Drawing.Rectangle(835,40,24,300),true,true,0,100,50,false,0,false);
                UI.OdysseyLayoutArtwork.Progress(g,new System.Drawing.Rectangle(880,40,24,300),true,false,0,100,50,true,.4,false);
                sheet.Save(Path.Combine(directory,"layout-controls-"+theme+".png"));
            }
            progress.Enabled=false;group.Enabled=false;split.Enabled=false;panel.Enabled=false;WF.Application.DoEvents();Check(!input.Enabled,"disabled group propagates native child state");
            using(var disabled=new System.Drawing.Bitmap(host.Width,host.Height)){host.DrawToBitmap(disabled,new System.Drawing.Rectangle(System.Drawing.Point.Empty,host.Size));disabled.Save(Path.Combine(directory,"layout-disabled-"+theme+".png"));}
        }}finally{UI.OdysseyThemeManager.SetPreset(previous);}
    }
    private static void NavigationArtworkPresentation(string directory)
    {
        var previous=UI.OdysseyThemeManager.Preset;var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
        try {
            foreach(string theme in new[]{"Light","Dark"})
            using(var host=new WF.Form())using(var sheet=new System.Drawing.Bitmap(1000,620))using(var graphics=System.Drawing.Graphics.FromImage(sheet))
            {
                UI.OdysseyThemeManager.SetPreset(theme);host.ShowInTaskbar=false;host.StartPosition=WF.FormStartPosition.Manual;host.Location=new System.Drawing.Point(-30000,-30000);host.ClientSize=new System.Drawing.Size(980,400);
                var tree=new UI.OdysseyTreeView{Dock=WF.DockStyle.None,CheckBoxes=true};tree.SetBounds(10,10,230,160);host.Controls.Add(tree);var root=tree.Nodes.Add("Animation controls");var child=root.Nodes.Add("Jaw open");child.Tag="jaw";child.ForeColor=System.Drawing.Color.Orange;root.Nodes.Add("Eye blink");root.Expand();
                var list=new UI.OdysseyListView{View=WF.View.Details,FullRowSelect=true,HideSelection=false,MultiSelect=true};list.SetBounds(250,10,330,160);host.Controls.Add(list);list.Columns.Add("Character",110);list.Columns.Add("Dialogue",210);list.Items.Add(new WF.ListViewItem(new[]{"Beta","Second line"}));list.Items.Add(new WF.ListViewItem(new[]{"Alpha","First line"}));
                var tabs=new UI.OdysseyTabControl{Dock=WF.DockStyle.None,AnimationEditorIcons=true};tabs.SetBounds(10,195,570,150);host.Controls.Add(tabs);tabs.TabPages.Add("Dope Sheet");tabs.TabPages.Add("Curve Editor");tabs.TabPages.Add("Phonemes");
                var grid=new UI.OdysseyDataGrid{Dock=WF.DockStyle.None,ReadOnly=false};grid.SetBounds(600,10,370,335);host.Controls.Add(grid);grid.Columns.Add("Name","Control");grid.Columns.Add(new WF.DataGridViewCheckBoxColumn{Name="Active",HeaderText="Active"});grid.Rows.Add("Beta",false);grid.Rows.Add("Alpha",true);
                UI.OdysseyThemeManager.Apply(host);host.Show();WF.Application.DoEvents();tree.SelectedNode=root;tree.Focus();
                ExplorerMessage(tree.Handle,0x100,new IntPtr((int)WF.Keys.Left),IntPtr.Zero);Check(!root.IsExpanded,"tree Left collapses native hierarchy");ExplorerMessage(tree.Handle,0x100,new IntPtr((int)WF.Keys.Right),IntPtr.Zero);Check(root.IsExpanded,"tree Right expands native hierarchy");
                tree.SelectedNode=child;int checks=0;tree.AfterCheck+=delegate{checks++;};var checkPoint=new System.Drawing.Point(child.Bounds.X-tree.StateImageList.ImageSize.Width/2,child.Bounds.Y+tree.ItemHeight/2);
                Check((tree.HitTest(checkPoint).Location&WF.TreeViewHitTestLocations.StateImage)!=0,"drawn checkbox stays on native checkbox hit target");
                var point=new IntPtr((checkPoint.Y<<16)|(checkPoint.X&65535));PostExplorerMessage(tree.Handle,0x201,new IntPtr(1),point);PostExplorerMessage(tree.Handle,0x202,IntPtr.Zero,point);WF.Application.DoEvents();Check(child.Checked&&checks==1,"tree checkbox click changes state exactly once");
                int arrowX=root.Bounds.X-tree.StateImageList.ImageSize.Width-tree.Indent/2;Check((tree.HitTest(arrowX,root.Bounds.Y+tree.ItemHeight/2).Location&WF.TreeViewHitTestLocations.PlusMinus)!=0,"tree expander remains on native hit target beside checkboxes");
                tree.GetType().GetMethod("RecreateHandle",flags).Invoke(tree,null);Check(child.Checked&&tree.SelectedNode==child,"tree handle recreation preserves checked selection: checked="+child.Checked+", selected="+(tree.SelectedNode==null?"null":tree.SelectedNode.Text));
                tree.SelectedNode=root;int rowSelections=0;WF.TreeViewAction rowAction=WF.TreeViewAction.Unknown;tree.AfterSelect+=delegate(object sender,WF.TreeViewEventArgs e){rowSelections++;rowAction=e.Action;};
                var blank=new System.Drawing.Point(tree.ClientSize.Width-8,child.Bounds.Y+tree.ItemHeight/2);
                Check((tree.HitTest(blank).Location&WF.TreeViewHitTestLocations.RightOfLabel)!=0,"full row test clicks beyond the native text label");
                var blankClick=new IntPtr((blank.Y<<16)|(blank.X&65535));ExplorerMessage(tree.Handle,0x201,new IntPtr(1),blankClick);ExplorerMessage(tree.Handle,0x202,IntPtr.Zero,blankClick);
                Check(tree.SelectedNode==child&&rowSelections==1&&rowAction==WF.TreeViewAction.ByMouse&&tree.ShowLines,"painted full row selects once by mouse while native connector lines remain enabled");
                WF.TreeViewCancelEventHandler cancelRow=delegate(object sender,WF.TreeViewCancelEventArgs e){if(e.Node==root)e.Cancel=true;};tree.BeforeSelect+=cancelRow;
                blankClick=new IntPtr(((root.Bounds.Y+tree.ItemHeight/2)<<16)|(blank.X&65535));ExplorerMessage(tree.Handle,0x201,new IntPtr(1),blankClick);ExplorerMessage(tree.Handle,0x202,IntPtr.Zero,blankClick);tree.BeforeSelect-=cancelRow;
                Check(tree.SelectedNode==child&&rowSelections==1&&child.Checked&&root.IsExpanded,"full-row selection respects cancellation without changing checkbox or expansion state");
                list.Sorting=WF.SortOrder.Ascending;Check(list.Items[0].Text=="Alpha","list native ascending sort retained");list.Sorting=WF.SortOrder.Descending;Check(list.Items[0].Text=="Beta","list native descending sort retained");
                list.Focus();list.Items[0].Selected=true;list.Items[0].Focused=true;ExplorerMessage(list.Handle,0x100,new IntPtr((int)WF.Keys.Down),IntPtr.Zero);Check(list.SelectedItems.Count==1&&list.Items[1].Selected,"list native keyboard navigation retained");list.Items[0].Selected=true;Check(list.SelectedItems.Count==2,"list multiple selection retained");
                list.Columns[1].Width=180;Check(list.Columns[1].Width==180,"list columns retain resize geometry");list.GetType().GetMethod("RecreateHandle",flags).Invoke(list,null);Check(list.Items.Count==2&&list.Columns.Count==2,"list handle recreation preserves data and columns");
                grid.GetType().GetMethod("OnColumnHeaderMouseClick",flags).Invoke(grid,new object[]{new WF.DataGridViewCellMouseEventArgs(0,-1,5,5,new WF.MouseEventArgs(WF.MouseButtons.Left,1,5,5,0))});Check((string)grid.Rows[0].Cells[0].Value=="Alpha"&&grid.Columns[0].HeaderCell.SortGlyphDirection==WF.SortOrder.Ascending,"grid sort glyph reflects actual ascending order");
                grid.GetType().GetMethod("OnColumnHeaderMouseClick",flags).Invoke(grid,new object[]{new WF.DataGridViewCellMouseEventArgs(0,-1,5,5,new WF.MouseEventArgs(WF.MouseButtons.Left,1,5,5,0))});Check((string)grid.Rows[0].Cells[0].Value=="Beta"&&grid.Columns[0].HeaderCell.SortGlyphDirection==WF.SortOrder.Descending,"grid sort glyph reflects actual descending order");
                grid.CurrentCell=grid.Rows[0].Cells[0];grid.BeginEdit(false);((WF.TextBox)grid.EditingControl).Text="Edited control";grid.EndEdit();Check((string)grid.Rows[0].Cells[0].Value=="Edited control","grid native edit commits under row artwork");
                var bounds=(System.Drawing.Rectangle)tabs.GetType().GetMethod("TabBounds",flags).Invoke(tabs,new object[]{1});int selections=0;tabs.SelectedIndexChanged+=delegate{selections++;};tabs.GetType().GetMethod("OnMouseDown",flags).Invoke(tabs,new object[]{new WF.MouseEventArgs(WF.MouseButtons.Left,1,bounds.X+bounds.Width/2,12,0)});Check(tabs.SelectedIndex==1&&selections==1,"supplied tab header retains click selection and one event");
                // Real HWND input must agree with the custom measured headers, not the native tab rectangles.
                tabs.TabPages[0].Text="A";tabs.TabPages[1].Text="A much wider custom header";tabs.TabPages[2].Text="Third";tabs.SelectedIndex=0;selections=0;
                var actual=tabs.GetHeaderHitBounds(1);Check(!actual.IsEmpty,"visible tab exposes its actual component hit rectangle");
                var clickPoint=new IntPtr(((actual.Top+actual.Height/2)<<16)|((actual.Left+actual.Width/2)&65535));
                ExplorerMessage(tabs.Handle,0x201,new IntPtr(1),clickPoint);ExplorerMessage(tabs.Handle,0x202,IntPtr.Zero,clickPoint);
                Check(tabs.SelectedIndex==1&&selections==1&&!tabs.Capture,"real unequal-width header click selects exactly once and releases capture");
                int mouseDown=0,mouseUp=0,clicks=0;tabs.MouseDown+=delegate{mouseDown++;};tabs.MouseUp+=delegate{mouseUp++;};tabs.Click+=delegate{clicks++;};
                ExplorerMessage(tabs.Handle,0x201,new IntPtr(1),clickPoint);ExplorerMessage(tabs.Handle,0x202,IntPtr.Zero,clickPoint);
                Check(mouseDown==1&&mouseUp==1&&clicks==1&&selections==1,"owned header input preserves mouse events without duplicate selection");
                tabs.Width=190;tabs.SelectedIndex=0;selections=0;clickPoint=new IntPtr((12<<16)|(tabs.Width-1));
                var nativeOverflow=FindNativeChild(tabs.Handle,IntPtr.Zero,"msctls_updown32",null);Check(nativeOverflow==IntPtr.Zero||!IsWindowVisible(nativeOverflow),"native tab overflow cannot cover the owned overflow component");
                var hitWindow=ChildWindowFromPointEx(tabs.Handle,new System.Drawing.Point(tabs.Width-1,12),7);Check(hitWindow==tabs.Handle,"actual child-window hit routing reaches the custom overflow owner");
                ExplorerMessage(tabs.Handle,0x201,new IntPtr(1),clickPoint);ExplorerMessage(tabs.Handle,0x202,IntPtr.Zero,clickPoint);
                Check(tabs.SelectedIndex==1&&selections==1,"rightmost overflow pixel advances one custom tab");
                tabs.Enabled=false;ExplorerMessage(tabs.Handle,0x201,new IntPtr(1),clickPoint);ExplorerMessage(tabs.Handle,0x202,IntPtr.Zero,clickPoint);
                Check(tabs.SelectedIndex==1&&selections==1&&!tabs.Capture,"disabled header and overflow ignore native mouse input");tabs.Enabled=true;tabs.Width=570;
                tabs.TabPages[0].Text="Dope Sheet";tabs.TabPages[1].Text="Curve Editor";tabs.TabPages[2].Text="Phonemes";
                Check(tabs.GetType().GetMethod("TabIcon",flags).Invoke(tabs,new object[]{1})!=null,"editor tab artwork preserved");tabs.Width=190;tabs.SelectedIndex=2;Check(tabs.SelectedIndex==2,"tab overflow keeps selected page reachable");tabs.Width=570;
                Check(tabs.SelectedIndex==2&&!tabs.GetHeaderHitBounds(0).IsEmpty&&!tabs.GetHeaderHitBounds(2).IsEmpty,"widening a scrolled tab strip restores every fitting header without changing selection");tabs.SelectedIndex=0;
                graphics.Clear(UI.OdysseyThemeManager.Palette.Panel);host.DrawToBitmap(sheet,new System.Drawing.Rectangle(0,0,980,380));
                string[] states={"Enabled","Focused","Hovered","Selected","Disabled"};for(int i=0;i<states.Length;i++){
                    int x=10+i*195;using(var brush=new System.Drawing.SolidBrush(UI.OdysseyThemeManager.Palette.Text))graphics.DrawString(states[i],host.Font,brush,x,390);
                    UI.OdysseyNavigationArtwork.Header(graphics,new System.Drawing.Rectangle(x,415,180,28),"Column",host.Font,states[i],WF.SortOrder.Ascending,WF.HorizontalAlignment.Left);
                    UI.OdysseyNavigationArtwork.Surface(graphics,new System.Drawing.Rectangle(x,453,180,28),"TabHeader",states[i]);
                    UI.OdysseyNavigationArtwork.Surface(graphics,new System.Drawing.Rectangle(x,491,180,26),"ListRow",states[i]);
                    UI.OdysseyNavigationArtwork.Surface(graphics,new System.Drawing.Rectangle(x,527,180,26),"TreeNode",states[i]);
                    UI.OdysseyNavigationArtwork.Symbol(graphics,new System.Drawing.Rectangle(x+8,563,14,14),"TreeExpander",false,states[i]);UI.OdysseyNavigationArtwork.Symbol(graphics,new System.Drawing.Rectangle(x+40,563,14,14),"TreeExpander",true,states[i]);
                    UI.OdysseyNavigationArtwork.Symbol(graphics,new System.Drawing.Rectangle(x+75,563,14,14),"SortIndicator",true,states[i]=="Hovered"?"Selected":states[i]);
                }
                sheet.Save(Path.Combine(directory,"navigation-controls-"+theme+".png"));
                tree.Enabled=list.Enabled=tabs.Enabled=grid.Enabled=false;WF.Application.DoEvents();
                Check(grid.DefaultCellStyle.SelectionForeColor==UI.OdysseyThemeManager.Palette.DisabledText,"disabled selected grid rows keep readable text");
                using(var disabled=new System.Drawing.Bitmap(host.Width,host.Height)){host.DrawToBitmap(disabled,new System.Drawing.Rectangle(System.Drawing.Point.Empty,host.Size));disabled.Save(Path.Combine(directory,"navigation-disabled-"+theme+".png"));}
            }
        }finally{UI.OdysseyThemeManager.SetPreset(previous);}
    }
    private static void StandardArtworkPresentation(string directory)
    {
        var previous=UI.OdysseyThemeManager.Preset;
        var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
        try {
            foreach(string theme in new[]{"Light","Dark"})
            using(var host=new WF.Form())using(var sheet=new System.Drawing.Bitmap(820,510))using(var graphics=System.Drawing.Graphics.FromImage(sheet))
            {
                UI.OdysseyThemeManager.SetPreset(theme);host.ShowInTaskbar=false;host.StartPosition=WF.FormStartPosition.Manual;host.Location=new System.Drawing.Point(-30000,-30000);host.ClientSize=new System.Drawing.Size(800,480);
                var button=new UI.OdysseyButton{Text="Standard action"};button.SetBounds(10,10,180,30);host.Controls.Add(button);
                var text=new UI.OdysseyTextBox{Text="Editable value",HideSelection=false};text.SetBounds(10,55,220,24);host.Controls.Add(text);
                var multi=new UI.OdysseyTextBox{Multiline=true,ScrollBars=WF.ScrollBars.Both,WordWrap=false,Text="First line\r\nSecond line\r\nThird line"};multi.SetBounds(10,95,220,90);host.Controls.Add(multi);
                var list=new UI.OdysseyListBox{IntegralHeight=false,DataSource=new[]{"First item","Second item","Third item","Fourth item"}};list.SetBounds(250,10,220,140);host.Controls.Add(list);
                var custom=new UI.OdysseyListBox{DrawMode=WF.DrawMode.OwnerDrawFixed,ItemHeight=26};custom.Items.Add("Custom row");custom.SetBounds(500,10,200,90);host.Controls.Add(custom);int customDraws=0;custom.DrawItem+=delegate(object sender,WF.DrawItemEventArgs e){customDraws++;var color=UI.OdysseyStandardArtwork.ListItem(custom,e);WF.TextRenderer.DrawText(e.Graphics,"Custom row",custom.Font,e.Bounds,color);};
                var rich=new UI.OdysseyRichTextBox{Text="Formatted screenplay"};rich.SetBounds(500,110,220,70);host.Controls.Add(rich);
                UI.OdysseyThemeManager.Apply(host);rich.Select(0,9);rich.SelectionColor=System.Drawing.Color.Purple;string formatted=rich.Rtf;
                host.Show();button.Focus();WF.Application.DoEvents();graphics.Clear(UI.OdysseyThemeManager.Palette.Panel);
                Action<WF.Control,int,int> capture=delegate(WF.Control control,int x,int y){using(var bitmap=new System.Drawing.Bitmap(control.Width,control.Height)){control.DrawToBitmap(bitmap,new System.Drawing.Rectangle(System.Drawing.Point.Empty,control.Size));graphics.DrawImageUnscaled(bitmap,x,y);}};
                int clicks=0;button.Click+=delegate{clicks++;};button.PerformClick();button.Enabled=false;button.PerformClick();Check(clicks==1,"standard button preserves enabled/disabled click behavior");button.Enabled=true;
                text.Focus();text.Select(0,8);ExplorerMessage(text.Handle,0x102,new IntPtr((int)'X'),IntPtr.Zero);Check(text.Text=="X value","native typing replaces actual text selection");Check(text.CanUndo,"native edit undo retained");text.Undo();Check(text.Text=="Editable value","native undo restores original text");
                text.Select(0,8);Check(text.SelectedText=="Editable","native selected text remains available");text.ReadOnly=true;ExplorerMessage(text.Handle,0x102,new IntPtr((int)'Y'),IntPtr.Zero);Check(text.Text=="Editable value","read-only fields reject typing");text.ReadOnly=false;
                text.GetType().GetMethod("RecreateHandle",flags).Invoke(text,null);Check(text.Text=="Editable value","text survives handle recreation");
                list.Focus();list.SelectedIndex=0;int changes=0;list.SelectedIndexChanged+=delegate{changes++;};ExplorerMessage(list.Handle,0x100,new IntPtr((int)WF.Keys.Down),IntPtr.Zero);Check(list.SelectedIndex==1&&changes==1,"list native keyboard selects once");Check((string)list.SelectedItem=="Second item","list data binding retained");
                list.SelectionMode=WF.SelectionMode.MultiExtended;list.SetSelected(0,true);list.SetSelected(2,true);Check(list.SelectedIndices.Contains(0)&&list.SelectedIndices.Contains(2),"list multiple selection retained");list.SelectionMode=WF.SelectionMode.One;list.SelectedIndex=1;
                list.GetType().GetMethod("RecreateHandle",flags).Invoke(list,null);Check(list.SelectedIndex==1,"list survives handle recreation");
                Check(custom.DrawMode==WF.DrawMode.OwnerDrawFixed&&custom.ItemHeight==UI.OdysseyThemeManager.Scale(custom,UI.OdysseyControlSettings.Current.RowHeight),"custom list retains owner drawing and follows configured row height");capture(custom,500,10);Check(customDraws>0,"custom list content still draws");
                Check(rich.Rtf==formatted,"standard frame does not alter screenplay formatting");Check(text.BackColor==UI.OdysseyThemeManager.Palette.Panel&&list.ForeColor==UI.OdysseyThemeManager.Palette.Text,"standard fields preserve theme colors in "+theme);
                capture(list,250,10);capture(multi,10,100);capture(rich,500,110);text.Focus();text.Select(0,8);capture(text,10,60);capture(button,10,10);
                string[] states={"Enabled","Focused","Hovered","Selected","Disabled"};
                for(int i=0;i<states.Length;i++){
                    int x=10+i*160;WF.TextRenderer.DrawText(graphics,states[i],host.Font,new System.Drawing.Rectangle(x,215,150,22),UI.OdysseyThemeManager.Palette.Text);
                    UI.OdysseyStandardArtwork.Surface(graphics,new System.Drawing.Rectangle(x,245,145,30),"Button",states[i]);
                    UI.OdysseyStandardArtwork.Surface(graphics,new System.Drawing.Rectangle(x,285,145,27),"TextBox",states[i]);
                    UI.OdysseyStandardArtwork.Surface(graphics,new System.Drawing.Rectangle(x,325,145,90),"ListBox",states[i]);
                    UI.OdysseyStandardArtwork.Surface(graphics,new System.Drawing.Rectangle(x,435,145,25),"ListItem",states[i]);
                }
                foreach(string name in new[]{"TextCaret","TextCaretOnSelection","TextSelectionFill"})Check(UI.OdysseyIconRegistry.GetStandardComponent("TextComponents",name)!=null,"reusable text component packaged: "+name);
                sheet.Save(Path.Combine(directory,"standard-controls-"+theme+".png"));
            }
        }finally{UI.OdysseyThemeManager.SetPreset(previous);}
    }
    private static void FieldArtworkPresentation(string directory)
    {
        var previous=UI.OdysseyThemeManager.Preset;
        try {
            foreach(string theme in new[]{"Light","Dark"})
            using(var host=new WF.Form())using(var sheet=new System.Drawing.Bitmap(700,330))using(var graphics=System.Drawing.Graphics.FromImage(sheet))
            using(var menu=new UI.OdysseyContextMenu())
            {
                UI.OdysseyThemeManager.SetPreset(theme);host.ShowInTaskbar=false;host.StartPosition=WF.FormStartPosition.Manual;host.Location=new System.Drawing.Point(-30000,-30000);host.ClientSize=new System.Drawing.Size(700,400);
                var combo=new UI.OdysseyComboBox{DropDownStyle=WF.ComboBoxStyle.DropDownList,DataSource=new[]{"Character A","Character B","Character C"}};combo.SetBounds(0,0,200,24);host.Controls.Add(combo);
                var number=new UI.OdysseyNumericUpDown{Minimum=-1,Maximum=1,Increment=.25m,DecimalPlaces=2,Value=.5m};number.SetBounds(210,0,120,24);host.Controls.Add(number);
                var editable=new UI.OdysseyComboBox{DropDownStyle=WF.ComboBoxStyle.DropDown,Text="Editable value"};editable.SetBounds(0,80,200,24);editable.Items.Add("Choice");host.Controls.Add(editable);
                var focus=new UI.OdysseyButton();focus.SetBounds(600,350,80,25);host.Controls.Add(focus);UI.OdysseyThemeManager.Apply(host);host.Show();focus.Focus();WF.Application.DoEvents();graphics.Clear(UI.OdysseyThemeManager.Palette.Panel);
                for(int state=0;state<3;state++){
                    combo.Enabled=number.Enabled=state!=2;focus.Focus();if(state==1)combo.Focus();
                    using(var bitmap=new System.Drawing.Bitmap(combo.Width,combo.Height)){combo.DrawToBitmap(bitmap,combo.ClientRectangle);graphics.DrawImageUnscaled(bitmap,140,18+state*48);}
                    if(state==1)number.Focus();
                    using(var bitmap=new System.Drawing.Bitmap(number.Width,number.Height)){number.DrawToBitmap(bitmap,number.ClientRectangle);graphics.DrawImageUnscaled(bitmap,370,18+state*48);}
                    using(var brush=new System.Drawing.SolidBrush(UI.OdysseyThemeManager.Palette.Text))graphics.DrawString(state==0?"Enabled":state==1?"Selected / focused":"Disabled",host.Font,brush,8,22+state*48);
                }
                using(var bitmap=new System.Drawing.Bitmap(editable.Width,editable.Height)){
                    editable.DrawToBitmap(bitmap,editable.ClientRectangle);graphics.DrawImageUnscaled(bitmap,140,166);
                    Check(bitmap.GetPixel(editable.ButtonBounds.Left-12,editable.Height/2).ToArgb()==UI.OdysseyThemeManager.Palette.Panel.ToArgb(),"editable combo native editor capture retains the themed background in "+theme);
                    int ink=0;var foreground=UI.OdysseyThemeManager.Palette.Text;for(int editY=4;editY<editable.Height-4;editY++)for(int editX=6;editX<100;editX++){
                        var pixel=bitmap.GetPixel(editX,editY);if(Math.Abs(pixel.R-foreground.R)<45&&Math.Abs(pixel.G-foreground.G)<45&&Math.Abs(pixel.B-foreground.B)<45)ink++;
                    }
                    Check(ink>10,"editable combo capture includes its native edit text in "+theme);
                }
                combo.Enabled=number.Enabled=true;combo.SelectedIndex=0;int selectionEvents=0;combo.SelectedIndexChanged+=delegate{selectionEvents++;};ExplorerMessage(combo.Handle,0x100,new IntPtr((int)WF.Keys.Down),IntPtr.Zero);
                Check(combo.SelectedIndex==1&&selectionEvents==1,"combo native keyboard selection and event preserved");Check((string)combo.SelectedItem=="Character B","combo data binding retained");
                editable.Text="User typed value";Check(editable.Text=="User typed value","editable combo retains free text");
                number.Value=.5m;int valueEvents=0;number.ValueChanged+=delegate{valueEvents++;};number.UpButton();Check(number.Value==.75m&&valueEvents==1,"numeric increment retains decimal step and one event");number.DownButton();Check(number.Value==.5m&&valueEvents==2,"numeric decrement retains one event");
                WF.Control buttons=null,nativeButtons=null;foreach(WF.Control child in number.Controls){if(child.GetType().Name=="OdysseySpinButtons")buttons=child;if(child.GetType().Name=="UpDownButtons")nativeButtons=child;}
                Check(buttons!=null&&nativeButtons!=null&&buttons.Visible&&!nativeButtons.Visible&&buttons.Bounds==number.ButtonBounds,"numeric custom buttons retain the component hit rectangle and native input engine");ExplorerMessage(buttons.Handle,0x201,new IntPtr(1),new IntPtr((buttons.Height/4<<16)|(buttons.Width/2)));
                using(var bitmap=new System.Drawing.Bitmap(buttons.Width,buttons.Height)){buttons.DrawToBitmap(bitmap,buttons.ClientRectangle);graphics.DrawImageUnscaled(bitmap,510,18);}
                ExplorerMessage(nativeButtons.Handle,0x202,IntPtr.Zero,new IntPtr((buttons.Height/4<<16)|(buttons.Width/2)));Check(number.Value==.75m,"numeric custom mouse arrow increments with native behavior");
                for(int i=0;i<10;i++)number.UpButton();Check(number.Value==1,"numeric maximum clamp retained");for(int i=0;i<20;i++)number.DownButton();Check(number.Value==-1,"numeric minimum clamp retained");
                number.Text="0.25";number.GetType().GetMethod("ValidateEditText",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).Invoke(number,null);Check(number.Value==.25m,"numeric typed decimal validation retained");
                combo.GetType().GetMethod("RecreateHandle",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).Invoke(combo,null);combo.SelectedIndex=2;Check(combo.Text=="Character C","combo survives handle recreation");
                var drop=combo.ButtonBounds;Check(drop.Width>0&&drop.Height>0&&combo.ClientRectangle.IntersectsWith(drop),"custom combo artwork exposes the native dropdown hit bounds");
                int dropdownEvents=0;combo.DropDown+=delegate{dropdownEvents++;};
                combo.Focus();WF.Application.DoEvents();
                var click=new IntPtr(((drop.Top+drop.Height/2)<<16)|((drop.Left+drop.Width/2)&65535));
                ExplorerMessage(combo.Handle,0x201,new IntPtr(1),click);ExplorerMessage(combo.Handle,0x202,IntPtr.Zero,click);WF.Application.DoEvents();
                Check(combo.DroppedDown&&dropdownEvents==1,"clicking the supplied dropdown component opens the owned popup list once");combo.DroppedDown=false;WF.Application.DoEvents();
                combo.RightToLeft=WF.RightToLeft.Yes;drop=combo.ButtonBounds;combo.Focus();WF.Application.DoEvents();
                click=new IntPtr(((drop.Top+drop.Height/2)<<16)|((drop.Left+drop.Width/2)&65535));ExplorerMessage(combo.Handle,0x201,new IntPtr(1),click);ExplorerMessage(combo.Handle,0x202,IntPtr.Zero,click);WF.Application.DoEvents();
                Check(combo.DroppedDown&&dropdownEvents==2&&combo.Text=="Character C","right-to-left combo retains the actual dropdown target and selected text");combo.DroppedDown=false;combo.RightToLeft=WF.RightToLeft.No;WF.Application.DoEvents();
                number.UpDownAlign=WF.LeftRightAlignment.Left;number.PerformLayout();
                Check(buttons.Bounds==nativeButtons.Bounds&&number.ButtonBounds.Left<number.Width/2,"left-aligned numeric component preserves native hit geometry");
                number.Value=.5m;click=new IntPtr(((buttons.Height*3/4)<<16)|(buttons.Width/2));ExplorerMessage(buttons.Handle,0x201,new IntPtr(1),click);ExplorerMessage(nativeButtons.Handle,0x202,IntPtr.Zero,click);
                Check(number.Value==.25m&&!nativeButtons.Capture,"left-aligned custom decrement uses native step and releases capture");number.UpDownAlign=WF.LeftRightAlignment.Right;
                menu.Renderer=new UI.OdysseyFlatRenderer();var first=new UI.OdysseyMenuItem("Normal command");var selected=new UI.OdysseyMenuItem("Selected command");var disabled=new UI.OdysseyMenuItem("Disabled command"){Enabled=false};var submenu=new UI.OdysseyMenuItem("Submenu");submenu.DropDownItems.Add("Child command");menu.Items.AddRange(new WF.ToolStripItem[]{first,selected,disabled,new UI.OdysseyMenuSeparator(),submenu});selected.ShortcutKeys=WF.Keys.Control|WF.Keys.K;menu.Size=menu.GetPreferredSize(System.Drawing.Size.Empty);menu.CreateControl();menu.PerformLayout();selected.Select();
                int clicks=0;first.Click+=delegate{clicks++;};disabled.Click+=delegate{clicks++;};first.PerformClick();disabled.PerformClick();Check(clicks==1,"menu keeps enabled and disabled command behavior");Check(submenu.DropDownItems.Count==1&&selected.ShortcutKeys==(WF.Keys.Control|WF.Keys.K),"menu shortcuts and submenu retained");
                using(var bitmap=new System.Drawing.Bitmap(menu.Width,menu.Height)){menu.DrawToBitmap(bitmap,menu.ClientRectangle);graphics.DrawImageUnscaled(bitmap,370,178);}
                sheet.Save(Path.Combine(directory,"field-controls-"+theme+".png"));
            }
        }finally{UI.OdysseyThemeManager.SetPreset(previous);}
    }
    private static void ScrollbarArtworkPresentation(string directory)
    {
        var previous=UI.OdysseyThemeManager.Preset;
        try {
            foreach(string theme in new[]{"Light","Dark"})
            using(var sheet=new System.Drawing.Bitmap(640,260))using(var graphics=System.Drawing.Graphics.FromImage(sheet))
            using(var host=new WF.Form())
            {
                UI.OdysseyThemeManager.SetPreset(theme);graphics.Clear(UI.OdysseyThemeManager.Palette.Panel);
                for(int state=0;state<3;state++){
                    bool enabled=state!=2,dragging=state==1;
                    using(var brush=new System.Drawing.SolidBrush(UI.OdysseyThemeManager.Palette.Text))graphics.DrawString(state==0?"Enabled":state==1?"Dragging":"Disabled",host.Font,brush,10,16+state*75);
                    UI.OdysseyScrollbarArtwork.Draw(graphics,new System.Drawing.Rectangle(10,38+state*75,360,20),false,20,125,90,enabled,dragging,true,true);
                    UI.OdysseyScrollbarArtwork.Draw(graphics,new System.Drawing.Rectangle(430+state*65,12,20,230),true,20,85,65,enabled,dragging,true,true);
                }
                sheet.Save(Path.Combine(directory,"scrollbar-states-"+theme+".png"));
                host.ShowInTaskbar=false;host.StartPosition=WF.FormStartPosition.Manual;host.Location=new System.Drawing.Point(-30000,-30000);host.ClientSize=new System.Drawing.Size(800,440);
                var panel=new UI.OdysseyPanel{AutoScroll=true};panel.SetBounds(10,10,240,180);panel.Controls.Add(new UI.OdysseyPanel{Width=900,Height=1200});host.Controls.Add(UI.OdysseyScrollHost.Wrap(panel));
                var text=new UI.OdysseyRichTextBox{WordWrap=false,ScrollBars=WF.RichTextBoxScrollBars.Both};text.SetBounds(265,10,250,180);text.Text=String.Join("\r\n",System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Select(System.Linq.Enumerable.Range(0,100),delegate(int n){return "Line "+n+" - a long screenplay line with horizontal and vertical scrollbars to exercise";})));host.Controls.Add(UI.OdysseyScrollHost.Wrap(text));
                var tree=new UI.OdysseyTreeView();tree.Dock=WF.DockStyle.None;tree.SetBounds(530,10,250,180);for(int i=0;i<60;i++)tree.Nodes.Add("Animation track "+i);host.Controls.Add(UI.OdysseyScrollHost.Wrap(tree));
                var grid=new UI.OdysseyDataGrid();grid.Dock=WF.DockStyle.None;grid.SetBounds(10,210,600,200);for(int i=0;i<8;i++)grid.Columns.Add("Column"+i,"Column "+i);for(int i=0;i<50;i++)grid.Rows.Add("Row "+i);host.Controls.Add(UI.OdysseyScrollHost.Wrap(grid));
                var horizontal=new UI.OdysseyHScrollBar{Minimum=0,Maximum=99,LargeChange=10,Value=25};horizontal.SetBounds(630,220,150,20);host.Controls.Add(horizontal);
                var vertical=new UI.OdysseyVScrollBar{Minimum=0,Maximum=99,LargeChange=10,Value=25};vertical.SetBounds(650,255,20,150);host.Controls.Add(vertical);
                UI.OdysseyThemeManager.Apply(host);host.Show();WF.Application.DoEvents();
                var panelHost=UI.OdysseyScrollHost.Find(panel);panelHost.SyncFromContent();
                Check(panelHost.VerticalBar.Visible&&panelHost.VerticalBar.Height>panelHost.VerticalBar.Width,"custom vertical scrollbar geometry uses the vertical axis");
                Check(panelHost.VerticalBar.Visible&&!panelHost.HorizontalBar.Visible,"panel exposes only its vertical scrollbar peer");
                panel.AutoScrollPosition=new System.Drawing.Point(160,240);Check(panel.AutoScrollPosition.X==-160&&panel.AutoScrollPosition.Y==-240,"panel keeps native programmatic scrolling");
                ExplorerMessage(panel.Handle,0x115,new IntPtr(7),IntPtr.Zero);Check(panel.AutoScrollPosition.Y < -240,"panel native bottom command scrolls content");
                ExplorerMessage(text.Handle,0x115,new IntPtr(7),IntPtr.Zero);Check(ExplorerMessage(text.Handle,0xCE,IntPtr.Zero,IntPtr.Zero).ToInt32()>0,"text native bottom command scrolls content");
                int changes=0;horizontal.ValueChanged+=delegate{changes++;};ExplorerMessage(horizontal.Handle,0x100,new IntPtr((int)WF.Keys.Right),IntPtr.Zero);
                Check(horizontal.Value>25&&changes==1,"horizontal native keyboard scroll retains one value event");
                ExplorerMessage(vertical.Handle,0x100,new IntPtr((int)WF.Keys.Down),IntPtr.Zero);Check(vertical.Value>25,"vertical native keyboard scrolling retained");
                horizontal.GetType().GetMethod("RecreateHandle",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).Invoke(horizontal,null);
                horizontal.Value=50;Check(horizontal.Value==50,"scrollbar survives handle recreation");
                tree.SelectedNode=tree.Nodes[45];tree.SelectedNode.EnsureVisible();Check(tree.TopNode.Index>0,"tree native EnsureVisible scrolling retained");
                grid.FirstDisplayedScrollingRowIndex=30;Check(grid.FirstDisplayedScrollingRowIndex==30,"grid native scrolling retained");
                host.Refresh();WF.Application.DoEvents();using(var bitmap=new System.Drawing.Bitmap(host.ClientSize.Width,host.ClientSize.Height)){host.DrawToBitmap(bitmap,new System.Drawing.Rectangle(0,0,bitmap.Width,bitmap.Height));bitmap.Save(Path.Combine(directory,"native-scrollbars-"+theme+".png"));}
            }
        }finally{UI.OdysseyThemeManager.SetPreset(previous);}
    }
    private static void SelectionArtworkPresentation(string directory)
    {
        var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
        var previous=UI.OdysseyThemeManager.Preset;
        try {
            foreach(string theme in new[]{"Light","Dark"})
            using(var host=new WF.Form())using(var sheet=new System.Drawing.Bitmap(640,310))using(var graphics=System.Drawing.Graphics.FromImage(sheet))
            {
                UI.OdysseyThemeManager.SetPreset(theme);host.ShowInTaskbar=false;host.StartPosition=WF.FormStartPosition.Manual;host.Location=new System.Drawing.Point(-30000,-30000);host.ClientSize=new System.Drawing.Size(640,400);UI.OdysseyThemeManager.Apply(host);
                graphics.Clear(UI.OdysseyThemeManager.Palette.Panel);
                WF.ButtonBase[] controls={new UI.OdysseyCheckBox(),new UI.OdysseyRadioButton(),new UI.OdysseyToggleSwitch()};
                for(int column=0;column<controls.Length;column++){
                    var control=controls[column];host.Controls.Add(control);control.SetBounds(column*210,0,200,28);
                    for(int state=0;state<4;state++){
                        bool selected=(state%2)==1;control.Enabled=state<2;control.Text=(state<2?"Enabled ":"Disabled ")+(selected?"selected":"unselected");
                        var check=control as WF.CheckBox;if(check!=null)check.Checked=selected;else ((WF.RadioButton)control).Checked=selected;
                        using(var bitmap=new System.Drawing.Bitmap(200,28)){control.DrawToBitmap(bitmap,control.ClientRectangle);graphics.DrawImageUnscaled(bitmap,column*210+6,state*34+30);}
                    }
                    using(var brush=new System.Drawing.SolidBrush(UI.OdysseyThemeManager.Palette.Text))graphics.DrawString(column==0?"Checkbox":column==1?"Radio button":"Toggle switch",host.Font,brush,column*210+6,8);
                    control.Enabled=true;
                }
                var checkbox=(UI.OdysseyCheckBox)controls[0];var toggle=(UI.OdysseyToggleSwitch)controls[2];
                foreach(var control in new UI.OdysseyCheckBox[]{checkbox,toggle}){
                    control.Checked=false;int changes=0;control.CheckedChanged+=delegate{changes++;};
                    control.GetType().GetMethod("OnClick",flags).Invoke(control,new object[]{EventArgs.Empty});
                    Check(control.Checked&&changes==1,"selection click toggles once: "+control.GetType().Name);
                    control.GetType().GetMethod("OnKeyDown",flags).Invoke(control,new object[]{new WF.KeyEventArgs(WF.Keys.Space)});
                    control.GetType().GetMethod("OnKeyUp",flags).Invoke(control,new object[]{new WF.KeyEventArgs(WF.Keys.Space)});
                    Check(!control.Checked&&changes==2,"selection Space toggles once: "+control.GetType().Name);
                    control.AutoCheck=false;control.GetType().GetMethod("OnClick",flags).Invoke(control,new object[]{EventArgs.Empty});
                    Check(!control.Checked&&changes==2,"selection AutoCheck false preserved: "+control.GetType().Name);
                    control.Enabled=false;Check((control.AccessibilityObject.State&WF.AccessibleStates.Unavailable)!=0,"disabled accessibility preserved: "+control.GetType().Name);
                }
                var radio=(UI.OdysseyRadioButton)controls[1];var second=new UI.OdysseyRadioButton();host.Controls.Add(second);host.Show();radio.Checked=true;second.PerformClick();
                Check(second.Checked&&!radio.Checked,"radio group remains exclusive");
                radio.PerformClick();Check(radio.Checked&&!second.Checked,"radio group switches selection");
                var tree=new UI.OdysseyTreeView();tree.Dock=WF.DockStyle.None;tree.CheckBoxes=true;tree.SetBounds(0,170,300,100);host.Controls.Add(tree);tree.Nodes.Add("Unchecked track");tree.Nodes.Add("Checked track").Checked=true;
                var grid=new UI.OdysseyDataGrid();grid.Dock=WF.DockStyle.None;grid.ReadOnly=false;grid.AllowUserToAddRows=false;grid.SetBounds(310,170,320,100);host.Controls.Add(grid);grid.Columns.Add(new WF.DataGridViewCheckBoxColumn{Name="Invert"});grid.Rows.Add(false);grid.Rows.Add(true);
                UI.OdysseyThemeManager.Apply(host);host.Show();WF.Application.DoEvents();
                Check(tree.StateImageList!=null&&tree.StateImageList.Images.Count==2,"track tree uses both supplied checkbox states");
                int checks=0;tree.AfterCheck+=delegate{checks++;};tree.Nodes[0].Checked=true;Check(checks==1,"track tree check event retained");tree.Nodes[0].Checked=false;
                using(var bitmap=new System.Drawing.Bitmap(tree.Width,tree.Height)){tree.DrawToBitmap(bitmap,tree.ClientRectangle);graphics.DrawImageUnscaled(bitmap,6,180);}
                using(var bitmap=new System.Drawing.Bitmap(grid.Width,grid.Height)){grid.DrawToBitmap(bitmap,grid.ClientRectangle);graphics.DrawImageUnscaled(bitmap,310,180);}
                grid.CurrentCell=grid.Rows[0].Cells[0];grid.BeginEdit(false);var cell=(WF.DataGridViewCheckBoxCell)grid.CurrentCell;cell.EditingCellFormattedValue=true;cell.EditingCellValueChanged=true;grid.NotifyCurrentCellDirty(true);grid.CommitEdit(WF.DataGridViewDataErrorContexts.Commit);grid.EndEdit();
                Check(Convert.ToBoolean(grid.Rows[0].Cells[0].Value),"grid checkbox commits edited value");
                sheet.Save(Path.Combine(directory,"selection-controls-"+theme+".png"));
            }
        }finally{UI.OdysseyThemeManager.SetPreset(previous);}
    }
    private static void SliderArtworkPresentation(string directory)
    {
        var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
        var previous=UI.OdysseyThemeManager.Preset;
        try {
            foreach(string theme in new[]{"Light","Dark"})
            using(var host=new WF.Form())using(var slider=new OdysseyLipSync.Controls.OdysseyStrengthSlider())
            using(var sheet=new System.Drawing.Bitmap(470,360))using(var graphics=System.Drawing.Graphics.FromImage(sheet))
            {
                UI.OdysseyThemeManager.SetPreset(theme);host.ShowInTaskbar=false;host.StartPosition=WF.FormStartPosition.Manual;host.Location=new System.Drawing.Point(-30000,-30000);
                host.Controls.Add(slider);var focus=new UI.OdysseyButton();host.Controls.Add(focus);slider.SetBounds(0,0,240,24);host.Show();focus.Focus();
                graphics.Clear(UI.OdysseyThemeManager.Palette.Panel);
                int[] values={0,50,100,25,50,75,50,50};
                string[] labels={"Linear 0%","Linear 50%","Linear 100%","Bipolar -50%","Bipolar neutral","Bipolar +50%","Active thumb","Disabled"};
                for(int i=0;i<values.Length;i++){
                    slider.Centered=i>=3;slider.Value=values[i];slider.Enabled=i!=7;if(i==6)slider.Focus();
                    using(var bitmap=new System.Drawing.Bitmap(slider.Width,slider.Height)){
                        slider.DrawToBitmap(bitmap,slider.ClientRectangle);graphics.DrawImageUnscaled(bitmap,205,12+i*42);
                        using(var brush=new System.Drawing.SolidBrush(UI.OdysseyThemeManager.Palette.Text))graphics.DrawString(labels[i],host.Font,brush,8,15+i*42);
                    }
                }
                sheet.Save(Path.Combine(directory,"value-sliders-"+theme+".png"));
                slider.Enabled=true;int commits=0,changes=0;slider.Committed+=delegate{commits++;};slider.ValueChanged+=delegate{changes++;};
                foreach(int width in new[]{96,240,480}){
                    slider.Width=width;slider.Value=50;int before=commits;
                    slider.GetType().GetMethod("OnMouseDown",flags).Invoke(slider,new object[]{new WF.MouseEventArgs(WF.MouseButtons.Left,1,0,12,0)});
                    Check(slider.Value==0,"slider pointer reaches minimum at width "+width);
                    slider.GetType().GetMethod("OnMouseMove",flags).Invoke(slider,new object[]{new WF.MouseEventArgs(WF.MouseButtons.Left,0,width+20,12,0)});
                    Check(slider.Value==100&&commits==before,"slider drag previews maximum before committing at width "+width);
                    slider.GetType().GetMethod("OnMouseUp",flags).Invoke(slider,new object[]{new WF.MouseEventArgs(WF.MouseButtons.Left,1,width+20,12,0)});
                    Check(!slider.Capture&&commits==before+1,"slider release commits once at width "+width);
                }
                Check(changes>=6,"slider drag keeps live value events");
                slider.Centered=true;slider.GetType().GetMethod("OnKeyDown",flags).Invoke(slider,new object[]{new WF.KeyEventArgs(WF.Keys.Home)});Check(slider.Value==50,"bipolar Home retains neutral");
                slider.Centered=false;slider.GetType().GetMethod("OnKeyDown",flags).Invoke(slider,new object[]{new WF.KeyEventArgs(WF.Keys.Home)});Check(slider.Value==0,"linear Home retains minimum");
            }
        }finally{UI.OdysseyThemeManager.SetPreset(previous);}
    }
    private static void LiveSliderTransport()
    {
        using(var session=new OdysseyLipSync.Application.DocumentSession())using(var controller=new OdysseyLipSync.Unreal.PreviewController(session,new OdysseyLipSync.Unreal.PreviewSettings(Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N")+".json")))){
            session.AddLine();session.SelectedLine.Animation=new FacialAnimation{Duration=1,DialogueId=session.SelectedLine.Id};session.Notify();
            controller.GetType().GetField("active_",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).SetValue(controller,true);
            var bridge=(OdysseyLipSync.Unreal.FacePreviewBridge)Field(controller,"bridge_");
            for(int i=0;i<=100;++i){long sequence=(long)Field(bridge,"sequence_");session.LayerPreview=new Dictionary<string,double>{{"ODYSSEY_layer_Jaw_jawOpen",i/100.0}};Check((long)Field(bridge,"sequence_")==sequence+1,"each pose event sends immediately");long sent=System.Diagnostics.Stopwatch.GetTimestamp();controller.Update();if(System.Diagnostics.Stopwatch.GetTimestamp()-sent<System.Diagnostics.Stopwatch.Frequency*15/1000)Check((long)Field(bridge,"sequence_")==sequence+1,"immediate heartbeat does not duplicate pose");}
            Check(Field(bridge,"pending_")!=null,"busy writer retains newest slider snapshot");
            var worker=(System.ComponentModel.BackgroundWorker)Field(bridge,"worker_");var clock=System.Diagnostics.Stopwatch.StartNew();while(worker.IsBusy&&clock.ElapsedMilliseconds<3000){System.Windows.Forms.Application.DoEvents();Thread.Sleep(2);}System.Windows.Forms.Application.DoEvents();
            Check(!worker.IsBusy&&Field(bridge,"pending_")==null,"latest slider is sent without another timer tick");
            var packet=new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<Dictionary<string,object>>(File.ReadAllText(bridge.FramePath));Check((bool)packet["LivePreview"]&&!packet.ContainsKey("Transition"),"direct slider packet bypasses speech sampling");var curves=(Dictionary<string,object>)packet["Curves"];Near(Convert.ToDouble(curves["CTRL_expressions_jawOpen"]),1,1e-8,"final rapid slider value reaches stream");
            session.LayerPreview=null;session.Play();session.VisualUpdatesSuspended=true;
            int visuals=0;session.PlayheadChanged+=delegate{visuals++;};
            long before=(long)Field(bridge,"sequence_");Thread.Sleep(25);session.Tick();
            Check((long)Field(bridge,"sequence_")==before+1&&visuals==0,"held visuals still send playback frames through the real preview controller");
            double seconds=session.Position;clock.Restart();
            while(worker.IsBusy&&clock.ElapsedMilliseconds<3000){System.Windows.Forms.Application.DoEvents();Thread.Sleep(2);}
            Check(!worker.IsBusy,"held playback packet reaches the stream writer");
            packet=new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<Dictionary<string,object>>(File.ReadAllText(bridge.FramePath));
            Near(Convert.ToDouble(packet["Seconds"]),seconds,1e-8,"Unreal packet retains the current playback time while dragging");
            session.Pause();Check(visuals==0,"pausing while held does not redraw the desktop");
            session.VisualUpdatesSuspended=false;Check(visuals==1,"held transport catches up once when resumed");
        }
    }
    private static void BuildOutputPaths(string temporary)
    {
        string build=Path.GetFullPath(Path.Combine(temporary,"Build"));
        foreach(string layout in new[]{"x86","x86/Release/","x86/release","x64","x64/Release","x86/Debug","Win32/Release","SettingsStage"})
            foreach(string dependency in new[]{"Tools/LipSyncSpeech","Tools/LipSyncAlignment","Unreal/FacePreviewHost/OdysseyFacePreview.uproject"})
                Check(OdysseyLipSync.Application.ApplicationPaths.SharedPath(Path.Combine(build,layout),dependency)==Path.GetFullPath(Path.Combine(build,dependency)),"shared dependency path from "+layout+": "+dependency);
        Check(OdysseyLipSync.Application.ApplicationPaths.SharedPath(Path.Combine(temporary,"Release"),"Tools")==Path.Combine(temporary,"Tools"),"standalone Release-named installation retains sibling lookup");
        string missing=Path.Combine(temporary,Guid.NewGuid().ToString("N")+".json");
        var settings=new OdysseyLipSync.Unreal.PreviewSettings(missing);
        Check(settings.Project==OdysseyLipSync.Application.ApplicationPaths.SharedPath("Unreal/FacePreviewHost/OdysseyFacePreview.uproject"),"Unreal default uses shared build root from the running application");
        string installed=settings.Project;
        if(File.Exists(installed)&&File.Exists(settings.Editor))
        {
            var serializer=new System.Web.Script.Serialization.JavaScriptSerializer();
            var values=new Dictionary<string,string>{{"Editor",settings.Editor},{"Mesh",settings.Mesh}};
            values["Project"]=Path.Combine(temporary,Guid.NewGuid().ToString("N")+"/old-location/Build/Unreal/FacePreviewHost/OdysseyFacePreview.uproject");
            File.WriteAllText(missing,serializer.Serialize(values));
            var relocated=new OdysseyLipSync.Unreal.PreviewSettings(missing);
            Check(relocated.Project==installed,"missing bundled host follows relocated application");
            Check(serializer.Deserialize<Dictionary<string,string>>(File.ReadAllText(missing))["Project"]==installed,"recovered path persists for next launch");
            Check(relocated.Mesh==settings.Mesh,"relocation retains selected mesh");
            Directory.CreateDirectory(Path.GetDirectoryName(values["Project"]));File.WriteAllText(values["Project"],"{}");
            File.WriteAllText(missing,serializer.Serialize(values));
            Check(new OdysseyLipSync.Unreal.PreviewSettings(missing).Project==values["Project"],"existing bundled host choice is retained");
            values["Project"]=Path.Combine(temporary,"MissingCustomProject.uproject");File.WriteAllText(missing,serializer.Serialize(values));
            Check(new OdysseyLipSync.Unreal.PreviewSettings(missing).Project==values["Project"],"missing custom project is not silently replaced");
        }
    }
    private static void WindowMoveUpdates()
    {
        var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
        using(var form=new OdysseyLipSync.Forms.MainForm())
        {
            var type=form.GetType();type.GetField("verificationMode_",flags).SetValue(form,true);
            form.ShowInTaskbar=false;form.StartPosition=System.Windows.Forms.FormStartPosition.Manual;
            form.Location=new System.Drawing.Point(-30000,-30000);form.Show();
            var timer=(System.Windows.Forms.Timer)type.GetField("timer_",flags).GetValue(form);timer.Stop();
            var workflow=(OdysseyLipSync.Controls.ProductionWorkflowControl)type.GetField("production_",flags).GetValue(form);
            ((UI.OdysseyDockManager)Field(workflow,"dock_")).ShowPanel("preview");
            var face=(OdysseyLipSync.Controls.FacialPreviewControl)workflow.GetType().GetField("face_",flags).GetValue(workflow);face.UseSchematic=true;
            var session=(OdysseyLipSync.Application.DocumentSession)type.GetField("session_",flags).GetValue(form);
            var tick=type.GetMethod("Tick",flags);
            Action frame=delegate{tick.Invoke(form,new object[]{null,EventArgs.Empty});};
            var settle=System.Diagnostics.Stopwatch.StartNew();
            while(settle.ElapsedMilliseconds<500){System.Windows.Forms.Application.DoEvents();Thread.Sleep(5);}
            frame();System.Windows.Forms.Application.DoEvents();
            using(var bitmap=new System.Drawing.Bitmap(face.Width,face.Height))
            {
                face.DrawToBitmap(bitmap,new System.Drawing.Rectangle(0,0,face.Width,face.Height));
                object background=Field(face,"background_");
                face.DrawToBitmap(bitmap,new System.Drawing.Rectangle(0,0,face.Width,face.Height));
                Check(background!=null&&object.ReferenceEquals(background,Field(face,"background_")),"static face guide reuses its RAM bitmap between frames");
                face.ShowTopology=!face.ShowTopology;face.DrawToBitmap(bitmap,new System.Drawing.Rectangle(0,0,face.Width,face.Height));
                Check(!object.ReferenceEquals(background,Field(face,"background_")),"topology changes rebuild the cached guide");
                face.ShowTopology=!face.ShowTopology;
            }
            var hidden=(OdysseyLipSync.Controls.FacialPreviewControl)Field(form,"preview_");
            session.Seek(0);
            Check(!hidden.Visible&&!((System.ComponentModel.BackgroundWorker)Field(hidden,"worker_")).IsBusy&&Field(hidden,"pending_")==null,"hidden facial panes do not evaluate playback poses");
            settle.Restart();while(settle.ElapsedMilliseconds<100){System.Windows.Forms.Application.DoEvents();Thread.Sleep(5);}
            int invalidations=0;face.Invalidated+=delegate{invalidations++;};
            for(int i=0;i<120;i++)frame();
            Check(invalidations==0,"idle timer frames do not invalidate an unchanged face preview");
            Check(timer.Interval==100,"idle window uses a low-frequency maintenance timer");
            var feedback=new OdysseyLipSync.Unreal.FaceFeedback();feedback.Received=DateTime.UtcNow;
            face.SetFeedback(feedback);Check(invalidations==1,"a new returned face pose invalidates once");
            for(int i=0;i<120;i++)face.SetFeedback(feedback);
            Check(invalidations==1,"repeated feedback does not redraw the same pose");
            feedback.Received=DateTime.UtcNow.AddSeconds(-2);face.SetFeedback(feedback);
            Check(invalidations==2,"expired feedback redraws once to restore the authored pose");
            face.SetFeedback(feedback);face.SetFeedback(null);Check(invalidations==2,"expired or absent feedback remains idle");
            var begin=type.GetMethod("OnResizeBegin",flags);var end=type.GetMethod("OnResizeEnd",flags);
            int layouts=0;workflow.Layout+=delegate{layouts++;};
            begin.Invoke(form,new object[]{EventArgs.Empty});
            try
            {
                Check(IsWindowVisible(form.Handle),"title-bar drag preserves native window visibility");
                Check(IsWindowVisible(workflow.Handle),"title-bar drag keeps child windows drawable");
                for(int i=0;i<20;i++)form.Location=new System.Drawing.Point(-30000+i,-30000+i);
            }
            finally{end.Invoke(form,new object[]{EventArgs.Empty});}
            Check(layouts==0,"moving without resizing does not relayout the workspace on release");
            object scheduler=Field(form,"scheduler_");
            Func<int> rate=delegate{return (int)scheduler.GetType().GetProperty("Rate").GetValue(scheduler,null);};
            session.Play();frame();Check(rate()==60&&!timer.Enabled,"playback immediately replaces maintenance with the 60 Hz scheduler");
            int visualFrames=0,transportFrames=0;
            session.PlayheadChanged+=delegate{visualFrames++;};
            session.TransportPositionChanged+=delegate{transportFrames++;};
            begin.Invoke(form,new object[]{EventArgs.Empty});
            try
            {
                double position=session.Position;Thread.Sleep(30);frame();
                Check(session.IsPlaying&&session.Position>position,"playback clock advances during title-bar dragging");
                for(int i=0;i<60;i++)frame();
                Console.WriteLine("Playback drag: "+visualFrames+" visual updates for 61 transport ticks");
                Check(visualFrames==61,"playback title-bar drag keeps every visual frame notification");
                Check(transportFrames==61,"every drag playback tick still reaches transport listeners");
                form.Width+=40;
                Check(IsWindowVisible(form.Handle),"actual resizing preserves native top-level visibility");
                Check(workflow.Width==form.ClientSize.Width&&layouts>0,"actual size changes update child layout during the drag");
            }
            finally{end.Invoke(form,new object[]{EventArgs.Empty});}
            Check(visualFrames==61,"release does not replay or synthesize held visual frames");
            session.Pause();
            frame();Check(timer.Interval==100&&timer.Enabled&&rate()==0,"pausing returns to the idle timer");
            var preview=type.GetField("unrealPreview_",flags).GetValue(form);
            var active=preview.GetType().GetField("active_",flags);
            var interval=type.GetMethod("UpdateTimerInterval",flags);
            active.SetValue(preview,true);
            try
            {
                interval.Invoke(form,null);Check(rate()==60&&!timer.Enabled,"connected Unreal keeps 60 FPS updates even while paused");
                session.PreviewFramesPerSecond=30;interval.Invoke(form,null);
                Check(rate()==30&&!timer.Enabled,"connected Unreal respects the selected 30 FPS cadence");
            }
            finally{active.SetValue(preview,false);session.PreviewFramesPerSecond=60;interval.Invoke(form,null);}
            Check(workflow.Width==form.ClientSize.Width,"resizing applies final workspace bounds");
        }
    }
    private static void StatusBarUpdates()
    {
        var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
        using(var form=new OdysseyLipSync.Forms.MainForm())
        {
            var type=form.GetType();type.GetField("verificationMode_",flags).SetValue(form,true);
            form.ShowInTaskbar=false;form.StartPosition=System.Windows.Forms.FormStartPosition.Manual;form.Location=new System.Drawing.Point(-30000,-30000);form.Show();
            ((System.Windows.Forms.Timer)type.GetField("timer_",flags).GetValue(form)).Stop();
            var session=(OdysseyLipSync.Application.DocumentSession)type.GetField("session_",flags).GetValue(form);
            var workflow=(OdysseyLipSync.Controls.ProductionWorkflowControl)type.GetField("production_",flags).GetValue(form);
            var label=(System.Windows.Forms.ToolStripStatusLabel)type.GetField("statusText_",flags).GetValue(form);
            var versions=(System.Windows.Forms.ToolStripStatusLabel)type.GetField("versions_",flags).GetValue(form);
            var progress=(UI.OdysseyToolStripProgressBar)type.GetField("progress_",flags).GetValue(form);
            var tick=type.GetMethod("Tick",flags);var position=type.GetMethod("RefreshPosition",flags);
            Action frame=delegate{tick.Invoke(form,new object[]{null,EventArgs.Empty});};
            var deadline=System.Diagnostics.Stopwatch.StartNew();
            while(workflow.HasBackgroundWork&&deadline.ElapsedMilliseconds<5000){System.Windows.Forms.Application.DoEvents();Thread.Sleep(5);}
            Check(!workflow.HasBackgroundWork,"status test starts after workflow resources are ready");
            string message="Matched recordings. Review the spoken transcript, then create animation.";
            frame();
            Check(workflow.WorkspaceStatus=="Ready"&&workflow.AlignmentStatus=="","initial status contains no onboarding instructions");
            var status=(System.Windows.Forms.StatusStrip)type.GetField("status_",flags).GetValue(form);
            Check(status.Items.Count==3&&status.Items[0]==progress&&status.Items[1]==label&&status.Items[2]==versions,"status bar contains only progress, status and versions");
            var assembly=typeof(OdysseyLipSync.Forms.MainForm).Assembly;
            var version=assembly.GetName().Version.ToString();var fileVersion=System.Diagnostics.FileVersionInfo.GetVersionInfo(assembly.Location);
            var displayPrefix="LipSync: "+assembly.GetName().Version.ToString(3)+" | SDK: "+typeof(DialogueProject).Assembly.GetName().Version.ToString(3)+" | UE Plugin: ";
            Check(assembly.GetName().Version.Revision==0&&fileVersion.FileVersion==version&&fileVersion.ProductVersion==version&&versions.Text.StartsWith(displayPrefix,StringComparison.Ordinal),"native, managed and displayed semantic versions agree");
            workflow.SetPreviewStatus(message);frame();
            int changes=0,versionChanges=0;label.TextChanged+=delegate{changes++;};versions.TextChanged+=delegate{versionChanges++;};
            session.Play();
            for(int i=0;i<60;i++){session.Seek(i*.01);frame();}
            session.Pause();
            Check(changes==0&&label.Text==message,"guided status does not alternate with project text during playback or scrubbing");
            Check(versionChanges==0,"unchanged versions are not republished on playback frames");
            workflow.SetPreviewStatus("Keyed Neutral at 0.50 s.");frame();
            Check(changes==1&&label.Text==workflow.WorkspaceStatus&&label.ToolTipText==label.Text,"a new workflow status is published once with its tooltip");
            var preview=type.GetField("unrealPreview_",flags).GetValue(form);var previewType=preview.GetType();
            previewType.GetField("active_",flags).SetValue(preview,true);previewType.GetField("failure_",flags).SetValue(preview,"Preview disconnected.");
            frame();changes=0;
            for(int i=0;i<20;i++){session.Seek(i*.01);frame();}
            Check(changes==0&&label.Text=="Preview disconnected.","Unreal connection errors remain stable across workflow updates");
            previewType.GetField("failure_",flags).SetValue(preview,null);previewType.GetField("active_",flags).SetValue(preview,false);frame();
            var workerField=type.GetField("worker_",flags);var originalWorker=workerField.GetValue(form);
            using(var release=new ManualResetEvent(false))using(var busyWorker=new System.ComponentModel.BackgroundWorker())
            {
                busyWorker.DoWork+=delegate{release.WaitOne();};workerField.SetValue(form,busyWorker);
                try
                {
                    OdysseyLipSync.UI.OdysseyUiDispatcher.StartWorker(busyWorker,null);
                    progress.Style=System.Windows.Forms.ProgressBarStyle.Continuous;
                    type.GetMethod("ProcessingProgress",flags).Invoke(form,new object[]{null,new System.ComponentModel.ProgressChangedEventArgs(37,null)});changes=0;
                    for(int i=0;i<20;i++){session.Seek(i*.01);frame();}
                    Check(changes==0&&label.Text=="Generating animation: 37%"&&progress.Value==37,"background operation progress retains priority over playback and workflow messages");
                }
                finally
                {
                    release.Set();deadline.Restart();
                    while(busyWorker.IsBusy&&deadline.ElapsedMilliseconds<5000){System.Windows.Forms.Application.DoEvents();Thread.Sleep(5);}
                    workerField.SetValue(form,originalWorker);
                }
            }
            frame();Check(label.Text==workflow.WorkspaceStatus&&progress.Value==0,"workflow status resumes when processing completes");
            type.GetMethod("ShowProduction",flags).Invoke(form,new object[0]);frame();changes=0;
            for(int i=0;i<20;i++){session.Seek(i*.01);frame();}
            Check(changes==0&&label.Text==workflow.WorkspaceStatus,"guided status stays stable while scrubbing");
            session.Play();position.Invoke(form,new object[]{null,EventArgs.Empty});Check(session.IsPlaying&&label.Text==workflow.WorkspaceStatus,"guided transport preserves workspace status on play");
            session.Pause();Check(!session.IsPlaying&&label.Text==workflow.WorkspaceStatus,"guided transport preserves workspace status on pause");
            frame();
            int layouts=0;workflow.Layout+=delegate{layouts++;};
            var before=workflow.Bounds;var begin=type.GetMethod("OnResizeBegin",flags);var end=type.GetMethod("OnResizeEnd",flags);
            using(var visibility=new UI.OdysseyPanel())
            {
                form.Controls.Add(visibility);visibility.BringToFront();visibility.CreateControl();
                layouts=0;session.Play();begin.Invoke(form,new object[]{EventArgs.Empty});
                try
                {
                    for(int i=0;i<12;i++){form.Size=new System.Drawing.Size(1280+i*8,720+i*5);session.Tick();}
                    visibility.Visible=false;
                    Check(layouts>0&&workflow.Bounds!=before&&workflow.Width==form.ClientSize.Width,"interactive resize updates child bounds immediately");
                    Check(session.IsPlaying,"live resizing leaves the shared playback clock running");
                }
                finally{end.Invoke(form,new object[]{EventArgs.Empty});session.Pause();}
                Check(workflow.Width==form.ClientSize.Width&&layouts>0,"resize end applies the final workspace bounds");
                Check(!visibility.Visible&&!IsWindowVisible(visibility.Handle),"resize completion preserves a panel hidden during the drag");
                Check(IsWindowVisible(workflow.Handle),"workspace remains drawable throughout resize completion");
            }
            form.Size=new System.Drawing.Size(1280,720);
            Check(workflow.Width==form.ClientSize.Width,"programmatic resize immediately updates child bounds");
        }
    }
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern bool IsWindowVisible(IntPtr window);
    private static void PluginInstallation(string directory)
    {
        // Leave room for the installer's staging suffix under the canonical evidence path.
        string root=Path.Combine(directory,"pi-"+Guid.NewGuid().ToString("N").Substring(0,8));Directory.CreateDirectory(root);
        string package=Path.Combine(root,"package"),project=Path.Combine(root,"Project.uproject");Directory.CreateDirectory(package);
        string projectText="{\"FileVersion\":3,\"EngineAssociation\":\"5.6\",\"Description\":\"Keep my settings\"}";File.WriteAllText(project,projectText);
        foreach(string file in Odyssey.Classes.Global.Application.UnrealPluginInstaller.MissingPackageFiles(package))
        {string path=Path.Combine(package,file);Directory.CreateDirectory(Path.GetDirectoryName(path));File.WriteAllText(path,file.EndsWith(".uplugin")?"{\"FileVersion\":3,\"EngineVersion\":\"5.6.0\"}":"file-copy fixture; never executed");}
        string generated=Path.Combine(package,"HostProject/Intermediate");Directory.CreateDirectory(generated);File.WriteAllText(Path.Combine(generated,"skip.txt"),"Do not install build intermediates");
        string destination=Odyssey.Classes.Global.Application.UnrealPluginInstaller.Destination(project);
        using(var cancel=new CancellationTokenSource())
        {
            bool cancelled=false;
            try{Odyssey.Classes.Global.Application.UnrealPluginInstaller.Install(project,package,cancel.Token,delegate{cancel.Cancel();});}catch(OperationCanceledException){cancelled=true;}
            Check(cancelled&&!Directory.Exists(destination)&&Directory.GetDirectories(Path.GetDirectoryName(destination)).Length==0,"cancelled installation removes staging and publishes no partial plugin");
        }
        string invalid=Path.Combine(root,"WrongEngine.uproject");File.WriteAllText(invalid,"{\"EngineAssociation\":\"5.7\"}");
        Reject(delegate{Odyssey.Classes.Global.Application.UnrealPluginInstaller.Destination(invalid);},"plugin install rejects an incompatible engine project");
        var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
        using(var session=new OdysseyLipSync.Application.DocumentSession())
        using(var settings=new OdysseyLipSync.Forms.ApplicationSettingsForm(session,new OdysseyLipSync.Unreal.PreviewSettings(Path.Combine(root,"settings.json"))))
        {
            var type=settings.GetType();settings.ShowInTaskbar=false;settings.StartPosition=System.Windows.Forms.FormStartPosition.Manual;settings.Location=new System.Drawing.Point(-30000,-30000);settings.Show();settings.ShowGroup("Unreal Engine");
            var projectField=(System.Windows.Forms.TextBox)type.GetField("project_",flags).GetValue(settings);
            var packageField=(System.Windows.Forms.TextBox)type.GetField("pluginPackage_",flags).GetValue(settings);
            var install=(System.Windows.Forms.Button)type.GetField("installPlugin_",flags).GetValue(settings);
            var status=(System.Windows.Forms.Label)type.GetField("pluginStatus_",flags).GetValue(settings);
            var worker=(System.ComponentModel.BackgroundWorker)type.GetField("pluginWorker_",flags).GetValue(settings);
            projectField.Text=project;packageField.Text=package;
            var clock=System.Diagnostics.Stopwatch.StartNew();
            while(!install.Enabled&&clock.ElapsedMilliseconds<5000){System.Windows.Forms.Application.DoEvents();Thread.Sleep(5);}
            Check(install.Enabled&&status.Text.Contains("not installed"),"settings enables installation for a missing project plugin and complete package");
            install.PerformClick();Check(worker.IsBusy,"settings delegates installation to its background worker");
            clock.Restart();while(worker.IsBusy&&clock.ElapsedMilliseconds<5000){System.Windows.Forms.Application.DoEvents();Thread.Sleep(5);}System.Windows.Forms.Application.DoEvents();
            Check(!worker.IsBusy&&Directory.Exists(destination)&&!install.Enabled&&status.Text.StartsWith("Installed."),"settings installs the plugin and disables repeat installation: "+status.Text);
            Check(Odyssey.Classes.Global.Application.UnrealPluginInstaller.MissingPackageFiles(destination).Length==0&&!Directory.Exists(Path.Combine(destination,"HostProject")),"installed package includes dependencies without build host artifacts");
            Check(File.ReadAllText(project)==projectText,"installation preserves the project descriptor");
            bool protectedExisting=false;
            try{Odyssey.Classes.Global.Application.UnrealPluginInstaller.Install(project,package,CancellationToken.None,null);}catch(IOException){protectedExisting=true;}
            Check(protectedExisting,"repeat installation cannot overwrite an existing plugin");
            string installed=Path.Combine(destination,"OdysseySDK.uplugin");File.WriteAllText(installed,"Keep existing custom installation");
            type.GetMethod("QueuePluginProbe",flags).Invoke(settings,new object[]{null,EventArgs.Empty});
            clock.Restart();while(clock.ElapsedMilliseconds<600||worker.IsBusy){System.Windows.Forms.Application.DoEvents();Thread.Sleep(5);if(clock.ElapsedMilliseconds>5000)throw new TimeoutException("Plugin probe did not finish.");}
            Check(!install.Enabled&&File.ReadAllText(installed)=="Keep existing custom installation","existing plugin detection cannot replace user files");
        }
    }
    private static void BackgroundProjectLoading(string directory)
    {
        string root=Path.Combine(directory,"background-open-"+Guid.NewGuid().ToString("N").Substring(0,8));
        OdysseyLipSync.Application.ProductionWorkflow.Create(root);
        var source=new DialogueProject();source.Name="Background load";source.Screenplay="ALEX: Loading.";source.Lines=ScreenplayParser.Parse(source.Screenplay,null);
        var line=source.Lines[0];line.AudioPath="voice.wav";line.Animation=new FacialAnimation{DialogueId=line.Id,Duration=100,FramesPerSecond=60};
        foreach(string name in new[]{"jawOpen","lipClose","lipRound","lipStretch","tongueUp"}){
            var curve=new FacialCurve{Channel=name,Manual=true};
            for(int i=0;i<6000;i++)curve.Keys.Add(new FacialKey{Time=i/60.0,Value=(i%30)/30.0,Interpolation=FacialInterpolation.AutoClamped});
            line.Animation.Curves.Add(curve);
        }
        string stable=DialogueProjectSerializer.Serialize(source);
        typeof(FacialKey).GetProperty("OutWeight");typeof(DialogueProject).GetProperty("Name");
        string fromWorker=null;var serializeThread=new Thread(delegate(){fromWorker=DialogueProjectSerializer.Serialize(source);});serializeThread.Start();serializeThread.Join();
        Check(stable==fromWorker&&stable==DialogueProjectSerializer.Serialize(source),"snapshot order is stable across reflection lookup and worker threads");
        string path=Path.Combine(root,"large.json"),small=Path.Combine(root,"small.json");DialogueProjectSerializer.Save(source,path);DialogueProjectSerializer.Save(new DialogueProject(),small);
        File.WriteAllBytes(Path.Combine(root,"voice.wav"),new PcmAudio(8000,1,new float[8000]).ToWave());
        var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
        bool checking=System.Windows.Forms.Control.CheckForIllegalCrossThreadCalls;System.Windows.Forms.Control.CheckForIllegalCrossThreadCalls=true;
        // Keep a test dispatcher alive while the application window is deliberately disposed.
        // Otherwise WinForms can destroy its last marshaling window before the completion callback.
        using(var dispatcherHost=new System.Windows.Forms.Form()){
        dispatcherHost.ShowInTaskbar=false;dispatcherHost.StartPosition=System.Windows.Forms.FormStartPosition.Manual;dispatcherHost.Location=new System.Drawing.Point(-30000,-30000);dispatcherHost.Show();
        try{using(var form=new OdysseyLipSync.Forms.MainForm()){
            form.GetType().GetField("verificationMode_",flags).SetValue(form,true);form.ShowInTaskbar=false;form.StartPosition=System.Windows.Forms.FormStartPosition.Manual;form.Location=new System.Drawing.Point(-30000,-30000);form.Show();
            var session=(OdysseyLipSync.Application.DocumentSession)form.GetType().GetField("session_",flags).GetValue(form);
            var worker=(System.ComponentModel.BackgroundWorker)form.GetType().GetField("worker_",flags).GetValue(form);
            var wait=form.GetType().GetMethod("WaitForProjectLoad",flags);var execute=form.GetType().GetMethod("Execute",flags);
            var production=(OdysseyLipSync.Controls.ProductionWorkflowControl)form.GetType().GetField("production_",flags).GetValue(form);
            var dock=(UI.OdysseyDockManager)production.GetType().GetField("dock_",flags).GetValue(production);dock.PersistenceEnabled=false;
            production.ShowAnimation();var editor=(WF.Form)Field(production,"animationWindow_");var animationTabs=(WF.Control)Field(production,"animationModes_");dock.FloatPanel("preview");dock.DockWith("dialogue","preview");var detached=dock.Panels["preview"].Floating;
            var disabledField=new UI.OdysseyTextBox{Enabled=false,Visible=false};dock.Panels["inspector"].Content.Controls.Add(disabledField);
            Check(detached!=null&&dock.Panels["dialogue"].Floating==detached&&dock.Panels["inspector"].Region=="LowerRight"&&!dock.Panels["inspector"].Fixed,"background load exercises shared detached editors alongside docked facial controls");
            int ticks=0;long maxGap=0,last=0;var clock=System.Diagnostics.Stopwatch.StartNew();
            using(var pulse=new System.Windows.Forms.Timer()){
                pulse.Interval=10;pulse.Tick+=delegate{long now=clock.ElapsedMilliseconds;maxGap=Math.Max(maxGap,now-last);last=now;ticks++;};pulse.Start();
                var request=System.Diagnostics.Stopwatch.StartNew();form.OpenProject(path);long enqueue=request.ElapsedMilliseconds;
                Check(!((WF.Control)Field(production,"facialSetup_")).Enabled,"facial inspector inherits the project loading lock");
                Check(worker.IsBusy,"Open starts a background project worker");Check(session.Project.Id!=source.Id,"background Open does not publish partial project state");
                Check(!dock.Enabled&&!animationTabs.Enabled&&!dock.Panels["preview"].Content.Enabled&&!dock.Panels["inspector"].Content.Enabled,"project loading locks docked and detached editors together");
                Check(detached.Enabled,"loading leaves the detached window available to move or close");
                Check((bool)form.GetType().GetMethod("CanCommand",flags).Invoke(form,new object[]{"cancel"}),"project loading keeps cancellation available outside the editor lock");
                wait.Invoke(form,null);pulse.Stop();
                Check(detached.Enabled&&dock.Enabled&&!disabledField.Enabled,"successful project loading releases editor locks while preserving child-specific disabled state");
                Check(enqueue<150,"large project Open returns promptly: "+enqueue+" ms");Check(ticks>0,"UI timer continues while a large project is parsed");
                Check(maxGap<750,"project load UI heartbeat remains responsive: "+maxGap+" ms");
                Console.WriteLine("30,000-key project: Open enqueue "+enqueue+" ms; max UI heartbeat gap "+maxGap+" ms; "+ticks+" ticks");
            }
            Check(session.Project.Id==source.Id&&session.Animation.Curves[0].Keys.Count==6000,"prepared project preserves manual animation keys");
            Check(session.Audio!=null&&session.WaveformPeaks!=null&&session.WaveformPeaks.Length<=16000,"audio and bounded shared waveform cache restored together");
            Check(!session.FastIsDirty&&!session.IsDirty,"loaded project has a clean saved baseline");
            var original=session.Project;
            form.OpenProject(path);detached.Close();execute.Invoke(form,new object[]{"cancel"});bool cancelled=false;
            try{wait.Invoke(form,null);}catch(System.Reflection.TargetInvocationException error){cancelled=error.InnerException is OperationCanceledException;}
            Check(cancelled&&object.ReferenceEquals(original,session.Project),"cancelled load preserves the previous project");
            Check(detached.IsDisposed&&dock.Panels["preview"].Floating==null&&dock.Panels["inspector"].Floating==null,"closing a disabled detached group returns its panels during loading");
            Check(dock.Enabled&&animationTabs.Enabled&&dock.Panels["preview"].Content.Enabled&&dock.Panels["inspector"].Content.Enabled&&!disabledField.Enabled,"cancelled loading unlocks returned panels and preserves child-specific disabled state");
            string invalid=Path.Combine(root,"invalid.json");File.WriteAllText(invalid,"{\"Format\":\"odlg\"}");form.OpenProject(invalid);bool rejected=false;
            try{wait.Invoke(form,null);}catch(System.Reflection.TargetInvocationException error){rejected=error.InnerException is FormatException;}
            Check(rejected&&object.ReferenceEquals(original,session.Project),"failed background load preserves the previous project");
            form.OpenProject(path);session.AddMarker();bool stale=false;
            try{wait.Invoke(form,null);}catch(System.Reflection.TargetInvocationException error){stale=error.InnerException is InvalidOperationException;}
            Check(stale&&object.ReferenceEquals(original,session.Project),"stale completion cannot overwrite a newer document edit");session.Undo();
            var retained=ObserveAudio(session);form.OpenProject(small);wait.Invoke(form,null);
            Check(session.Audio==null&&session.WaveformPeaks==null,"switching projects clears PCM and waveform caches");
            for(int i=0;i<10&&retained.IsAlive;i++){System.Windows.Forms.Application.DoEvents();Thread.Sleep(20);GC.Collect();GC.WaitForPendingFinalizers();}
            Check(!retained.IsAlive,"previous audio is collectable after project switch");
            form.OpenProject(path);form.Dispose();
            var drain=System.Diagnostics.Stopwatch.StartNew();while(worker.IsBusy&&drain.ElapsedMilliseconds<5000){System.Windows.Forms.Application.DoEvents();Thread.Sleep(5);}System.Windows.Forms.Application.DoEvents();
            Check(!worker.IsBusy,"disposing during project load cancels and drains the worker safely");
        }}finally{System.Windows.Forms.Control.CheckForIllegalCrossThreadCalls=checking;}}
    }
    // A Debug JIT may retain the getter's temporary reference until its caller
    // returns. Keep that strong reference out of the GC assertion's stack frame.
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    private static WeakReference ObserveAudio(OdysseyLipSync.Application.DocumentSession session)
    {return new WeakReference(session.Audio);}
    private static void DesktopFramework(string directory)
    {
        string historyFile=Path.Combine(directory,"recent-"+Guid.NewGuid().ToString("N").Substring(0,8),"projects.json");
        var history=new OdysseyLipSync.Application.RecentProjects(historyFile);
        for(int i=0;i<15;i++)history.Remember(Path.Combine(directory,"Previous "+i+".json"));
        Check(history.Paths.Count==12&&history.Paths[0].EndsWith("Previous 14.json"),"recent projects retain twelve entries newest first");
        history.Remember(history.Paths[4].ToUpperInvariant());
        var restoredHistory=new OdysseyLipSync.Application.RecentProjects(historyFile);
        Check(restoredHistory.Paths.Count==12&&restoredHistory.Paths[0].EndsWith("PREVIOUS 10.JSON"),"reopening a project moves its case-insensitive path to the front and persists it");
        history.Clear();Check(new OdysseyLipSync.Application.RecentProjects(historyFile).Paths.Count==0,"clearing previous-project history persists");
        File.WriteAllText(historyFile,"invalid json");Check(new OdysseyLipSync.Application.RecentProjects(historyFile).Paths.Count==0,"damaged history cannot prevent application startup");
        using(var tabs=new OdysseyLipSync.UI.OdysseyTabControl()){
            tabs.TabPages.Add("Curve Editor");tabs.TabPages.Add("Dope Sheet");tabs.SelectedIndex=0;
            var wheel=tabs.GetType().GetMethod("OnMouseWheel",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);
            wheel.Invoke(tabs,new object[]{new System.Windows.Forms.MouseEventArgs(System.Windows.Forms.MouseButtons.None,0,100,100,-120)});
            wheel.Invoke(tabs,new object[]{new System.Windows.Forms.MouseEventArgs(System.Windows.Forms.MouseButtons.None,0,100,100,120)});
            Check(tabs.SelectedIndex==0,"mouse wheel must not switch editors");
        }
        var palette=OdysseyLipSync.UI.OdysseyThemeManager.Palette;
        Check(palette.Accent.ToArgb()==System.Drawing.ColorTranslator.FromHtml("#0D304E").ToArgb(),"central desktop accent");
        using(var dock=new OdysseyLipSync.UI.OdysseyDockManager(new UI.OdysseyPanel(),new UI.OdysseyPanel()))
        {
            dock.Size=new System.Drawing.Size(1100,600);dock.LayoutPath=Path.Combine(directory,"workspace-layout-test.json");
            dock.AddPanel("project","Project",new UI.OdysseyPanel(),"Left");dock.AddPanel("pipeline","Pipeline",new UI.OdysseyPanel(),"LowerLeft");dock.AddPanel("output","Output",new UI.OdysseyPanel(),"LowerLeft");dock.AddPanel("preview","Preview",new UI.OdysseyPanel(),"Right");dock.AddPanel("inspector","Inspector",new UI.OdysseyPanel(),"LowerRight");
            dock.SetLayout("Default");dock.Move("output","Left");dock.HidePanel("inspector");dock.Panels["preview"].ToggleCollapse();dock.SaveLayout();
            dock.SetLayout("Animation Authoring");dock.RestoreLayout();
            Check(dock.Panels["output"].Region=="Left","tab grouping persists");Check(dock.IsPanelVisible("project")&&dock.IsPanelVisible("output"),"inactive tab is not persisted as hidden");Check(!dock.IsPanelVisible("inspector"),"hidden panel persists");Check(dock.Panels["preview"].Collapsed,"collapsed panel persists");
            var fields=typeof(OdysseyLipSync.UI.OdysseyDockManager).GetField("groups_",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);
            var groups=(Dictionary<string,OdysseyLipSync.UI.OdysseyTabControl>)fields.GetValue(dock);
            for(int repeat=0;repeat<3;++repeat)dock.RestoreLayout();
            var found=new HashSet<string>();foreach(var group in groups.Values)foreach(System.Windows.Forms.TabPage page in group.TabPages)Check(found.Add((string)page.Tag),"restoring layout must not duplicate a dock tab");
            Check(found.Count==4,"exactly four non-hidden panels restored");
            foreach(string name in new[]{"Default","Screenplay Editing","Phonetic Analysis","Animation Authoring","Character Preview","Unreal Engine Export"}){dock.SetLayout(name);Check(dock.Preset==name,"workspace preset "+name);}
            dock.SetLayout("Character Preview");Check(!dock.Documents.Panel1Collapsed&&dock.Documents.Panel2Collapsed,"character preset keeps the embedded preview visible and expands its row");dock.SetLayout("Default");Check(!dock.Documents.Panel2Collapsed,"default restores animation after character-only layout");
            foreach(string id in new[]{"project","pipeline","output","preview","inspector"})dock.HidePanel(id);
            dock.Size=new System.Drawing.Size(300,150);dock.SetLayout("Default");Check(dock.IsPanelVisible("project"),"small layout and empty regions recover");
            using(var host=new WF.Form())
            {
                host.ShowInTaskbar=false;host.StartPosition=WF.FormStartPosition.Manual;host.Location=new System.Drawing.Point(-30000,-30000);host.ClientSize=new System.Drawing.Size(1280,750);dock.Dock=WF.DockStyle.Fill;host.Controls.Add(dock);host.Show();WF.Application.DoEvents();
                foreach(var panel in dock.Panels.Values)
                {
                    var header=(WF.ToolStrip)Field(panel,"header_");var menu=(WF.ToolStripItem)Field(panel,"menu_");var close=(WF.ToolStripItem)Field(panel,"close_");
                    var metrics=UI.OdysseyControlSettings.Current;var actionSize=new System.Drawing.Size(UI.OdysseyThemeManager.Scale(panel,metrics.IconWidth+2*metrics.HeaderButtonPadding),UI.OdysseyThemeManager.Scale(panel,metrics.IconHeight+2*metrics.HeaderButtonPadding));
                    int headerContent=Math.Max(metrics.TitleHeight,Math.Max(metrics.ShowPanelIcons?metrics.IconHeight:0,metrics.ShowPanelMenus||metrics.ShowPanelCloseButtons?metrics.IconHeight+2*metrics.HeaderButtonPadding:0));
                    Check(header.Height==UI.OdysseyThemeManager.Scale(panel,headerContent+2*metrics.HeaderPadding+2*metrics.HeaderMargin),panel.Id+" dock header follows configured content height and padding");
                    Check(menu.Available==metrics.ShowPanelMenus&&close.Available==metrics.ShowPanelCloseButtons&&menu.Size==actionSize&&close.Size==actionSize,panel.Id+" docking and hide visibility and hit areas follow configured preferences");
                    foreach(var action in new[]{menu,close})if(action.Visible)Check(Object.ReferenceEquals(header.GetItemAt(new System.Drawing.Point(action.Bounds.Left+action.Width/2,action.Bounds.Top+action.Height/2)),action),panel.Id+" visible header action hit point selects the painted item");
                }
                string headerTheme=UI.OdysseyThemeManager.Preset;
                try
                {
                    foreach(string theme in new[]{headerTheme,headerTheme=="Dark"?"Light":"Dark"})
                    {
                        UI.OdysseyThemeManager.SetPreset(theme);UI.OdysseyThemeManager.Apply(host);WF.Application.DoEvents();
                        foreach(var panel in dock.Panels.Values)foreach(string field in new[]{"menu_","close_"})
                        {
                            var action=(WF.ToolStripItem)Field(panel,field);var metrics=UI.OdysseyControlSettings.Current;int size=UI.OdysseyThemeManager.Scale(panel,Math.Max(metrics.IconWidth,metrics.IconHeight));
                            Check(action.Image!=null&&action.Image.Width==size&&action.Image.Height==size&&action.DisplayStyle==WF.ToolStripItemDisplayStyle.Image,panel.Id+" retains configured "+field+" artwork dimensions after theme application in "+theme);
                        }
                    }
                }
                finally{UI.OdysseyThemeManager.SetPreset(headerTheme);UI.OdysseyThemeManager.Apply(host);}
                var preview=dock.Panels["preview"];var inspector=dock.Panels["inspector"];var previewContent=preview.Content;var inspectorContent=inspector.Content;
                dock.FloatPanel("preview");dock.DockWith("inspector","preview");WF.Application.DoEvents();var floating=preview.Floating;
                Check(floating!=null&&inspector.Floating==floating&&((WF.TabControl)floating.Controls[0]).TabCount==2,"panels share a detached custom tab group");
                dock.HidePanel("inspector");WF.Application.DoEvents();Check(!floating.IsDisposed&&preview.Floating==floating&&!dock.IsPanelVisible("inspector"),"hiding one floating tab preserves the other panel");
                dock.ShowPanel("inspector");dock.DockWith("inspector","preview");dock.SaveLayout();dock.ReturnFloatingWindow(floating);dock.RestoreLayout();WF.Application.DoEvents();
                floating=preview.Floating;Check(floating!=null&&inspector.Floating==floating&&((WF.TabControl)floating.Controls[0]).TabCount==2,"restoring saved layout reconstructs the shared floating group");
                dock.DockWith("inspector","project");WF.Application.DoEvents();Check(inspector.Floating==null&&inspector.Region=="Left"&&!floating.IsDisposed,"one floating tab docks into an existing workspace group without closing its peer");
                dock.ReturnPanel("inspector");floating.Close();WF.Application.DoEvents();
                Check(preview.Floating==null&&inspector.Region==inspector.Home&&preview.Region==preview.Home,"closing the detached group and Return restore original regions");
                Check(Object.ReferenceEquals(preview.Content,previewContent)&&Object.ReferenceEquals(inspector.Content,inspectorContent)&&!previewContent.IsDisposed&&!inspectorContent.IsDisposed,"docking preserves the existing control instances and their state");
                host.Controls.Remove(dock);
            }
            Check(dock.DockingEnabled,"reusable docking remains implemented");dock.DockingEnabled=false;dock.FloatPanel("preview");Check(dock.Panels["preview"].Floating==null,"disabled docking cannot float panels");
        }
        using(var grid=new OdysseyLipSync.UI.OdysseyDataGrid())
        {
            var column=new System.Windows.Forms.DataGridViewTextBoxColumn{DataPropertyName="Text"};grid.Columns.Add(column);
            var rows=new List<DialogueLine>();for(int i=0;i<20000;i++)rows.Add(new DialogueLine{Text="Line "+i});grid.BindVirtual(rows);
            Check(grid.VirtualMode&&grid.RowCount==20000&&Object.ReferenceEquals(grid.RowItem(19999),rows[19999]),"screenplay grid virtual rows preserve model identity");
        }
        using(var backend=new Odyssey.Classes.Systems.SoundSystem.Playback.WindowsAudioPlaybackBackend()){backend.LoadBytes(new PcmAudio(8000,1,new float[8000]).ToWave());backend.SetRate(.5);backend.SetRate(2);backend.SetRate(1);Check(backend.DurationMilliseconds>900,"real audio device accepts playback speed changes");}
        var target=new DialogueProject();var sections=new OdysseyLipSync.UI.OdysseyPropertySections();sections.Add("Project",target,new[]{"Name"},false);var property=sections.GetProperties()[0];property.SetValue(sections,"Inspector edit");Check(target.Name=="Inspector edit"&&property.Category=="Project","property sections write through to actual model");
        using(var inspector=new OdysseyLipSync.UI.OdysseyPropertyInspector()){
            var project=new DialogueProject();var section=new OdysseyLipSync.UI.OdysseyPropertySections();section.Add("Facial articulation",project,new[]{"FramesPerSecond"},false);inspector.SelectedObject=section;
            var fields=typeof(OdysseyLipSync.UI.OdysseyPropertyInspector).GetField("editors_",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);
            var editors=(Dictionary<string,System.Windows.Forms.Control>)fields.GetValue(inspector);var editor=(System.Windows.Forms.NumericUpDown)editors["Facial articulation/FramesPerSecond"];int edits=0;inspector.Edited+=delegate{edits++;};editor.Value=30;
            Check(project.FramesPerSecond==30&&edits==1,"custom numeric inspector writes actual project and emits one edit");
            var next=new OdysseyLipSync.UI.OdysseyPropertySections();next.Add("Facial articulation",project,new[]{"FramesPerSecond"},false);inspector.SelectedObject=next;Check(Object.ReferenceEquals(editor,editors["Facial articulation/FramesPerSecond"]),"inspector reuses editors on model refresh");
            using(var host=new System.Windows.Forms.Form()){
                host.ShowInTaskbar=false;host.StartPosition=System.Windows.Forms.FormStartPosition.Manual;host.Location=new System.Drawing.Point(-30000,-30000);host.Controls.Add(inspector);host.Show();
                foreach(int width in new[]{220,360,240}){
                    host.ClientSize=new System.Drawing.Size(width,480);inspector.ExpandCategory("Facial articulation");host.PerformLayout();
                    Check(editor.Visible&&editor.Width>100&&editor.Parent.Top==UI.OdysseyThemeManager.Scale(inspector,UI.OdysseyControlSettings.Current.ButtonHeight),"expanded inspector editor is visible beneath the configured header height");
                    Check(editor.Parent.ClientRectangle.Contains(editor.Bounds),"inspector does not clip its field");
                }
                foreach(string theme in new[]{"Light","Dark"}){
                    OdysseyLipSync.UI.OdysseyThemeManager.SetPreset(theme);OdysseyLipSync.UI.OdysseyThemeManager.Apply(host);
                    Check(editor.BackColor==UI.OdysseyThemeManager.Palette.Panel&&editor.ForeColor==UI.OdysseyThemeManager.Palette.Text,"inspector field surface retains theme text contrast: "+theme);
                    using(var capture=new System.Drawing.Bitmap(host.Width,host.Height)){host.DrawToBitmap(capture,new System.Drawing.Rectangle(0,0,host.Width,host.Height));capture.Save(Path.Combine(directory,"inspector-"+theme+".png"));}
                }
                host.Controls.Remove(inspector);
            }
            OdysseyLipSync.UI.OdysseyThemeManager.SetPreset("Light");
        }
        using(var session=new OdysseyLipSync.Application.DocumentSession()){
            session.AddLine();var animation=new FacialAnimation{Duration=2,DialogueId=session.SelectedLine.Id};var curve=new FacialCurve{Channel="jawOpen"};curve.Keys.Add(new FacialKey{Time=.5,Value=.5});curve.Keys.Add(new FacialKey{Time=1.5,Value=.5});animation.Curves.Add(curve);session.SelectedLine.Animation=animation;session.Notify();
            using(var graph=new OdysseyLipSync.Controls.AnimationGraphControl(session)){
                graph.Size=new System.Drawing.Size(1000,500);graph.UseWorkspaceTabs();var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;var method=graph.GetType().GetMethod("KeyPoint",flags);var point=(System.Drawing.PointF)method.Invoke(graph,new object[]{curve.Keys[0]});
                var values=(System.Windows.Forms.ToolStrip)graph.GetType().GetField("valuesBar_",flags).GetValue(graph);
                Check(values.Visible&&values.Items.Count>=7,"workspace retains time, value and tangent controls");
                var toolbar=(System.Windows.Forms.ToolStrip)graph.GetType().GetField("mainBar_",flags).GetValue(graph);
                var box=(UI.OdysseyButton)Field(graph,"boxTool_");
                Check(toolbar.Controls.Contains(box)&&box.AccessibleName=="Box select"&&box.Image!=null,"selection tool retains its accessible name and icon");
                var down=graph.GetType().GetMethod("OnMouseDown",flags);var move=graph.GetType().GetMethod("OnMouseMove",flags);var up=graph.GetType().GetMethod("OnMouseUp",flags);int x=(int)point.X,y=(int)point.Y;
                down.Invoke(graph,new object[]{new System.Windows.Forms.MouseEventArgs(System.Windows.Forms.MouseButtons.Left,1,x,y,0)});move.Invoke(graph,new object[]{new System.Windows.Forms.MouseEventArgs(System.Windows.Forms.MouseButtons.Left,1,x+60,y-20,0)});up.Invoke(graph,new object[]{new System.Windows.Forms.MouseEventArgs(System.Windows.Forms.MouseButtons.Left,1,x+60,y-20,0)});
                Check(session.Animation.Curves[0].Keys[0].Time>.5&&session.Animation.Curves[0].Keys[0].Value>.5,"compact curve coordinates preserve drag editing");session.Undo();Near(session.Animation.Curves[0].Keys[0].Time,.5,0,"compact curve drag undo");
                graph.SetView(true,false,"");var track=graph.GetType().GetMethod("TrackKeyPoint",flags);var key=(System.Drawing.PointF)track.Invoke(graph,new object[]{0,session.Animation.Curves[0].Keys[0]});int hit=(int)graph.GetType().GetMethod("DopeTrackAt",flags).Invoke(graph,new object[]{(int)key.Y});Check(hit==0,"compact dope keys agree with row hit testing");
                var extra=new FacialCurve{Channel="CTRL_expressions_eyeBlinkL",Visible=false,RigBaked=true};extra.Keys.Add(new FacialKey{Time=0,Value=.3});animation=session.Animation;animation.Curves.Add(extra);session.Notify();graph.SetView(false,false,"jaw");
                var tree=(System.Windows.Forms.TreeView)graph.GetType().GetField("trackTree_",flags).GetValue(graph);graph.GetType().GetMethod("TrackSelected",flags).Invoke(graph,new object[]{tree,new System.Windows.Forms.TreeViewEventArgs(tree.Nodes[0])});
                Check((bool)graph.GetType().GetField("master_",flags).GetValue(graph),"master root selects overlay mode");graph.GetType().GetMethod("StartSampling",flags).Invoke(graph,new object[]{null,EventArgs.Empty});var sampler=(System.ComponentModel.BackgroundWorker)graph.GetType().GetField("sampler_",flags).GetValue(graph);var wait=System.Diagnostics.Stopwatch.StartNew();while(sampler.IsBusy&&wait.ElapsedMilliseconds<2000){System.Windows.Forms.Application.DoEvents();Thread.Sleep(2);}System.Windows.Forms.Application.DoEvents();
                var samples=(System.Collections.IDictionary)graph.GetType().GetField("samples_",flags).GetValue(graph);Check(samples!=null&&samples.Count==2,"master overlays hidden and filtered FDS channels too");
                string original=session.Snapshot();graph.GetType().GetMethod("OnMouseDoubleClick",flags).Invoke(graph,new object[]{new System.Windows.Forms.MouseEventArgs(System.Windows.Forms.MouseButtons.Left,2,400,180,0)});Check(session.Snapshot()==original,"master cannot accidentally insert keys");

            }
        }
        using(var output=new UI.OdysseyOutputView())using(var host=new WF.Form())
        {
            host.ShowInTaskbar=false;host.StartPosition=WF.FormStartPosition.Manual;host.Location=new System.Drawing.Point(-30000,-30000);host.Size=new System.Drawing.Size(650,240);host.Controls.Add(output);
            var text=(WF.RichTextBox)Field(output,"text_");output.Write("Info","Hidden diagnostic");Check(text.TextLength==0,"hidden output defers rendering");host.Show();WF.Application.DoEvents();Check(text.Text.Contains("Hidden diagnostic"),"showing output flushes cached messages");
            output.LoadLog("Processing line 1\nProcessing line 2");Check(text.Text.Contains("Hidden diagnostic")&&text.Text.Contains("Processing line 2"),"loading processing output preserves application diagnostics");
            var source=(WF.ComboBox)Field(output,"source_");source.SelectedItem="Processing";Check(!text.Text.Contains("Hidden diagnostic")&&text.Text.Contains("Processing line 1"),"output source selection filters text");source.SelectedItem="Application";
            output.Write("Error","Visible error");((WF.ComboBox)Field(output,"filter_")).SelectedItem="Error";Check(text.Text.Contains("Visible error")&&!text.Text.Contains("Hidden diagnostic"),"output severity filter works");
            ((WF.ToolStripButton)Field(output,"wrap_")).PerformClick();Check(text.WordWrap,"output toggles word wrapping");
            bool closed=false;output.CloseRequested+=delegate{closed=true;};output.GetType().GetMethod("OutputKey",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).Invoke(output,new object[]{text,new WF.KeyEventArgs(WF.Keys.Escape)});Check(closed,"Escape requests output hiding");
            host.Hide();output.Write("Warning","Deferred warning");Check(!text.Text.Contains("Deferred warning"),"hidden output stays deferred");((WF.ComboBox)Field(output,"filter_")).SelectedIndex=0;host.Show();WF.Application.DoEvents();Check(text.Text.Contains("Deferred warning"),"restoring output retains cached diagnostics");
            text.Dispose();output.Write("Info","Late child diagnostic");output.Dispose();output.Write("Info","Late diagnostic");output.LoadLog("Late log");Check(output.IsDisposed,"late diagnostics do not recreate disposed output");
        }
        var manager=new OdysseyLipSync.UI.OdysseyCommandManager();int calls=0;bool enabled=true;manager.Register("save","Save",delegate(string id){calls++;},delegate(string id){return enabled;});using(var menu=new UI.OdysseyMenuItem())using(var button=new UI.OdysseyToolbarButton()){manager.Bind(menu,"save");manager.Bind(button,"save");menu.PerformClick();button.PerformClick();enabled=false;manager.Refresh();manager.Invoke("save");Check(calls==2&&!menu.Enabled&&!button.Enabled,"shared menu/toolbar command and availability");}
        using(var session=new OdysseyLipSync.Application.DocumentSession())
        {
            session.AddLine();session.SelectedLine.Animation=new FacialAnimation{Duration=1,DialogueId=session.SelectedLine.Id};session.Notify();session.PlaybackRate=2;session.Seek(.99);session.Play();Thread.Sleep(20);session.Tick();Check(!session.IsPlaying&&session.Position==0,"natural playback end returns to beginning");
            session.LoopPlayback=true;session.LoopSelection=true;session.LoopStart=.2;session.LoopEnd=.4;session.Seek(.39);session.Play();Thread.Sleep(20);session.Tick();Near(session.Position,.2,.001,"range loop uses shared clock");session.Stop();session.SetAudio(new PcmAudio(8000,1,new float[8000]));Check(!session.LoopSelection,"loop region cleared when recording changes");Reject(delegate{session.PlaybackRate=double.NaN;},"invalid playback speed");
        }
    }
    private static void GenerationCurveSettings(string directory)
    {
        var settings=new CurveGenerationSettings{CustomBezier=true,OutWeight=.65,InWeight=.2,OutSlope=.15,InSlope=.4,ReductionTolerance=0};
        var curve=new FacialCurve{Channel="jawOpen"};curve.Keys.Add(new FacialKey{Time=0,Value=.1});curve.Keys.Add(new FacialKey{Time=2,Value=.9});
        FacialAnimationGenerator.ConfigureCurve(curve,FacialInterpolation.Bezier,settings);
        Near(curve.Keys[0].OutWeight,.65,0,"custom outgoing weight");Near(curve.Keys[1].InWeight,.2,0,"custom incoming weight");Near(curve.Keys[0].OutTangent,.06,1e-12,"custom outgoing slope scaled by duration");Near(curve.Keys[1].InTangent,.16,1e-12,"custom incoming slope scaled by duration");
        var copied=FacialAnimationGenerator.Copy(curve);copied.Keys[0].Value=.8;Near(curve.Keys[0].Value,.1,0,"worker copy isolated from live keys");
        var phones=new PhonemeResource();phones.Items.Add(new TimedPhoneme{Symbol="AA",Start=.1,End=.4});phones.Items.Add(new TimedPhoneme{Symbol="SIL",Start=.4,End=.8});
        var raw=FacialAnimationGenerator.Generate(phones,60,1,null,.08,FacialInterpolation.Bezier,settings);var fitted=settings.Copy();fitted.ReductionTolerance=.02;
        var fit=FacialAnimationGenerator.Generate(phones,60,1,null,.08,FacialInterpolation.Bezier,fitted);Check(fit.Curves[0].Keys.Count<=raw.Curves[0].Keys.Count,"fitting tolerance reduces keys");Check(raw.GenerationSettings.Matches(settings),"animation records generation settings");
        Check(PerformanceResourceSerializer.ReadAnimation(PerformanceResourceSerializer.WriteAnimation(raw)).GenerationSettings.Matches(settings),"generation settings round trip");
        for(int i=0;i<raw.Curves.Count;++i){var expected=FacialAnimationGenerator.Copy(raw.Curves[i]);FacialAnimationGenerator.ConfigureCurve(expected,FacialInterpolation.Bezier,settings);for(int n=0;n<50;++n)Near(expected.Evaluate(n*.016),raw.Curves[i].Evaluate(n*.016),1e-10,"preview/generation evaluator parity");}
        raw.Curves[0].Locked=true;var protectedCurve=FacialAnimationGenerator.Generate(phones,60,1,raw,.08,FacialInterpolation.EaseOut,fitted);Near(protectedCurve.Curves[0].Keys[0].OutWeight,raw.Curves[0].Keys[0].OutWeight,0,"custom generation protects locked tracks");
        foreach(double invalid in new[]{double.NaN,double.PositiveInfinity,-.1,.1}){var bad=settings.Copy();bad.ReductionTolerance=invalid;Reject(bad.Validate,"invalid fitting tolerance");}
        string workspace=Path.Combine(directory,"generation-options-"+Guid.NewGuid().ToString("N").Substring(0,8));var workflow=OdysseyLipSync.Application.ProductionWorkflow.Create(workspace);workflow.Manifest.GenerationSettings=settings;workflow.Save();Check(OdysseyLipSync.Application.ProductionWorkflow.Open(workflow.ProjectFilePath).Manifest.GenerationSettings.Matches(settings),"workspace settings persisted");
    }
    private static void GenerationSettingsResponsiveness(string directory)
    {
        using(var session=new OdysseyLipSync.Application.DocumentSession())
        {
            session.AddLine();var animation=new FacialAnimation{Duration=100,DialogueId=session.SelectedLine.Id};
            var curve=new FacialCurve{Channel="jawOpen"};for(int i=0;i<2;i++)curve.Keys.Add(new FacialKey{Time=i,Value=.5});animation.Curves.Add(curve);session.SelectedLine.Animation=animation;session.Notify();
            var original=session.CaptureGenerationSettings();int full=0,changed=0;session.Changed+=delegate{full++;};session.GenerationSettingsChanged+=delegate{changed++;};
            var next=original.Copy();next.Interpolation=FacialInterpolation.Bezier;next.Settings.CustomBezier=true;next.Settings.OutWeight=.6;
            session.CommitGenerationSettings(next);next.Settings.OutWeight=.8;
            Check(full==0&&changed==1,"generation edit does not refresh or serialize the whole document");Near(session.Project.GenerationSettings.OutWeight,.6,0,"generation settings history owns its values");
            session.Undo();Check(session.CaptureGenerationSettings().Matches(original),"generation undo restores all settings");session.Redo();Near(session.Project.GenerationSettings.OutWeight,.6,0,"generation redo restores handles");Check(Object.ReferenceEquals(animation,session.Animation),"generation history preserves animation object and keys");
            int count=changed;session.CommitGenerationSettings(session.CaptureGenerationSettings());Check(count==changed,"generation no-op creates no history");var invalid=original.Copy();invalid.AnticipationSeconds=double.NaN;Reject(delegate{session.CommitGenerationSettings(invalid);},"invalid generation settings rejected without changing live state");
            session.SetScreenplay("settings history");session.Undo();session.Undo();Check(session.CaptureGenerationSettings().Matches(original),"generation undo works after full snapshot restore");session.Redo();session.Redo();Check(session.Project.Screenplay=="settings history"&&session.Project.GenerationSettings.CustomBezier,"mixed settings and snapshot redo");
            using(var host=new System.Windows.Forms.Form())using(var workflow=new OdysseyLipSync.Controls.ProductionWorkflowControl(session))
            {
                host.ShowInTaskbar=false;host.StartPosition=System.Windows.Forms.FormStartPosition.Manual;host.Location=new System.Drawing.Point(-30000,-30000);host.Controls.Add(workflow);host.Show();
                string folder=Path.Combine(directory,"async-generation-"+Guid.NewGuid().ToString("N").Substring(0,8));var model=OdysseyLipSync.Application.ProductionWorkflow.Create(folder);string path=model.ProjectFilePath;workflow.OpenProduction(path);
                // Populate after constructing the UI: measure the settings path, not document loading.
                var dense=session.Animation.Curves[0];dense.Keys.Clear();for(int i=0;i<30000;i++)dense.Keys.Add(new FacialKey{Time=i/300.0,Value=(i%100)/100.0});
                var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
                var setup=(OdysseyLipSync.Controls.FacialSetupControl)workflow.GetType().GetField("facialSetup_",flags).GetValue(workflow);
                var edited=workflow.GetType().GetMethod("GenerationEdited",flags);
                var watch=System.Diagnostics.Stopwatch.StartNew();full=0;
                for(int i=0;i<20;i++){setup.BindGeneration(60,.09,FacialInterpolation.AutoClamped,new CurveGenerationSettings{ReductionTolerance=.001*i});edited.Invoke(workflow,new object[]{null,EventArgs.Empty});}
                watch.Stop();Console.WriteLine("20 queued interpolation changes with 30,000 keys: "+watch.ElapsedMilliseconds+" ms");
                Check(workflow.IsBusy,"interpolation edit returns while background work is pending");Check(full==0,"queued interpolation edits never refresh whole project");
                var timeout=System.Diagnostics.Stopwatch.StartNew();while(workflow.HasBackgroundWork&&timeout.Elapsed.TotalSeconds<10){System.Windows.Forms.Application.DoEvents();System.Threading.Thread.Sleep(5);}
                Check(!workflow.HasBackgroundWork,"queued generation settings finish");Near(session.Project.GenerationSettings.ReductionTolerance,.019,1e-9,"latest rapid edit wins in live project");Near(OdysseyLipSync.Application.ProductionWorkflow.Open(path).Manifest.GenerationSettings.ReductionTolerance,.019,1e-9,"latest rapid edit wins on disk");Check(full==0,"worker completion does not refresh whole document");
                session.Undo();timeout.Restart();while(workflow.HasBackgroundWork&&timeout.Elapsed.TotalSeconds<10){System.Windows.Forms.Application.DoEvents();System.Threading.Thread.Sleep(5);}Check(OdysseyLipSync.Application.ProductionWorkflow.Open(path).Manifest.GenerationSettings.Matches(session.Project.GenerationSettings),"generation undo persists asynchronously");
                session.Redo();timeout.Restart();while(workflow.HasBackgroundWork&&timeout.Elapsed.TotalSeconds<10){System.Windows.Forms.Application.DoEvents();System.Threading.Thread.Sleep(5);}Near(OdysseyLipSync.Application.ProductionWorkflow.Open(path).Manifest.GenerationSettings.ReductionTolerance,.019,1e-9,"generation redo persists asynchronously");
                string valid=File.ReadAllText(path);File.WriteAllText(path,"{}");setup.BindGeneration(30,.05,FacialInterpolation.Linear,new CurveGenerationSettings());edited.Invoke(workflow,new object[]{null,EventArgs.Empty});
                timeout.Restart();while(workflow.HasBackgroundWork&&timeout.Elapsed.TotalSeconds<10){System.Windows.Forms.Application.DoEvents();System.Threading.Thread.Sleep(5);}
                Check(workflow.WorkspaceStatus.Contains("could not be saved"),"worker failure is reported on UI thread");Near(session.Project.GenerationSettings.ReductionTolerance,.019,1e-9,"failed save preserves live settings");Check(session.Project.FramesPerSecond==60,"failed save preserves frame rate");File.WriteAllText(path,valid);
                host.Close();
            }
        }
    }
    private static void CompactCurveHistory(string directory)
    {
        using(var session=new OdysseyLipSync.Application.DocumentSession())
        {
            session.AddLine();var animation=new FacialAnimation{Duration=2,DialogueId=session.SelectedLine.Id};
            foreach(string name in new[]{"jawOpen","lipClose"}){var c=new FacialCurve{Channel=name};c.Keys.Add(new FacialKey{Time=0,Value=.1});c.Keys.Add(new FacialKey{Time=1,Value=.5});animation.Curves.Add(c);}session.SelectedLine.Animation=animation;session.Notify();session.Save(Path.Combine(directory,"compact-history.json"));
            int full=0,light=0;session.Changed+=delegate{full++;};session.CurvesChanged+=delegate{light++;};
            var state=session.BeginCurveEdit(new[]{0,1});animation.Curves[0].Keys[1].Time=1.2;animation.Curves[1].Keys[1].Value=.8;session.CommitCurveEdit(state);
            Check(full==0&&light==1,"curve commit skips whole document refresh");Check(session.FastIsDirty&&session.IsDirty,"compact edit marks dirty");
            session.Undo();Near(session.Animation.Curves[0].Keys[1].Time,1,0,"compact multi-track undo");Check(!session.FastIsDirty&&!session.IsDirty,"undo to saved revision clears dirty");session.Redo();Near(session.Animation.Curves[1].Keys[1].Value,.8,0,"compact multi-track redo");
            session.SetScreenplay("Changed screenplay");session.Undo();Check(session.Project.Screenplay=="","snapshot undo after curve edit");session.Undo();Near(session.Animation.Curves[1].Keys[1].Value,.5,0,"curve undo after snapshot restore");session.Redo();session.Redo();Check(session.Project.Screenplay=="Changed screenplay","mixed history redo ordering");
            var cancel=session.BeginCurveEdit(new[]{0});session.Animation.Curves[0].Keys[0].Value=.7;session.CancelCurveEdit(cancel);Near(session.Animation.Curves[0].Keys[0].Value,.1,0,"cancel restores curve only");
            var invalid=session.BeginCurveEdit(new[]{0});session.Animation.Curves[0].Keys[0].Time=2;Reject(delegate{session.CommitCurveEdit(invalid);},"invalid edit rolls back");Near(session.Animation.Curves[0].Keys[0].Time,0,0,"invalid edit rollback");
            int events=light;var noop=session.BeginCurveEdit(new[]{0});session.CommitCurveEdit(noop);Check(light==events,"click without movement creates no transaction");
            session.Seek(.2);session.AddMarker();session.Seek(.4);session.AddMarker();string snapshot=session.Snapshot();session.SelectedLine.Markers[0].Name="Edited marker";session.CommitProperties(snapshot);session.Undo();session.Undo();Check(session.SelectedLine.Markers.Count==1&&session.SelectedLine.Markers[0].Name!="Edited marker","marker history isolated from later property edits");session.Redo();session.Redo();Check(session.SelectedLine.Markers[0].Name=="Edited marker","mixed marker/property redo");
            full=0;var watch=System.Diagnostics.Stopwatch.StartNew();for(int i=0;i<100;++i){var edit=session.BeginCurveEdit(new[]{0});session.Animation.Curves[0].Keys[1].Value=i%2==0?.6:.7;session.CommitCurveEdit(edit);}watch.Stop();Console.WriteLine("100 compact curve commits: "+watch.ElapsedMilliseconds+" ms");Check(full==0,"repeated curve edits never refresh whole document");
        }
    }
    private static void SourceCurveEditing(string directory)
    {
        var curve=new FacialCurve{Channel="jawOpen"};
        curve.Keys.Add(new FacialKey{Time=0,Value=0});curve.Keys.Add(new FacialKey{Time=1,Value=1});curve.Keys.Add(new FacialKey{Time=2,Value=.25});
        foreach(FacialInterpolation mode in Enum.GetValues(typeof(FacialInterpolation)))
        {
            curve.SetInterpolation(0,mode);curve.SetInterpolation(1,mode);
            Near(curve.Evaluate(0),0,0,"interpolation starts on key "+mode);Near(curve.Evaluate(1),1,0,"interpolation lands on key "+mode);
            for(int i=0;i<=200;++i){double value=curve.Evaluate(i/100.0);Check(value>=0&&value<=1,"interpolation bounded "+mode);}
        }
        curve.SetInterpolation(0,FacialInterpolation.EaseIn);Near(curve.Evaluate(.25),.015625,1e-8,"ease in accelerates");
        curve.SetInterpolation(0,FacialInterpolation.EaseOut);Near(curve.Evaluate(.25),.578125,1e-8,"ease out decelerates");
        curve.SetInterpolation(0,FacialInterpolation.EaseInOut);Near(curve.Evaluate(.25),.0625,1e-8,"ease in out quarter");
        curve.SetInterpolation(0,FacialInterpolation.AutoClamped);curve.SetInterpolation(1,FacialInterpolation.AutoClamped);
        Near(curve.AutoTangent(1),0,0,"auto tangent flattens extrema");double prior=-1;
        for(int i=0;i<=100;++i){double value=curve.Evaluate(i/100.0);Check(value>=prior,"auto clamped monotone");prior=value;}
        curve.SetInterpolation(0,FacialInterpolation.Bezier);curve.Keys[0].OutTangent=0;curve.Keys[1].InTangent=0;
        Near(curve.Evaluate(.25),.15625,1e-6,"Bezier default weights match smoothstep");
        curve.Keys[0].OutWeight=.75;Check(Math.Abs(curve.Evaluate(.25)-.15625)>.02,"Bezier weight changes timing");
        var animation=new FacialAnimation{Duration=2};animation.Curves.Add(curve);
        var round=PerformanceResourceSerializer.ReadAnimation(PerformanceResourceSerializer.WriteAnimation(animation));Near(round.Curves[0].Keys[0].OutWeight,.75,0,"Bezier handles persist");
        var phones=new PhonemeResource();phones.Items.Add(new TimedPhoneme{Symbol="AA",Start=0,End=.4});
        var generated=FacialAnimationGenerator.Generate(phones,60,1,null,.08,FacialInterpolation.EaseInOut);
        Check(generated.GenerationInterpolation==FacialInterpolation.EaseInOut,"generation records source interpolation");
        foreach(var c in generated.Curves)foreach(var k in c.Keys)Check(k.Interpolation==FacialInterpolation.EaseInOut,"generation assigns mode before bake");
        generated.Curves[0].Manual=true;generated.Curves[0].Keys[0].Interpolation=FacialInterpolation.Bezier;generated.Curves[0].Keys[0].OutWeight=.71;
        var rebuilt=FacialAnimationGenerator.Generate(phones,60,1,generated,.08,FacialInterpolation.AutoClamped);
        Near(rebuilt.Curves[0].Keys[0].OutWeight,.71,0,"regeneration retains manual handles");Check(rebuilt.Curves[0].Keys[0].Interpolation==FacialInterpolation.Bezier,"manual mode survives regeneration");
        using(var session=new OdysseyLipSync.Application.DocumentSession())
        {
            session.AddLine();var audio=new PcmAudio(8000,1,new float[8000]);session.SetAudio(audio);
            var report=new DialogueAudioMatchReport();report.Matches.Add(new DialogueAudioMatch{Character="VITIATE",Text="Revan.",Start=0,End=1,NeedsReview=true});session.SetMatches(report);session.Seek(.25);
            Check(session.Subtitle=="VITIATE: Revan.","review annotation excluded from subtitle");session.AddMarker();
            Check(session.SelectedLine.Markers.Count==1,"M adds marker");session.AddMarker();Check(session.SelectedLine.Markers.Count==1,"duplicate marker ignored");
            string saved=Path.Combine(directory,"curve-markers.json");session.Save(saved);Near(DialogueProjectSerializer.Load(saved).Lines[0].Markers[0].Time,.25,0,"marker saved");
            session.Undo();Check(session.SelectedLine.Markers.Count==0&&session.Audio==audio,"undo retains audio");session.Redo();Check(session.SelectedLine.Markers.Count==1&&session.Subtitle=="VITIATE: Revan.","redo retains captions");
            var timer=System.Diagnostics.Stopwatch.StartNew();for(int i=0;i<1000;++i)session.Seek((i%100)/100.0);timer.Stop();Near(session.Position,.99,1e-12,"latest scrub wins immediately");Console.WriteLine("1000 UI seeks: "+timer.ElapsedMilliseconds+" ms");
            session.Stop();Near(session.Position,0,0,"stop rewinds");session.Play();session.Pause();Check(!session.IsPlaying,"separate pause");
            session.Seek(.85);session.Play();timer.Restart();while(session.IsPlaying&&timer.ElapsedMilliseconds<5000){Thread.Sleep(10);session.Tick();}
            Check(!session.IsPlaying&&session.Position==0,"natural audio completion rewinds");session.Play();Thread.Sleep(80);session.Tick();Check(session.IsPlaying,"completed recording can replay");session.Stop();
        }
    }
    private static void FrameRateDefaults()
    {
        Check(new DialogueProject().FramesPerSecond==60,"new projects sample at 60 FPS");
        Check(new FacialAnimation().FramesPerSecond==60,"new animation resources default to 60 FPS");
        var project=new DialogueProject();project.FramesPerSecond=30;
        Check(DialogueProjectSerializer.Deserialize(DialogueProjectSerializer.Serialize(project)).FramesPerSecond==30,"legacy 30 FPS remains explicit and supported");
        Check(new OdysseyLipSync.Application.ProductionManifest().FramesPerSecond==60,"production defaults to 60 FPS");
        using(var session=new OdysseyLipSync.Application.DocumentSession())Check(session.PreviewFramesPerSecond==60,"preview defaults to 60 independently of source sampling");
    }
    private static void PreviewEditorDiscovery(string directory)
    {
        string project=Path.GetFullPath(Path.Combine(directory,"Preview Project/Face.uproject"));
        string frame=Path.GetFullPath(Path.Combine(directory,"Existing stream/frame.json")),found=null;
        string command="\"C:\\Unreal Engine\\UnrealEditor.exe\" \""+project+"\" -NoLiveCoding -OdysseyFaceFrame=\""+frame+"\"";
        Check(OdysseyLipSync.Unreal.FacePreviewBridge.TryEditorEndpoint(command,project,ref found)&&found==frame,"existing editor endpoint with spaces");
        Check(OdysseyLipSync.Unreal.FacePreviewBridge.TryEditorEndpoint(command.Replace("\" "+"\""+project,"\" -project=\""+project),project,ref found)&&found==frame,"explicit project argument");
        Check(OdysseyLipSync.Unreal.FacePreviewBridge.TryEditorEndpoint(command,project.ToUpperInvariant().Replace('\\','/'),ref found),"project paths normalized case insensitively");
        Check(!OdysseyLipSync.Unreal.FacePreviewBridge.TryEditorEndpoint(command,Path.Combine(directory,"Other/Face.uproject"),ref found)&&found==null,"different project does not reuse unrelated editor");
        Check(!OdysseyLipSync.Unreal.FacePreviewBridge.TryEditorEndpoint(command+" -run=Automation",project,ref found),"commandlet is not an interactive editor");
        Check(!OdysseyLipSync.Unreal.FacePreviewBridge.TryEditorEndpoint(command+" -game",project,ref found),"game session is not reused as editor");
        Check(OdysseyLipSync.Unreal.FacePreviewBridge.TryEditorEndpoint("UnrealEditor.exe \""+project+"\"",project,ref found)&&found==Path.GetFullPath(Path.Combine(Path.GetDirectoryName(project),"Saved/OdysseyPreview/frame.json")),"externally opened project uses its default native endpoint");
        Check(!OdysseyLipSync.Unreal.FacePreviewBridge.TryEditorEndpoint(null,project,ref found),"unavailable command line rejected");
    }
    private static void SpeechPreparation()
    {
        var phones=new PhonemeResource();
        phones.Items.Add(new TimedPhoneme{Symbol="SIL",Start=0,End=.5});
        phones.Items.Add(new TimedPhoneme{Symbol="F",Start=.5,End=.65});
        phones.Items.Add(new TimedPhoneme{Symbol="AA",Start=.65,End=.9});
        phones.Items.Add(new TimedPhoneme{Symbol="M",Start=.9,End=1.0});
        phones.Items.Add(new TimedPhoneme{Symbol="SIL",Start=1.0,End=1.5});
        foreach(int fps in new[]{24,25,30,48,50,60,120})
        {
            var a=FacialAnimationGenerator.Generate(phones,fps,.5,null,.08);
            Check(a.Evaluate("lowerLipBite",.48)>.38,"F contact prepared before sound "+fps);
            Near(a.Evaluate("lowerLipBite",.6),.68,1e-7,"F reaches soft contact independent of intensity "+fps);
            Check(a.Evaluate("jawOpen",.6)<=.150001,"F jaw does not retain wide vowel opening "+fps);
            Near(a.Evaluate("lipClose",.95),1,1e-9,"M seal survives anticipation "+fps);
            Near(a.Evaluate("jawOpen",1.1),0,1e-9,"no articulation tail in silence "+fps);
            Near(a.Evaluate("lipClose",.3),1,1e-9,"sustained silence closed "+fps);
            var mapped=MetaHumanFaceMap.BakePreview(a,null,CancellationToken.None);
            Check(mapped.Evaluate("CTRL_expressions_mouthLowerLipBiteL",.48)>.38,"baked Unreal contact shares anticipation "+fps);
        }
        var zero=FacialAnimationGenerator.Generate(phones,120,1,null,0);
        Near(zero.Evaluate("lowerLipBite",.48),0,1e-9,"zero preparation disables lead");
        var longLead=FacialAnimationGenerator.Generate(phones,120,1,null,.16);
        Check(longLead.Evaluate("lowerLipBite",.4)>.1,"configurable longer preparation");
        Check(phones.Items[1].Start==.5 && phones.Items[1].End==.65,"acoustic timings immutable");
        var restored=PerformanceResourceSerializer.ReadAnimation(PerformanceResourceSerializer.WriteAnimation(longLead));
        Near(restored.AnticipationSeconds,.16,0,"baked anticipation metadata round trip");
        Check(restored.ArticulationVersion==FacialAnimationGenerator.CurrentVersion,"generator revision round trip");
        Reject(delegate{FacialAnimationGenerator.Generate(phones,30,1,null,Double.NaN);},"invalid preparation rejected");
        Reject(delegate{FacialAnimationGenerator.Generate(phones,30,1,null,.3);},"excessive preparation rejected");
        var shortPhones=new PhonemeResource();
        shortPhones.Items.Add(new TimedPhoneme{Symbol="AA",Start=.2,End=.24});
        shortPhones.Items.Add(new TimedPhoneme{Symbol="M",Start=.24,End=.28});
        var shortClip=FacialAnimationGenerator.Generate(shortPhones,120,1,null,.2);
        Check(shortClip.Evaluate("jawOpen",.21)>.3,"short vowel not preempted by following closure");
    }
    private static void HmphRecoveryTests()
    {
        var script=new List<DialogueLine>{
            new DialogueLine{Character="A",Text="That is enough."},
            new DialogueLine{Character="A",Text="Hmph!"},
            new DialogueLine{Character="A",Text="What now?"}};
        var transcript=new WordRecognitionResult{Duration=1,Language="en",Provider="fixture"};
        transcript.Words.Add(new RecognizedWord{Text="enough.",End=.2});
        transcript.Words.Add(new RecognizedWord{Text="What",Start=.8,End=1});
        var report=DialogueAudioMatcher.MatchRecording(script,transcript,"A",CancellationToken.None);
        var aligned=new ForcedAlignmentResult{Words=WordRecognitionResult.FromJson(
            new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(transcript))};
        var phones=aligned.Phonemes;
        phones.Estimated=false;
        phones.Items.Add(new TimedPhoneme{Word="enough",Symbol="F",End=.2});
        phones.Items.Add(new TimedPhoneme{Symbol="SIL",Start=.2,End=.8});
        phones.Items.Add(new TimedPhoneme{Word="what",Symbol="W",Start=.8,End=1});
        const int rate=16000;
        var signal=new float[rate];
        Func<int> detect=delegate {return HmphRecovery.Recover(new PcmAudio(rate,1,signal),aligned,report,script,CancellationToken.None,null);};
        Check(detect()==0,"script alone cannot invent a hum");
        for(int i=rate*4/10;i<rate/2;i++)signal[i]=(float)(.015*Math.Sin(i*2*Math.PI*3260/rate));
        Check(detect()==0,"breath without a voiced pulse stays silent");
        for(int i=rate/2;i<rate*56/100;i++)signal[i]=(float)(.10*Math.Sin(i*2*Math.PI*205/rate));
        script[1].Character="B";
        Check(detect()==0,"do not borrow another character's cue");
        script[1].Character="A";script[1].Text="Oh!";
        var notes=new List<string>();
        Check(HmphRecovery.Recover(new PcmAudio(rate,1,signal),aligned,report,script,CancellationToken.None,notes.Add)==0 &&
            notes.Count==1 && phones.Items.Count==3,"report an unscripted sound without changing the take");
        script[1].Text="Hmph!";
        phones.Items[1].Manual=true;
        Check(detect()==0,"preserve hand-timed silence");
        phones.Items[1].Manual=false;
        Check(detect()==1 && detect()==0,"recover a missing cue exactly once");
        Check(phones.Items.Count==6 && phones.Items[2].Symbol=="HH" && phones.Items[3].Symbol=="M" &&
            phones.Items[2].Start==.4 && phones.Items[3].End==.56,"acoustic pulse timing");
        Check(transcript.Words.Count==3 && aligned.Words.Words[1].Text=="hmph" &&
            phones.Items[0].End==.2 && phones.Items[5].Start==.8,"retain neighbouring times");
        foreach(int fps in new[]{24,30,60,120}) {
            var a=FacialAnimationGenerator.Generate(phones,fps,1,null,.14);
            double opening=a.Evaluate("jawOpen",.44);
            Check(opening>.18 && opening<.28 && a.Evaluate("lipClose",.54)>.99,"visible breath and closed hum");
            Check(a.Evaluate("lipClose",.44)<.30 && a.Evaluate("tongueTipUp",.44)>.16 &&
                a.Evaluate("tongueTipUp",.54)<.02,"open the lips and withdraw the tip for M");
            Check(a.Evaluate("lipPress",.53)>.25 && a.Evaluate("lipPress",.69)<.02,"pressure eases away");
            Check(a.Evaluate("tongueOut",.54)==0 && a.Evaluate("lowerLipBite",.54)==0,"no protrusion or bite on hmph");
        }
    }


    private static void FinalLRelease()
    {
        var p=new PhonemeResource{Estimated=false};
        p.Items.Add(new TimedPhoneme{Start=0,End=.20,Word="my",Symbol="AY"});
        p.Items.Add(new TimedPhoneme{Start=.20,End=.24,Symbol="SIL"});
        p.Items.Add(new TimedPhoneme{Start=.24,End=.35,Word="exile",Symbol="EH"});
        p.Items.Add(new TimedPhoneme{Start=.35,End=.45,Word="exile",Symbol="K"});
        p.Items.Add(new TimedPhoneme{Start=.45,End=.58,Word="exile",Symbol="S"});
        p.Items.Add(new TimedPhoneme{Start=.58,End=.68,Word="exile",Symbol="AY"});
        p.Items.Add(new TimedPhoneme{Start=.68,End=.73,Word="exile",Symbol="L"});
        p.Items.Add(new TimedPhoneme{Start=.73,End=1.4,Symbol="SIL"});
        var signal=new float[22400];
        Func<int> recover=delegate{return VoicedRelease.ExtendFinalL(new PcmAudio(16000,1,signal),p,CancellationToken.None);};
        Check(recover()==0,"leave quiet L alone");
        for(int i=10880;i<16480;i++)signal[i]=(float)(.08*Math.Sin(i*Math.PI/2));
        Check(recover()==0,"a hiss is not a sustained lateral");
        for(int i=10880;i<signal.Length;i++)signal[i]=(float)(.08*Math.Sin(i*Math.PI/40));
        Check(recover()==0,"steady sound with no decay stays unassigned");
        Array.Clear(signal,0,signal.Length);
        for(int i=10880;i<16480;i++)signal[i]=(float)(.08*Math.Sin(i*Math.PI/40));
        p.Items[7].Manual=true;Check(recover()==0,"protect manually placed pauses");p.Items[7].Manual=false;
        Check(recover()==1 && recover()==0,"recover continuous L once");
        Near(p.Items[6].End,1.03,.001,"audible end of L");
        Near(p.Items[7].Start,p.Items[6].End,1e-7,"move the shared edge only");
        var phrase=new PhonemeResource();
        string[] sounds={"B","IH","L","IY","V","D","SIL","R","AY","CH","AH","S","SIL"};
        double[] times={.10,.17,.21,.34,.47,.56,.59,.85,1.01,1.08,1.25,1.33,1.53,1.90};
        for(int i=0;i<sounds.Length;i++)phrase.Items.Add(new TimedPhoneme{Symbol=sounds[i],Start=times[i],End=times[i+1],Word=i<6?"believed":"righteous"});
        foreach(int fps in new[]{24,30,60,120}) {
            var a=FacialAnimationGenerator.Generate(p,fps,1,null,.14);
            Check(a.Evaluate("lipClose",.20)<.05,"carry AY into EH across a short pause");
            Check(a.Evaluate("jawOpen",.85)>.15 && a.Evaluate("tongueTipUp",.85)>.40,"sustain the final lateral");
            Check(a.Evaluate("lipClose",1.10)>.99,"release into silence");
            var b=FacialAnimationGenerator.Generate(phrase,fps,1,null,.14);
            Check(b.Evaluate("lipClose",.14)>.96 && b.Evaluate("lipClose",.20)>.25 &&
                b.Evaluate("tongueTipUp",.26)>.60,"release B progressively into the short vowel and lifted L");
            Check(b.Evaluate("lipClose",1.49)<.08 && b.Evaluate("lipClose",1.64)>.99,"finish S before resting");
        }
    }
    private static void ShortSpeechTransitions()
    {
        PreVowelIntake();
        LabiodentalReleases();
        RapidContactsAndReleases();
        ConnectedSpeechTransitions();
        RoundedSpeechTransitions();
        var resource=new PhonemeResource();
        string[] symbols={"AH","S","SIL","AO","R","D","OW","SIL","IY","L","AW","S","SIL",
                          "IY","AH","N","Z","SIL","P","R","AA","M","AH","SIL","P","AH","L","SIL"};
        double[] times={.1,.15,.23,.30,.47,.52,.57,.74,1,1.11,1.19,1.31,1.54,
                        1.8,1.88,1.92,1.96,2.03,2.3,2.43,2.47,2.55,2.61,2.69,2.90,2.97,3.01,3.22,3.5};
        for(int i=0;i<symbols.Length;i++)resource.Items.Add(new TimedPhoneme{
            Start=times[i],End=times[i+1],Symbol=symbols[i],Word=i<2?"canderous":i<7?"ordo":i<12?"telos":
                i<17?"mandalorians":i<23?"promise":"people"});
        var settings=new CurveGenerationSettings();
        settings.Consonants.Mode=FacialInterpolation.EaseOut;
        settings.Vowels.Mode=FacialInterpolation.EaseInOut;
        foreach(int fps in new[]{24,30,60,120}) {
            var a=FacialAnimationGenerator.Generate(resource,fps,1,null,.14,FacialInterpolation.SmoothStep,settings);
            for(int f=(int)Math.Ceiling(.23*fps);f<.30*fps;f++) {
                double time=f/(double)fps;
                Check(a.Evaluate("lipClose",time)<.01 && a.Evaluate("jawOpen",time)>.10,"continuous S-AO opening");
            }
            Check(a.Evaluate("tongueTipUp",.55)>.48,"R-D-OW tip contact");
            Check(a.Evaluate("lipRound",1.29)>.48 && a.Evaluate("lipRound",1.40)<.05,"finish rounding before the hiss");
            // At 24 Hz the 40 ms nasal can fall between two samples.
            Check(a.Evaluate("tongueTipUp",1.89)<.20 && a.Evaluate("tongueTipUp",1.94)>(fps==24?.40:.50),"short AH lifts into N");
            foreach(double end in new[]{2.43,2.97}) {
                Check(a.Evaluate("lipClose",end-.03)>.95 && a.Evaluate("lipClose",end+.03)>.28 &&
                    a.Evaluate("lipClose",end+.058)<.25,"release P before the next M starts to close");
            }
            Near(a.Evaluate("lipClose",1.60),1,1e-6,"real rest after final S");
        }
        var unprepared=FacialAnimationGenerator.Generate(resource,60,1,null,0);
        Near(unprepared.Evaluate("lipClose",.26),1,1e-6,"zero anticipation retains the acoustic gap");
    }

    private static void PreVowelIntake()
    {
        const int rate=16000;
        var p=new PhonemeResource();
        p.Items.Add(new TimedPhoneme{Symbol="M",Start=0,End=.20,Word="them"});
        var gap=new TimedPhoneme{Symbol="SIL",Start=.20,End=1};
        p.Items.Add(gap);
        p.Items.Add(new TimedPhoneme{Symbol="EH",Start=1,End=1.18,Word="exile"});
        float[] samples=new float[rate*2];
        Func<int> recover=delegate {return BreathRecovery.Recover(new PcmAudio(rate,1,samples),p,CancellationToken.None);};
        Check(recover()==0,"quiet pause is not an intake");
        samples[rate/2]=.95f;
        Check(recover()==0,"reject an isolated click");
        for(int f=0;f<rate;f++)samples[f]=f%8<4?.04f:-.04f;
        Check(recover()==0,"reject steady noise");
        Array.Clear(samples,0,samples.Length);
        for(int f=0;f<rate/4;f++) {
            double t=(double)f/rate;
            samples[rate/2+f]=(float)((f%8<4?1:-1)*(.06-.18*t));
        }
        gap.Manual=true;
        Check(recover()==0,"leave manual silence alone");
        gap.Manual=false;p.Estimated=true;
        Check(recover()==0,"leave estimated boundaries alone");
        p.Estimated=false;
        Check(recover()==1 && recover()==0 && p.Items.Count==5,"one intake after repeated detection");
        Check(p.Items[2].Symbol=="GASP" && p.Items[2].Word=="" && p.Items[4].Start==1,"nonverbal intake preserves word timing");
        Near(p.Items[2].Start,.50,1e-7,"intake onset");
        Near(p.Items[2].End,.75,1e-7,"intake offset");
        var restored=PerformanceResourceSerializer.ReadPhonemes(PerformanceResourceSerializer.WritePhonemes(p));
        foreach(int fps in new[]{24,30,60,120}) {
            var a=FacialAnimationGenerator.Generate(restored,fps,1,null,.14);
            Check(a.Evaluate("lipClose",.34)>.99 && a.Evaluate("jawOpen",.58)>.39 &&
                a.Evaluate("lipClose",.58)<.12,"quick opening for an isolated intake");
            Check(a.Evaluate("tongueOut",.58)<.001 && a.Evaluate("jawOpen",.76)<.27 &&
                a.Evaluate("jawOpen",1.01)>.38,"intake settles and yields to vowel");
            var delayed=FacialAnimationGenerator.Generate(restored,fps,1,null,0);
            Near(delayed.Evaluate("jawOpen",.45),0,1e-7,"zero preparation before intake");
        }
    }

    private static void LabiodentalReleases()
    {
        var p=new PhonemeResource();
        string[] symbols={"F","L","AE","T","AH","N","D","B","AY","SIL","M","P","Y","UW","T","ER"};
        int[] lengths={13,8,9,3,3,3,3,4,10,35,5,9,5,5,3,20};
        int t=10;
        for(int i=0;i<symbols.Length;i++) {
            string word=i<7?"flattened":i<9?"by":i==9?"":"computer";
            p.Items.Add(new TimedPhoneme{Symbol=symbols[i],Word=word,Start=t*.01,End=(t+lengths[i])*.01});
            t+=lengths[i];
        }
        foreach(int fps in new[]{24,30,60,120}) {
            var a=FacialAnimationGenerator.Generate(p,fps,1,null,.14);
            Check(a.Evaluate("lowerLipBite",.17)>.6 && a.Evaluate("lowerLipBite",.28)<.08 &&
                a.Evaluate("tongueTipUp",.28)>.62,"release F before the L lift peaks");
            Check(a.Evaluate("lipClose",p.Items[7].Start+.025)>.90 &&
                a.Evaluate("lipClose",p.Items[11].Start+.04)>.97,"preserve B and MP seals");
            Check(a.Evaluate("lipRound",p.Items[13].Start+.02)>.40,"release P into rounded Y-UW");
            if(fps<60)continue;
            foreach(int i in new[]{1,7,12,14}) {
                string channel=i==1?"lowerLipBite":i==14?"tongueTipUp":"lipClose";
                double at=p.Items[i].Start;
                for(int f=(int)Math.Ceiling((at-.04)*fps);f<(at+.05)*fps;f++)
                    Check(Math.Abs(a.Evaluate(channel,(double)f/fps)-a.Evaluate(channel,(double)(f-1)/fps))*fps<24,
                        "gradual "+channel+" entering "+symbols[i]);
            }
        }
    }

    private static void RapidContactsAndReleases()
    {
        var p=new PhonemeResource();
        string[] words={"on","me","now","","sith","lords","","an","entire","","the","warning","",
            "coming","back","","yeah","","you're","","alive","","much",""};
        string[] groups={"AA N","M IY","N AW","SIL","S IH TH","L AO R D Z","SIL","AE N","IH N T AY ER",
            "SIL","DH AH","W AO R N IH NG","SIL","K AH M IH NG","B AE K","SIL","Y AE","SIL",
            "Y UW R","SIL","AH L AY V","SIL","M AH CH","SIL"};
        int[] lengths={9,5,4,9,6,24,30,17,9,11,7,11,10,5,8,30,5,4,5,3,12,8,9,30,6,6,8,11,5,3,3,5,
            30,7,5,5,4,6,8,24,22,30,14,30,32,7,12,17,35,10,14,29,10,42,7,11,19,30};
        int t=3,n=0;
        var start=new double[words.Length];
        for(int i=0;i<groups.Length;i++) {
            start[i]=t*.01;
            foreach(string symbol in groups[i].Split(' ')) {
                int end=t+lengths[n++];
                p.Items.Add(new TimedPhoneme{Start=t*.01,End=end*.01,Word=words[i],Symbol=symbol});
                t=end;
            }
        }
        var settings=new CurveGenerationSettings();
        settings.Consonants.Mode=FacialInterpolation.EaseOut;
        settings.Vowels.Mode=FacialInterpolation.EaseInOut;
        foreach(int fps in new[]{24,30,60,120}) {
            var a=FacialAnimationGenerator.Generate(p,fps,1,null,.14,FacialInterpolation.SmoothStep,settings);
            Check(a.Evaluate("lipClose",start[1]+.024)>.89,"N to M keeps the short seal");
            Check(a.Evaluate("tongueOut",start[5]-.04)>.10 && a.Evaluate("tongueOut",start[5]+.04)<.025 &&
                a.Evaluate("tongueTipUp",start[5]+.056)>.68,"retract TH before raising L");
            Check(a.Evaluate("tongueTipUp",start[8]+.02)>.28,"short IH dips between nasal contacts");
            // Test the displayed frame nearest the brief opening between M and B.
            double openFrame=Math.Round((start[14]-.045)*fps)/fps;
            Check(a.Evaluate("lipClose",start[13]+.155)>.87 && a.Evaluate("lipClose",openFrame)<.38 &&
                a.Evaluate("lipClose",start[14]+.04)>.95,"release M through IH-NG and seal B");
            foreach(int i in new[]{17,19,21,23}) {
                Check(a.Evaluate("lipClose",start[i])<.51 && a.Evaluate("lipClose",start[i]+.12)>.99,
                    "settle into silence after "+words[i-1]);
            }
            if(fps<60)continue;
            Check(a.Evaluate("tongueOut",start[11])<.01 && a.Evaluate("tongueNarrow",start[11]-.005)>.045,
                "support the withdrawn blade through DH-AH-W");
            Check(a.Evaluate("tongueUp",start[21]+.04)>.016,"support the tongue as the V releases");
            foreach(int index in new[]{1,5,8,14,17,19,21,23}) {
                string channel=index==5 || index==8?"tongueTipUp":index==21?"lowerLipBite":"lipClose";
                for(int f=(int)Math.Ceiling((start[index]-.055)*fps);f<(start[index]+.067)*fps;f++)
                    Check(Math.Abs(a.Evaluate(channel,(double)f/fps)-a.Evaluate(channel,(double)(f-1)/fps))*fps<25,
                        "gradual "+channel+" after "+words[index-1]);
            }
        }
    }

    private static void ConnectedSpeechTransitions()
    {
        var p=new PhonemeResource();
        string[] words={"war","","then","he'll","find","the","Mandalorians","ready","to","give","it","one",
                        "","then","you'll","know","where","to","find","me",""};
        string[] groups={"W AO R","SIL","DH EH N","HH IY L","F AY N D","DH AH","M AE N D AH L AO R IY AH N Z",
                         "R EH D IY","T AH","G IH V","IH T","W AH N","SIL","DH EH N","Y UW L","N OW","W EH R",
                         "T AH","F AY N D","M IY","SIL"};
        int[] lengths={18,18,15,69,5,5,6,5,7,9,14,14,4,4,1,4,10,10,4,5,4,12,10,11,9,5,7,9,
                       18,6,5,6,7,6,17,6,6,6,5,12,10,12,42,6,7,6,4,8,6,10,11,13,3,3,4,6,12,16,4,5,5,16,40};
        int t=3,n=0;
        var start=new double[words.Length];
        for(int i=0;i<groups.Length;i++) {
            start[i]=t*.01;
            foreach(string symbol in groups[i].Split(' ')) {
                int end=t+lengths[n++];
                p.Items.Add(new TimedPhoneme{Start=t*.01,End=end*.01,Word=words[i],Symbol=symbol});
                t=end;
            }
        }
        var settings=new CurveGenerationSettings();
        settings.Consonants.Mode=FacialInterpolation.EaseOut;
        settings.Vowels.Mode=FacialInterpolation.EaseInOut;
        foreach(int fps in new[]{24,30,60,120}) {
            var a=FacialAnimationGenerator.Generate(p,fps,1,null,.14,FacialInterpolation.SmoothStep,settings);
            Check(a.Evaluate("lipClose",start[1]+.35)>.99,"rest between R and DH");
            foreach(int entry in new[]{2,13})
                Check(a.Evaluate("tongueOut",start[entry]+.025)>.14 && a.Evaluate("tongueOut",start[entry]+.12)<.02,
                    "advance for initial DH then withdraw into EH-N");
            Check(a.Evaluate("tongueOut",start[5])<.125 && a.Evaluate("tongueOut",start[6]+.015)<.005,
                "brief D-DH retracts before M");
            Check(a.Evaluate("lipRound",start[14]+.08)>.54 && a.Evaluate("lipRound",start[11]+.08)>.60,
                "round Y-UW and T-W");
            Check(a.Evaluate("lipClose",start[19]+.028)>.93 && a.Evaluate("lipClose",start[19]+.135)<.10,
                "full ND-M seal and release");
            foreach(int pause in new[]{12,20})
                Check(a.Evaluate("lipClose",start[pause])<.32 && a.Evaluate("lipClose",start[pause]+.12)>.99,
                    "finish voiced N and IY before resting");
            if(fps<60)continue;
            foreach(int index in new[]{7,8,10,11,19}) {
                string channel=index==11?"lipRound":index==19?"lipClose":"tongueTipUp";
                double at=start[index]+(index==7?.24:index==10?.06:0);
                for(int f=(int)Math.Ceiling((at-.035)*fps);f<(at+.04)*fps;f++)
                    Check(Math.Abs(a.Evaluate(channel,(double)f/fps)-a.Evaluate(channel,(double)(f-1)/fps))*fps<21,
                        "smooth "+channel+" at "+words[index]);
            }
        }
    }

    private static void RoundedSpeechTransitions()
    {
        var p=new PhonemeResource();
        string[] words={"if","whatever","revan's","found","out","there","wants","a","war",""};
        string[] groups={"IH F","W AH T EH V ER","R EH V AH N Z","F AW N D","AW T","DH EH R","W AA N T S","AH","W AO R","SIL"};
        int[] lengths={6,7,8,5,4,7,7,8,14,6,5,6,5,8,11,17,4,5,13,5,6,8,9,12,5,3,4,5,7,18,18,15,40};
        int t=3,n=0;
        for(int i=0;i<groups.Length;i++)foreach(string symbol in groups[i].Split(' ')) {
            int end=t+lengths[n++];
            p.Items.Add(new TimedPhoneme{Start=t*.01,End=end*.01,Word=words[i],Symbol=symbol});
            t=end;
        }
        var settings=new CurveGenerationSettings();
        settings.Consonants.Mode=FacialInterpolation.EaseOut;
        settings.Vowels.Mode=FacialInterpolation.EaseInOut;
        foreach(int fps in new[]{24,30,60,120}) {
            var a=FacialAnimationGenerator.Generate(p,fps,1,null,.14,FacialInterpolation.SmoothStep,settings);
            double aw=p.Items[15].Start,second=p.Items[18].Start,dental=p.Items[20].Start;
            Check(a.Evaluate("lowerLipBite",aw-.055)>.65 && a.Evaluate("lowerLipBite",aw+.05)<.04,"release F into AW");
            Check(a.Evaluate("jawOpen",aw+.07)>.50 && a.Evaluate("jawOpen",second+.05)>.50 &&
                a.Evaluate("jawOpen",second-.025)<.33,"two openings with ND contact");
            Check(a.Evaluate("tongueOut",dental+.035)>.10 && a.Evaluate("tongueOut",dental+.035)<.19 &&
                a.Evaluate("tongueOut",dental+.13)<.01,"restrained T to DH reach and withdrawal");
            double end=p.Items[31].End;
            Check(a.Evaluate("lipRound",p.Items[29].Start+.07)>.70 &&
                a.Evaluate("jawOpen",p.Items[30].Start+.07)>.48,"W rounds before AO opens");
            Check(a.Evaluate("lipClose",end)<.32 && a.Evaluate("lipClose",end+.12)>.99,"finish the R before closing");
            if(fps>=60) {
                foreach(int index in new[]{4,18,25,31}) {
                    string channel=index==18?"jawOpen":index==31?"lipClose":"tongueTipUp";
                    double at=index==31?end:p.Items[index].Start;
                    for(int f=(int)Math.Ceiling((at-.025)*fps);f<(at+.08)*fps;f++) {
                        double step=Math.Abs(a.Evaluate(channel,(double)f/fps)-a.Evaluate(channel,(double)(f-1)/fps));
                        Check(step*fps<18,"gradual "+channel+" at "+p.Items[index].Word);
                    }
                }
            }
        }
    }

    private static void PhraseBoundaries()
    {
        var phrase=new PhonemeResource();
        string[] sounds={"Y","UW","SIL","M","AY","SIL","N","AW","SIL","EH","K","SIL","AE","N","D","W","AH","T"};
        string[] words={"you","you","","my","my","","now","now","","exile","exile","","and","and","and","what","what","what"};
        double[] times={.15,.32,.72,.80,.89,1.10,1.45,1.54,1.82,1.90,2.01,2.08,2.44,2.50,2.55,2.59,2.71,2.80,2.89};
        for(int i=0;i<sounds.Length;i++)phrase.Items.Add(new TimedPhoneme{Symbol=sounds[i],Word=words[i],Start=times[i],End=times[i+1]});
        var settings=new CurveGenerationSettings();
        settings.Consonants.Mode=FacialInterpolation.EaseOut;
        settings.Vowels.Mode=FacialInterpolation.EaseInOut;
        foreach(int fps in new[]{24,30,60,120}){
            var a=FacialAnimationGenerator.Generate(phrase,fps,1,null,.14,FacialInterpolation.SmoothStep,settings);
            Check(a.Evaluate("lipRound",.58)>.70 && a.Evaluate("lipClose",.58)<.01,"sustain UW before a separate M");
            Near(a.Evaluate("lipClose",.78),1,1e-8,"settle before M");
            Near(a.Evaluate("lipClose",.84),1,1e-8,"complete M contact");
            double last=1;
            for(int i=(int)Math.Ceiling(1.81*fps);i<1.90*fps;i++) {
                double t=i/(double)fps;
                Check(a.Evaluate("lipClose",t)<.03 && a.Evaluate("jawOpen",t)>.20,"no false seal between AW and EH");
                double rounded=a.Evaluate("lipRound",t);
                Check(rounded<=last+.001,"continuous release of rounding");last=rounded;
            }
            Near(a.Evaluate("lipClose",2.24),1,1e-7,"keep a real pause closed");
            Check(a.Evaluate("lipRound",2.65)>.55,"W after D keeps its rounding");
            if(fps>=60) {
                for(int i=(int)(.58*fps)+1;i<=.76*fps;i++) {
                    double t=i/(double)fps;
                    Check(Math.Abs(a.Evaluate("lipClose",t)-a.Evaluate("lipClose",t-1.0/fps))*fps<17,"gradual contact across UW to M");
                }
                // The engine opening is optional. Test its original velocity bound separately
                // from the steeper, explicitly selected EaseInOut envelope.
                var overrideSettings=settings.Copy();overrideSettings.SmoothVowelEntry=true;
                var softened=FacialAnimationGenerator.Generate(phrase,fps,1,null,.14,FacialInterpolation.SmoothStep,overrideSettings);
                double phase=(2.35-2.44+.14)/.14;
                // Lip closure directly reflects the gate before the onset. Jaw motion also
                // includes the constraints of the subsequent consonant and the current seal.
                Near(1-softened.Evaluate("lipClose",2.35),phase*phase*(3-2*phase),1e-6,"opt-in entry follows SmoothStep");
                Near(1-a.Evaluate("lipClose",2.35),settings.Vowels.CreateCurve().Evaluate(phase),1e-6,"vowel-led phrase follows selected EaseInOut without override");
                for(int i=(int)(2.29*fps)+1;i<=2.44*fps;i++){
                    double t=i/(double)fps;
                    Check(Math.Abs(softened.Evaluate("jawOpen",t)-softened.Evaluate("jawOpen",t-1.0/fps))*fps<12,"no jump into vowel-initial speech with smoothing enabled");
                }
            }
            var sequence=new PhonemeResource();
            string[] sounds2={"OW","Z","HH","UW","HH","AE","V","W","EY","T"};
            string[] words2={"those","those","who","who","have","have","have","waited","waited","waited"};
            double[] at={.05,.29,.36,.42,.47,.55,.59,.66,.78,.87,1.00};
            for(int i=0;i<sounds2.Length;i++)
                sequence.Items.Add(new TimedPhoneme{Symbol=sounds2[i],Word=words2[i],Start=at[i],End=at[i+1]});
            var who=FacialAnimationGenerator.Generate(sequence,fps,1,null,.14,FacialInterpolation.SmoothStep,settings);
            Check(who.Evaluate("lipRound",.43)>.55 && who.Evaluate("lipRound",.53)<.2,"round into who and relax for have");
            Check(who.Evaluate("lowerLipBite",.62)>.54,"keep V contact in have");
            if(fps>=60)for(int i=(int)(.35*fps)+1;i<=.51*fps;i++) {
                double t=i/(double)fps;
                Check(Math.Abs(who.Evaluate("lipRound",t)-who.Evaluate("lipRound",t-1.0/fps))*fps<20,"no rounding snap on short HH-UW");
            }
            var unprepared=FacialAnimationGenerator.Generate(phrase,fps,1,null,0);
            Near(unprepared.Evaluate("jawOpen",2.32),0,1e-7,"respect zero vowel lead");
        }
    }


    private static void ConnectedSpeech()
    {
        foreach(int fps in new[]{24,30,60,120}) {
            var ramp=new FacialCurve{Channel="tongueTipUp"};
            for(int i=0;i<=3;++i)ramp.Keys.Add(new FacialKey{Time=i/120.0,Value=.6-.1*i});
            FacialAnimationGenerator.ConfigureCurve(ramp,FacialInterpolation.SmoothStep,new CurveGenerationSettings());
            Near(ramp.Evaluate(1.0/120),.5,.0025,"smoothstep fit preserves tip speed");
            var galaxy=new PhonemeResource();
            galaxy.Items.Add(new TimedPhoneme{Symbol="G",Start=.03,End=.15});
            galaxy.Items.Add(new TimedPhoneme{Symbol="AE",Start=.15,End=.25});
            galaxy.Items.Add(new TimedPhoneme{Symbol="L",Start=.25,End=.34});
            galaxy.Items.Add(new TimedPhoneme{Symbol="AH",Start=.34,End=.40});
            galaxy.Items.Add(new TimedPhoneme{Symbol="K",Start=.40,End=.46});
            var lateral=FacialAnimationGenerator.Generate(galaxy,fps,1,null,.14,FacialInterpolation.SmoothStep);
            var mapped=MetaHumanFaceMap.BakePreview(lateral,null,CancellationToken.None);
            Check(mapped.Evaluate("CTRL_expressions_tongueTipUp",.29)>.8,"L tip behind incisors");
            Check(mapped.Evaluate("CTRL_expressions_tongueNarrow",.29)>.4,"narrow lateral tip");
            Check(mapped.Evaluate("CTRL_expressions_tongueThin",.29)>.34,"shape lateral tip");
            Check(lateral.Evaluate("tongueTipUp",.36)>.15 && lateral.Evaluate("tongueTipUp",.36)<.62,"tip lowering through AH");
            Check(lateral.Evaluate("tongueTipUp",.40)<.07,"tip released before K");
            double last=0;
            bool lowering=false;
            for(int f=0;f<=fps*.4;++f) {
                double t=f/(double)fps, tip=lateral.Evaluate("tongueTipUp",t);
                Near(lateral.Evaluate("tongueOut",t),0,1e-8,"no interdental reach for L");
                Check(Math.Abs(tip-last)*fps<15,"smooth L lift and release");
                if(tip<last-1e-7)lowering=true;
                if(lowering)Check(tip<=last+1e-7,"single L peak");
                last=tip;
            }
            galaxy.Items[1].Symbol="B";
            var closed=FacialAnimationGenerator.Generate(galaxy,fps,1,null,.14);
            Near(closed.Evaluate("lipClose",.21),1,1e-7,"B stays sealed before L");
            Near(closed.Evaluate("tongueTipUp",.21),0,1e-7,"wait for clearance after B");
            if(fps>=60) {
                double support=closed.Evaluate("tongueUp",.25);
                Check(support>=.019 && support<.04,"support tongue body at B release");
            }
            var delayed=FacialAnimationGenerator.Generate(galaxy,fps,1,null,0);
            Near(delayed.Evaluate("tongueTipUp",.20),0,1e-7,"zero preparation for L");
            foreach(string phone in new[]{"TH","DH"}) {
                var syllable=new PhonemeResource();
                syllable.Items.Add(new TimedPhoneme{Symbol=phone,Start=.12,End=.30});
                syllable.Items.Add(new TimedPhoneme{Symbol="IH",Start=.30,End=.42});
                var a=FacialAnimationGenerator.Generate(syllable,fps,1,null,.14,FacialInterpolation.SmoothStep);
                var rig=MetaHumanFaceMap.BakePreview(a,null,CancellationToken.None);
                Near(rig.Evaluate("CTRL_expressions_tongueOut",.21),.20,1e-7,"limited tongue reach "+phone);
                Near(rig.Evaluate("CTRL_expressions_tongueThin",.21),1,1e-7,"flatten tip for incisor clearance "+phone);
                Near(rig.Evaluate("CTRL_expressions_teethDownU",.21),0,1e-7,"no bite during "+phone);
                Near(rig.Evaluate("CTRL_expressions_tongueNarrow",.21),.38,1e-7,"narrow tip "+phone);
                Near(rig.Evaluate("CTRL_expressions_tongueTipUp",.21),.16,1e-7,"tip lift at contact "+phone);
                Check(a.Evaluate("tongueOut",.31)<a.Evaluate("tongueOut",.28),"tip withdraws as vowel begins "+phone);
                Near(a.Evaluate("tongueOut",.38),0,1e-8,"tip retracted in vowel");
                Near(a.Evaluate("tongueNarrow",.38),0,1e-8,"width returns in vowel");
                var noLead=FacialAnimationGenerator.Generate(syllable,fps,1,null,0);
                Near(noLead.Evaluate("tongueOut",.06),0,1e-8,"respect zero preparation");
                syllable.Items[1].Symbol="D";
                var stop=FacialAnimationGenerator.Generate(syllable,fps,1,null);
                Near(stop.Evaluate("tongueOut",.36),0,1e-7,"no protrusion into D");
                Check(stop.Evaluate("tongueTipUp",.36)>.6,"D retains alveolar contact");
                syllable.Items[1].Symbol="SIL";
                var rest=FacialAnimationGenerator.Generate(syllable,fps,1,null);
                Near(rest.Evaluate("tongueOut",.36),0,1e-8,"tip retracted before silence");
            }
            foreach(string phone in new[]{"V","F"}) {
                var syllable=new PhonemeResource();
                syllable.Items.Add(new TimedPhoneme{Symbol=phone,Start=.10,End=.25});
                syllable.Items.Add(new TimedPhoneme{Symbol="AH",Start=.25,End=.46});
                var a=FacialAnimationGenerator.Generate(syllable,fps,1,null);
                var rig=MetaHumanFaceMap.BakePreview(a,null,CancellationToken.None);
                Near(rig.Evaluate("CTRL_expressions_teethDownU",.18),.075,1e-7,"slight upper teeth descent "+phone);
                Near(rig.Evaluate("CTRL_expressions_mouthLowerLipBiteL",.18),.68,1e-7,"lip tucked "+phone);
                foreach(string side in new[]{"L","R"}) {
                    Near(rig.Evaluate("CTRL_expressions_mouthLipsPushD"+side,.18),.20,1e-7,"center lower rim "+phone);
                    Near(rig.Evaluate("CTRL_expressions_mouthLipsPushD"+side,.34),0,1e-7,"release rim into vowel "+phone);
                }
                Check(rig.Evaluate("CTRL_expressions_mouthLowerLipRollOutR",.29)>.05,"lower lip springs back "+phone);
                Check(rig.Evaluate("CTRL_expressions_teethDownU",.30)<.01,"teeth clear the lip "+phone);
                Near(a.Evaluate("lowerLipRollOut",.38),0,1e-7,"return settles within AH");
                Check(a.Evaluate("jawOpen",.34)>.3,"release into AH");
                syllable.Items[1].Symbol="SIL";
                var resting=FacialAnimationGenerator.Generate(syllable,fps,1,null);
                Near(resting.Evaluate("lowerLipRollOut",.29),0,1e-7,"no bounce in silence");
                syllable.Items[1].Symbol="M";
                var sealedLips=FacialAnimationGenerator.Generate(syllable,fps,1,null);
                Near(sealedLips.Evaluate("lowerLipRollOut",.29),0,1e-7,"no bounce before M");
                Near(sealedLips.Evaluate("lipClose",.29),1,1e-7,"M seal after "+phone);
            }
            var rounded=new PhonemeResource();
            rounded.Items.Add(new TimedPhoneme{Symbol="OW",Start=.1,End=.6});
            var glide=FacialAnimationGenerator.Generate(rounded,fps,1,null);
            var roundedRig=MetaHumanFaceMap.BakePreview(glide,null,CancellationToken.None);
            foreach(string side in new[]{"L","R"}) {
                string lift="CTRL_expressions_mouthLowerLipTowardsTeeth"+side;
                Check(roundedRig.Evaluate(lift,.49)>roundedRig.Evaluate(lift,.18)+.30,"OW covers lower teeth progressively "+side);
                Check(roundedRig.Evaluate("CTRL_expressions_mouthCornerNarrow"+side,.49)>.52,"OW narrows the opening "+side);
                Check(roundedRig.Evaluate("CTRL_expressions_mouthLowerLipRollOut"+side,.49)>.15,"OW curls outward "+side);
                Near(roundedRig.Evaluate(lift,glide.Duration),0,1e-8,"lip lift relaxes at rest");
            }
            Check(glide.Evaluate("jawOpen",.49)>.2 && glide.Evaluate("lipClose",.49)<.01,"rounded vowel remains open");
            // Three distinct syllables, using relative timings and stress digits.
            var word=new PhonemeResource();
            string[] sequence={"IH0","N","T","R","UW1","D","ER0"};
            double[] times={.10,.16,.26,.48,.54,.66,.71,1.05};
            for(int j=0;j<sequence.Length;++j)
                word.Items.Add(new TimedPhoneme{Symbol=sequence[j],Word="test",Start=times[j],End=times[j+1]});
            var spoken=FacialAnimationGenerator.Generate(word,fps,1,null,.14,FacialInterpolation.SmoothStep);
            Check(spoken.Evaluate("lipStretch",.14)>.30 && spoken.Evaluate("lipRound",.14)<.03,"IH spreads before N");
            Check(spoken.Evaluate("tongueTipUp",.22)>.57,"N makes tongue contact");
            Check(spoken.Evaluate("lipRound",.50)>.33 && spoken.Evaluate("tongueTipUp",.50)<.4,"T releases into rounded R");
            Check(spoken.Evaluate("lipRound",.56)>.61 && spoken.Evaluate("lipRound",.60)>.61,"sustained UW rounding");
            Check(spoken.Evaluate("cornerNarrow",.58)>.43 && spoken.Evaluate("jawOpen",.58)<.245,"narrow UW aperture");
            Check(spoken.Evaluate("tongueTipUp",.68)>.52 && spoken.Evaluate("lipRound",.68)<.32,"tip lifts as rounding releases into D");
            Check(spoken.Evaluate("jawOpen",.84)>.40 && spoken.Evaluate("tongueTipUp",.84)<.21,"D opens into sustained ER");
            Check(spoken.Evaluate("lowerLipUp",.84)>.13,"lower rim covers teeth on ER");
            Check(spoken.Evaluate("jawOpen",.94)<.40 && spoken.Evaluate("jawOpen",.94)>.24,"ER relaxes gradually");
            Check(spoken.Evaluate("lipClose",1.0)>.30 && spoken.Evaluate("lipClose",1.0)<.85,"ER eases into silence");
            Near(spoken.Evaluate("lipClose",1.10),1,1e-8,"rest after ER");
            for(int f=(int)Math.Ceiling(.30*fps);f<=1.05*fps;++f) {
                double now=(double)f/fps;
                Near(spoken.Evaluate("tongueOut",now),0,1e-8,"no tongue reach in TR-UW-D-ER");
                if(fps>=60)foreach(string ch in new[]{"lipRound","tongueTipUp","lipClose"})
                    Check(Math.Abs(spoken.Evaluate(ch,now)-spoken.Evaluate(ch,now-1.0/fps))*fps<16,"smooth connected "+ch);
            }
            var noLeadWord=FacialAnimationGenerator.Generate(word,fps,1,null,0);
            Near(noLeadWord.Evaluate("lipRound",.41),0,1e-8,"no rounding before R with zero lead");
            var quietWord=FacialAnimationGenerator.Generate(word,fps,0,null);
            Near(quietWord.Evaluate("jawOpen",.84),0,1e-8,"zero strength on ER");
            word.Items[6].Word="next";
            var splitWord=FacialAnimationGenerator.Generate(word,fps,1,null);
            Check(splitWord.Evaluate("jawOpen",.84)<.30,"no D-ER emphasis across words");
            word.Items[6].Word="test";word.Items[6].End=.79;
            var shortEnding=FacialAnimationGenerator.Generate(word,fps,1,null);
            Check(shortEnding.Evaluate("jawOpen",.74)<.30,"brief ER remains reduced");

            var link=new PhonemeResource();
            link.Items.Add(new TimedPhoneme{Symbol="D",Word="one",Start=.01,End=.06});
            link.Items.Add(new TimedPhoneme{Symbol="ER0",Word="one",Start=.06,End=.40});
            link.Items.Add(new TimedPhoneme{Symbol="SIL",Start=.40,End=.58});
            link.Items.Add(new TimedPhoneme{Symbol="DH",Word="two",Start=.58,End=.62});
            link.Items.Add(new TimedPhoneme{Symbol="AH1",Word="two",Start=.62,End=.69});
            link.Items.Add(new TimedPhoneme{Symbol="T",Word="two",Start=.69,End=.89});
            link.Items.Add(new TimedPhoneme{Symbol="D",Word="three",Start=.89,End=.96});
            link.Items.Add(new TimedPhoneme{Symbol="EH",Word="three",Start=.96,End=1.12});
            var connected=FacialAnimationGenerator.Generate(link,fps,1,null,.14,FacialInterpolation.SmoothStep);
            Check(connected.Evaluate("jawOpen",.44)>.085 && connected.Evaluate("jawOpen",.44)<.17,"ER-DH relaxed pause");
            Check(connected.Evaluate("lipClose",.44)<.50 && connected.Evaluate("lipClose",.44)>.29,"ER-DH avoids a false M seal");
            Check(connected.Evaluate("tongueTipUp",.43)>.075,"ER tip stays supported");
            Near(connected.Evaluate("tongueOut",.44),0,1e-8,"tongue stays inside in pause");
            Check(connected.Evaluate("tongueThin",.52)>.68,"tip flattens ahead of DH");
            Check(connected.Evaluate("tongueOut",.60)>.145 && connected.Evaluate("tongueOut",.60)<.19,"brief voiced dental reach");
            Check(connected.Evaluate("tongueOut",.69)<.01 && connected.Evaluate("tongueTipUp",.69)<.52,"tip withdraws before T");
            Check(connected.Evaluate("tongueTipUp",.76)>.58 && connected.Evaluate("tongueTipUp",.91)>.58,"contact through T-D");
            Check(connected.Evaluate("tongueTipUp",1.0)>.12 && connected.Evaluate("tongueTipUp",1.0)<.48,"gradual D to EH");
            if(fps>=60)for(int f=(int)(fps*.34)+1;f<=fps*1.04;++f) {
                double now=(double)f/fps;
                foreach(string control in new[]{"tongueTipUp","lipClose","jawOpen","tongueOut"}) {
                    double rate=Math.Abs(connected.Evaluate(control,now)-connected.Evaluate(control,now-1.0/fps))*fps;
                    Check(rate<(control=="tongueOut" ? 4.5 : 12),"ER through T-D smooth "+control);
                }
            }
            var unprepared=FacialAnimationGenerator.Generate(link,fps,1,null,0);
            Near(unprepared.Evaluate("lipClose",.46),1,1e-8,"zero lead keeps pause sealed");
            link.Items[2].Symbol="UNK";
            var unknownPause=FacialAnimationGenerator.Generate(link,fps,1,null,.14);
            Check(unknownPause.Evaluate("lipClose",.42)>.88,"unknown sound interrupts ER-DH");
            link.Items.RemoveAt(2);
            var implicitPause=FacialAnimationGenerator.Generate(link,fps,1,null,.14,FacialInterpolation.SmoothStep);
            Near(implicitPause.Evaluate("tongueTipUp",.45),connected.Evaluate("tongueTipUp",.45),1e-8,"implicit pause matches SIL");
            for(int j=2;j<link.Items.Count;++j){link.Items[j].Start+=.3;link.Items[j].End+=.3;}
            var longPause=FacialAnimationGenerator.Generate(link,fps,1,null,.14);
            Near(longPause.Evaluate("lipClose",.54),1,1e-8,"long ER pause returns to rest");

            var entry=new PhonemeResource();
            string[] entering={"R","Z","SIL","EH1","N","T","ER0","S"};
            double[] at={.02,.23,.34,.40,.49,.57,.64,.74,1.01};
            for(int j=0;j<entering.Length;++j)
                entry.Items.Add(new TimedPhoneme{Symbol=entering[j],Word=j<2?"one":j<7?"two":"three",Start=at[j],End=at[j+1]});
            var cross=FacialAnimationGenerator.Generate(entry,fps,1,null,.14,FacialInterpolation.SmoothStep);
            Check(cross.Evaluate("jawOpen",.30)<.23 && cross.Evaluate("jawOpen",.42)>.40,"Z releases into EH");
            Check(cross.Evaluate("tongueTipUp",.30)>.10 && cross.Evaluate("tongueTipUp",.41)<.08,"Z tip lowers into EH");
            for(int f=(int)Math.Ceiling(.31*fps);f<=.63*fps;++f) {
                double now=(double)f/fps;
                Near(cross.Evaluate("tongueOut",now),0,1e-8,"tongue stays behind teeth");
                Check(cross.Evaluate("lipClose",now)<.02,"short Z to EH gap stays open");
                if(now>=.53 && now<=.615)Check(cross.Evaluate("tongueTipUp",now)>.55,"N through T contact");
            }
            Check(cross.Evaluate("tongueTipUp",.70)<.24,"gradual release into ER");
            var noEntryLead=FacialAnimationGenerator.Generate(entry,fps,1,null,0);
            Check(noEntryLead.Evaluate("lipClose",.365)>.9,"no preparation during pause at zero lead");
            var parts=new PhonemeResource();
            string[] syllables={"T","SIL","AH0","N","D","ER0","S","T","AE1","N","D"};
            double[] boundaries={.02,.12,.20,.27,.34,.40,.45,.61,.68,.94,.97,1.19};
            for(int j=0;j<syllables.Length;++j)
                parts.Items.Add(new TimedPhoneme{Symbol=syllables[j],Word=j<2?"first":"another",Start=boundaries[j],End=boundaries[j+1]});
            var combined=FacialAnimationGenerator.Generate(parts,fps,1,null,.14,FacialInterpolation.SmoothStep);
            Check(combined.Evaluate("jawOpen",.21)>.37 && combined.Evaluate("jawOpen",.43)<.30,"open AH and brief reduced ER");
            Check(combined.Evaluate("tongueTipUp",.32)>.54 && combined.Evaluate("tongueTipUp",.36)>.57,"first ND holds");
            Check(combined.Evaluate("tongueTipUp",.64)>.53 && combined.Evaluate("tongueTipUp",.79)<.19,"ST releases into AE");
            Check(combined.Evaluate("jawOpen",.80)>.61 && combined.Evaluate("lowerLipUp",.80)>.12,"open AE with lower rim support");
            Check(combined.Evaluate("tongueTipUp",.96)>.55 && combined.Evaluate("tongueTipUp",1.04)>.55,"second ND holds");
            Check(combined.Evaluate("lipClose",1.13)>.35 && combined.Evaluate("lipClose",1.13)<.75,"final D settles");
            Near(combined.Evaluate("lipClose",1.24),1,1e-8,"rest after ND");
            if(fps>=60)foreach(var motion in new[]{cross,combined}) {
                for(int f=(int)Math.Ceiling((motion==cross ? .31:.10)*fps);f<=(motion==cross ? .70:1.19)*fps;++f) {
                    double now=(double)f/fps;
                    foreach(string channel in new[]{"tongueTipUp","jawOpen","lipClose"})
                        Check(Math.Abs(motion.Evaluate(channel,now)-motion.Evaluate(channel,now-1.0/fps))*fps<15,"smooth entry and nasal "+channel);
                }
            }

            var repeated=new PhonemeResource();
            string[] sounds={"B","AE","N","D","AH","N","D"};
            double[] offsets={.10,.23,.37,.48,.54,.60,.70,.77};
            for(int j=0;j<sounds.Length;++j)
                repeated.Items.Add(new TimedPhoneme{Symbol=sounds[j],Word="sample",Start=offsets[j],End=offsets[j+1]});
            var repeatedMotion=FacialAnimationGenerator.Generate(repeated,fps,1,null,.14);
            for(int f=(int)Math.Ceiling(.23*fps);f<.37*fps;++f) {
                double now=(double)f/fps;
                Check(repeatedMotion.Evaluate("lowerLipRollOut",now)*repeatedMotion.Evaluate("lowerLipRollIn",now)<1e-8,"B to AE has a single curl direction");
            }
            var hissLine=new PhonemeResource();
            string[] hissPhones={"T","ER0","S","IH1","TH","D"};
            double[] hissTimes={.04,.11,.21,.48,.55,.79,.85};
            for(int j=0;j<hissPhones.Length;++j)
                hissLine.Items.Add(new TimedPhoneme{Symbol=hissPhones[j],Word=j<2?"first":j<5?"second":"third",Start=hissTimes[j],End=hissTimes[j+1]});
            var hiss=FacialAnimationGenerator.Generate(hissLine,fps,1,null,.14,FacialInterpolation.SmoothStep);
            Check(hiss.Evaluate("lipRound",.18)>hiss.Evaluate("lipRound",.235),"ER unrounds into S");
            Check(hiss.Evaluate("tongueTipUp",.32)>.17 && hiss.Evaluate("jawOpen",.32)<.14,"sibilant support");
            Check(hiss.Evaluate("jawOpen",.49)>.23 && hiss.Evaluate("tongueOut",.49)<.05,"IH opens before TH reach");
            Check(hiss.Evaluate("tongueOut",.57)>.15 && hiss.Evaluate("tongueOut",.57)<.195,"shallow TH after IH");
            Check(hiss.Evaluate("jawOpen",.66)<.24 && hiss.Evaluate("tongueOut",.66)<.12,"preserve held TH");
            Near(hiss.Evaluate("tongueOut",.80),0,.005,"TH retracts into D");
            var zeroHiss=FacialAnimationGenerator.Generate(hissLine,fps,1,null,0);
            Near(zeroHiss.Evaluate("tongueOut",.50),0,1e-8,"zero lead before TH");
            var glideLine=new PhonemeResource();
            string[] runPhones={"R","IY","TH","IH","NG","HH","IY","SIL","W","AH","N","S","P","AH","Z","EH","S","T","SIL"};
            double[] runTimes={.01,.10,.16,.30,.41,.56,.70,.80,.84,.92,.98,1.07,1.17,1.27,1.33,1.46,1.66,1.89,1.92,2.30};
            for(int j=0;j<runPhones.Length;++j)
                glideLine.Items.Add(new TimedPhoneme{Symbol=runPhones[j],Word=j<5?"a":j<7?"b":j<12?"c":"d",Start=runTimes[j],End=runTimes[j+1]});
            var running=FacialAnimationGenerator.Generate(glideLine,fps,1,null,.14,FacialInterpolation.SmoothStep);
            Check(running.Evaluate("tongueOut",.23)>.16 && running.Evaluate("tongueOut",.35)<.01,"IY to TH and withdrawal");
            Check(running.Evaluate("lipStretch",.74)>.4 && running.Evaluate("lipRound",.86)>.74,"IY reaches W through short gap");
            Check(running.Evaluate("tongueTipUp",1.01)>.53,"N lifts after W-AH");
            Near(running.Evaluate("lipClose",1.22),1,1e-8,"complete P seal");
            Check(running.Evaluate("jawOpen",1.56)>.41,"stressed EH stays visible");
            Check(running.Evaluate("lipClose",1.89)<.24 && running.Evaluate("tongueTipUp",1.89)>.39,"T remains visible through ST");
            Near(running.Evaluate("lipClose",2.05),1,1e-8,"rest after ST");
            if(fps>=60) {
                for(int f=(int)(.47*fps)+1;f<=.60*fps;++f) {
                    double now=(double)f/fps;
                    Check(Math.Abs(hiss.Evaluate("tongueOut",now)-hiss.Evaluate("tongueOut",now-1.0/fps))*fps<5,"IH-TH gradual reach");
                }
                for(int f=(int)(.74*fps)+1;f<=1.05*fps;++f) {
                    double now=(double)f/fps;
                    Check(Math.Abs(running.Evaluate("lipRound",now)-running.Evaluate("lipRound",now-1.0/fps))*fps<14,"W rounded approach and release");
                }
            }

            var labial=new PhonemeResource();
            labial.Items.Add(new TimedPhoneme{Symbol="EH",Word="one",Start=.20,End=.31});
            labial.Items.Add(new TimedPhoneme{Symbol="V",Word="one",Start=.31,End=.47});
            labial.Items.Add(new TimedPhoneme{Symbol="R",Word="one",Start=.47,End=.56});
            var labialMotion=FacialAnimationGenerator.Generate(labial,fps,1,null,.14);
            Check(labialMotion.Evaluate("jawOpen",.21)>.40,"EH opens before V");
            Check(labialMotion.Evaluate("lowerLipBite",.40)>.64,"V retains contact");
            Check(labialMotion.Evaluate("lowerLipBite",.47)>.15 && labialMotion.Evaluate("lowerLipBite",.47)<.56,"V softens into R");
            Near(labialMotion.Evaluate("lowerLipBite",.54),0,1e-8,"R releases V");
            var delayedW=new PhonemeResource();
            delayedW.Items.Add(new TimedPhoneme{Symbol="IY",Word="one",Start=.10,End=.32});
            delayedW.Items.Add(new TimedPhoneme{Symbol="SIL",Start=.32,End=.82});
            delayedW.Items.Add(new TimedPhoneme{Symbol="W",Word="two",Start=.82,End=.93});
            var apart=FacialAnimationGenerator.Generate(delayedW,fps,1,null,.14);
            Near(apart.Evaluate("lipRound",.55),0,1e-8,"long pause blocks W anticipation");
            Near(apart.Evaluate("lipClose",.55),1,1e-8,"full rest on long pause");

            if(fps==60) {
                var firstVowel=FacialAnimationGenerator.Generate(labial,fps,1,null,.14,FacialInterpolation.SmoothStep);
                Check(firstVowel.Evaluate("tongueUp",.11)>=.0199,"retain tongue support while opening into EH");
                var nextSeal=new PhonemeResource();
                nextSeal.Items.Add(new TimedPhoneme{Symbol="R",Start=.10,End=.17});
                nextSeal.Items.Add(new TimedPhoneme{Symbol="IY",Start=.17,End=.21});
                nextSeal.Items.Add(new TimedPhoneme{Symbol="P",Start=.21,End=.37});
                var beforeP=FacialAnimationGenerator.Generate(nextSeal,fps,1,null,.14);
                Check(beforeP.Evaluate("lipStretch",.18)<.36 && beforeP.Evaluate("lipClose",.26)>.99,"short IY leaves room for P");
            }
            var cluster=new PhonemeResource();
            cluster.Items.Add(new TimedPhoneme{Symbol="IH",Start=.03,End=.10});
            cluster.Items.Add(new TimedPhoneme{Symbol="TH",Start=.10,End=.34});
            cluster.Items.Add(new TimedPhoneme{Symbol="D",Start=.34,End=.40});
            cluster.Items.Add(new TimedPhoneme{Symbol="AH",Start=.40,End=.54});
            var sustained=FacialAnimationGenerator.Generate(cluster,fps,1,null,.14,FacialInterpolation.SmoothStep);
            Check(sustained.Evaluate("tongueOut",.13)>.16,"TH establishes contact before settling");
            Check(sustained.Evaluate("jawOpen",.22)<.24 && sustained.Evaluate("jawOpen",.22)>.17,"smaller sustained TH opening");
            Check(sustained.Evaluate("tongueOut",.22)<.13 && sustained.Evaluate("tongueOut",.22)>.07,"shorter sustained reach");
            Check(sustained.Evaluate("tongueOut",.34)<.01,"tip withdrawn at D onset");

            if(fps>=60) {
                double priorTip=sustained.Evaluate("tongueTipUp",.26);
                for(int f=(int)(.26*fps)+1;f<=.37*fps;++f) {
                    double tip=sustained.Evaluate("tongueTipUp",f/(double)fps);
                    Check(tip>=priorTip-.005 && (tip-priorTip)*fps<10,"gradual TH to D lift");
                    priorTip=tip;
                }
                Check(priorTip>.55,"D reaches contact after TH");
            }

            var phrase=new PhonemeResource();
            phrase.Items.Add(new TimedPhoneme{Symbol="HH",Word="him",Start=.10,End=.22});
            phrase.Items.Add(new TimedPhoneme{Symbol="IH",Word="him",Start=.22,End=.26});
            phrase.Items.Add(new TimedPhoneme{Symbol="M",Word="him",Start=.26,End=.42});
            phrase.Items.Add(new TimedPhoneme{Symbol="K",Word="come",Start=.42,End=.52});
            phrase.Items.Add(new TimedPhoneme{Symbol="AH",Word="come",Start=.52,End=.79});
            phrase.Items.Add(new TimedPhoneme{Symbol="M",Word="come",Start=.79,End=1.05});
            var phraseMotion=FacialAnimationGenerator.Generate(phrase,fps,1,null,.14,FacialInterpolation.SmoothStep);
            Near(phraseMotion.Evaluate("lipClose",.34),1,1e-8,"M holds through him");
            Near(phraseMotion.Evaluate("lipPress",.34),.25,1e-7,"light press at M seal");
            Check(phraseMotion.Evaluate("lipPress",.41)<phraseMotion.Evaluate("lipPress",.34),"pressure releases before M opens");
            Check(phraseMotion.Evaluate("lipClose",.45)>.36 && phraseMotion.Evaluate("lipClose",.45)<.91,"gradual M release into K");
            Check(phraseMotion.Evaluate("jawOpen",.60)>.38,"AH opens after K");
            Near(phraseMotion.Evaluate("lipClose",.85),1,1e-8,"final M seals");
            Near(phraseMotion.Evaluate("lipClose",1.08),1,1e-8,"no reopening after final M");
            if(fps>=60) {
                for(int f=(int)(fps*.18)+1;f<=fps*.9;++f) {
                    double t=f/(double)fps,previous=(f-1)/(double)fps;
                    foreach(string control in new[]{"lipClose","lipPress","jawOpen"})
                        Check(Math.Abs(phraseMotion.Evaluate(control,t)-phraseMotion.Evaluate(control,previous))*fps<21,"smooth bilabial "+control);
                }
            }
            var noPrep=FacialAnimationGenerator.Generate(phrase,fps,1,null,0);
            Near(noPrep.Evaluate("lipClose",.20),0,1e-7,"no early M with zero lead");
            phrase.Items[3].Symbol="P";
            var joined=FacialAnimationGenerator.Generate(phrase,fps,1,null,.14);
            Near(joined.Evaluate("lipClose",.42),1,1e-8,"M and P share a continuous seal");

            var rhyme=new PhonemeResource();
            rhyme.Items.Add(new TimedPhoneme{Word="dares",Symbol="D",Start=.03,End=.10});
            rhyme.Items.Add(new TimedPhoneme{Word="dares",Symbol="EH1",Start=.10,End=.26});
            rhyme.Items.Add(new TimedPhoneme{Word="dares",Symbol="R",Start=.26,End=.47});
            rhyme.Items.Add(new TimedPhoneme{Word="dares",Symbol="Z",Start=.47,End=.58});
            var heldVowel=FacialAnimationGenerator.Generate(rhyme,fps,1,null,.14);
            Check(heldVowel.Evaluate("jawOpen",.21)>.53 && heldVowel.Evaluate("jawOpen",.39)>.53,"carry EH through R");
            Check(heldVowel.Evaluate("jawOpen",.51)<.24,"release into final Z");
            rhyme.Items[3].Word="separate";
            Check(FacialAnimationGenerator.Generate(rhyme,fps,1,null).Evaluate("jawOpen",.39)<.35,"no vowel hold across word boundary");
            if(fps>=60) {
                double lastRound=glide.Evaluate("lipRound",.51);
                for(int f=(int)(.51*fps)+1;f<=.60*fps;++f) {
                    double round=glide.Evaluate("lipRound",f/(double)fps);
                    Check(Math.Abs(round-lastRound)*fps<20,"smooth OW release");
                    lastRound=round;
                }
            }
            var held=glide.Curves.Find(delegate(FacialCurve c){return c.Channel=="lowerLipUp";});
            held.Locked=true;
            rounded.Items[0].Symbol="AA";
            Near(FacialAnimationGenerator.Generate(rounded,fps,1,glide).Evaluate("lowerLipUp",.49),held.Evaluate(.49),1e-8,"preserve locked lip coverage");
            var transition=new PhonemeResource();
            transition.Items.Add(new TimedPhoneme{Symbol="F",Start=.15,End=.30});
            transition.Items.Add(new TimedPhoneme{Symbol="DH",Start=.30,End=.38});
            transition.Items.Add(new TimedPhoneme{Symbol="AH",Start=.38,End=.5});
            var change=FacialAnimationGenerator.Generate(transition,fps,1,null);
            for(int f=0;f<=fps*.5;++f) {
                double t=f/(double)fps;
                if(change.Evaluate("tongueOut",t)>.1){
                    Check(change.Evaluate("jawOpen",t)>.28 && change.Evaluate("tongueThin",t)>.75,"incisor clearance while tip advances");
                    Check(change.Evaluate("upperTeethDown",t)<.005,"teeth clear before tongue advances");
                }
                Check(change.Evaluate("lowerLipRollIn",t)*change.Evaluate("lowerLipRollOut",t)<1e-7,"no opposing curls");
            }
            if(fps>=60) {
                transition.Items[1].End=.34;
                transition.Items[2].Start=.34;
                transition.Items[2].End=.39;
                transition.Items.Add(new TimedPhoneme{Symbol="G",Start=.39,End=.51});
                var brief=FacialAnimationGenerator.Generate(transition,fps,1,null);
                Check(brief.Evaluate("tongueOut",.32)>.18,"short DH retains its target");
                Check(brief.Evaluate("tongueOut",.35)>.08,"gradual withdrawal into short AH");
                Near(brief.Evaluate("tongueOut",.39),0,1e-7,"tip released within AH");
                for(int f=(int)(fps*.25)+1;f<=fps*.38;++f) {
                    double now=f/(double)fps, prior=(f-1)/(double)fps;
                    Check(Math.Abs(brief.Evaluate("jawOpen",now)-brief.Evaluate("jawOpen",prior))*fps<9,"smooth jaw release from F");
                    Check(Math.Abs(brief.Evaluate("tongueOut",now)-brief.Evaluate("tongueOut",prior))*fps<7,"smooth short DH");
                }
            }
            Check(change.Evaluate("lowerLipBite",.12)<change.Evaluate("lowerLipBite",.16),"gradual lower-lip landing");
            Check(change.Evaluate("upperTeethDown",.12)<.04,"incisors ease in after lift");
            foreach(string symbol in new[]{"AY1","EY","OY","OW","AW"}) {
                var phones=new PhonemeResource();
                phones.Items.Add(new TimedPhoneme{Symbol=symbol,Start=.1,End=.5});
                var a=FacialAnimationGenerator.Generate(phones,fps,1,null);
                Check(a.Evaluate("jawOpen",.16)>a.Evaluate("jawOpen",.42)+.1,"vowel narrows "+symbol);
                string shape=symbol.EndsWith("W")?"lipRound":"lipStretch";
                Check(a.Evaluate(shape,.42)>a.Evaluate(shape,.16)+.1,"vowel glide "+symbol);
            }
            var line=new PhonemeResource();
            line.Items.Add(new TimedPhoneme{Symbol="DH",Start=.1,End=.25});
            line.Items.Add(new TimedPhoneme{Symbol="L",Start=.25,End=.4});
            line.Items.Add(new TimedPhoneme{Symbol="AY",Start=.4,End=.7});
            line.Items.Add(new TimedPhoneme{Symbol="F",Start=.7,End=.85});
            line.Items.Add(new TimedPhoneme{Symbol="M",Start=.85,End=.95});
            var result=FacialAnimationGenerator.Generate(line,fps,1,null,.14,FacialInterpolation.SmoothStep);
            var baked=MetaHumanFaceMap.BakePreview(result,null,CancellationToken.None);
            Near(baked.Evaluate("CTRL_expressions_tongueOut",.18),.20,1e-7,"dental advance");
            Check(baked.Evaluate("CTRL_expressions_tongueTipUp",.31)>.7,"lateral tip lift");
            Check(baked.Evaluate("CTRL_expressions_tongueDown",.5)>.1,"open vowel tongue lowering");
            Check(result.Evaluate("lowerLipBite",.65)<.45,"final F does not swallow the AY glide");
            Check(result.Evaluate("lowerLipRollIn",.76)>result.Evaluate("upperLipRollIn",.76),"F curls lower lip independently");
            Near(result.Evaluate("lipClose",.90),1,1e-8,"bilabial contact");
            Near(result.Evaluate("tongueUp",result.Duration),.020,1e-8,"sealed mouth supports the resting tongue");
            Near(FacialAnimationGenerator.Generate(line,fps,0,null).Evaluate("tongueUp",result.Duration),0,1e-8,"no rest offset at zero intensity");
            foreach(string channel in new[]{"tongueDown","tongueOut","tongueTipUp","upperLipRollIn","lowerLipRollIn"})
                Near(result.Evaluate(channel,result.Duration),0,1e-8,"gesture released "+channel);
            Check(line.Items.Count==5 && line.Items[2].Start==.4 && line.Items[2].End==.7,"unaltered alignment");
            var custom=VisemeProfile.CreateEnglish();
            custom.Phonemes["AY"]="Wide";
            var authored=FacialAnimationGenerator.Generate(line,fps,1,null,custom,0);
            Near(authored.Evaluate("lipStretch",.55),custom.Weight("AY","lipStretch"),1e-8,"custom profile owns AY");
        }
    }
    private static void MouthArticulation()
    {
        using(var bitmap=new System.Drawing.Bitmap(320,420)) using(var g=System.Drawing.Graphics.FromImage(bitmap))
        {
            g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            OdysseyLipSync.Rendering.MouthWireTopology.Draw(g,MetaHumanFaceMap.EvaluatePreview(null,0,null,null),160,200,300);
            Check(true,"neutral topology paints without overflow");
        }
        var phones=new PhonemeResource();
        phones.Items.Add(new TimedPhoneme{Symbol="AA",Start=.2,End=.5});
        phones.Items.Add(new TimedPhoneme{Symbol="M",Start=.5,End=.7});
        phones.Items.Add(new TimedPhoneme{Symbol="SIL",Start=.7,End=1.2});
        phones.Items.Add(new TimedPhoneme{Symbol="UW",Start=1.2,End=1.5});
        phones.Items.Add(new TimedPhoneme{Symbol="F",Start=1.5,End=1.7});
        foreach(int fps in new[]{24,25,30,48,50,60,120})
        {
            var a=FacialAnimationGenerator.Generate(phones,fps,.7,null);
            foreach(double time in new[]{0.0,.05,.8,1.0,1.05,a.Duration}) {Near(a.Evaluate("jawOpen",time),0,1e-9,"silence jaw "+fps);Near(a.Evaluate("lipClose",time),1,1e-9,"silence seal "+fps);}
            Near(a.Evaluate("lipClose",.6),1,1e-9,"bilabial seal independent of intensity");
            Check(a.Evaluate("upperLipRollIn",.6)>0 && a.Evaluate("lowerLipRollIn",.6)>0 && a.Evaluate("lipPress",.6)>0,"bilabial surface articulation");
            Check(a.Evaluate("upperLipDown",.6)>0 && a.Evaluate("upperLipDown",1.35)>0,"upper lip lowers for contact and rounded phonemes");
            Near(a.Evaluate("upperLipDown",1),0,1e-9,"upper lip lowering releases in silence");
            Check(a.Evaluate("lipPurse",1.35)>0,"rounded protrusion");Check(a.Evaluate("lowerLipBite",1.6)>.4,"labiodental contact");
            var fds=MetaHumanFaceMap.EvaluatePreview(a,.6,null,null);
            Check(fds["CTRL_expressions_mouthUpperLipRollInL"]>0,"new channels reach native FDS");
            var upper=OdysseyLipSync.Rendering.MouthWireTopology.Lip(fds,true);var lower=OdysseyLipSync.Rendering.MouthWireTopology.Lip(fds,false);
            Check(upper.Length==100,"lip ribbon topology");for(int i=0;i<25;++i)Near(upper[i].Y,lower[i].Y,1e-6,"closed lip seam");
            fds=MetaHumanFaceMap.EvaluatePreview(a,.35,null,null);upper=OdysseyLipSync.Rendering.MouthWireTopology.Lip(fds,true);lower=OdysseyLipSync.Rendering.MouthWireTopology.Lip(fds,false);Check(lower[12].Y-upper[12].Y>.02,"open topology aperture");
            float before=upper[12].Y;fds["CTRL_expressions_mouthUpperLipTowardsTeethL"]=1;fds["CTRL_expressions_mouthUpperLipTowardsTeethR"]=1;
            upper=OdysseyLipSync.Rendering.MouthWireTopology.Lip(fds,true);Check(upper[12].Y>before,"upper lip down moves contour instead of only thinning");Check(upper[12].Y<=lower[12].Y,"upper lip cannot cross lower contour");
            var down=a.Curves.Find(delegate(FacialCurve c){return c.Channel=="upperLipDown";});down.Manual=true;down.Keys.Clear();down.Keys.Add(new FacialKey{Time=0,Value=.77});
            Near(FacialAnimationGenerator.Generate(phones,fps,.7,a).Evaluate("upperLipDown",.6),.77,1e-9,"authored upper lip track preserved");
            a.Curves.Add(new FacialCurve{Channel="CTRL_expressions_jawOpen",RigBaked=true});
            var updated=FacialAnimationGenerator.Generate(phones,fps,.7,a);Check(!updated.Curves.Exists(delegate(FacialCurve c){return c.RigBaked;}),"stale bake removed before regeneration");
            a.Curves[a.Curves.Count-1].Locked=true;updated=FacialAnimationGenerator.Generate(phones,fps,.7,a);Check(updated.Curves.Exists(delegate(FacialCurve c){return c.Locked;}),"locked FDS retained");
        }
        using(var session=new OdysseyLipSync.Application.DocumentSession())
        {
            session.AddLine();phones.DialogueId=session.SelectedLine.Id;session.SelectedLine.Phonemes=phones;session.SelectedLine.Animation=FacialAnimationGenerator.Generate(phones,30,1,null);
            phones.Items[0].Word="a";phones.Items[1].Word="man";
            session.SetAudio(new PcmAudio(8000,1,new float[16000]));session.Seek(.49);
            var transition=OdysseyLipSync.Unreal.FacePreviewBridge.Transition(session);Check(transition!=null&&(bool)transition["Word"],"word boundary sent to Unreal");
            session.LayerPreview=new Dictionary<string,double>{{"ODYSSEY_layer_Eyelids_eyeBlinkL",.8}};var liveTransition=OdysseyLipSync.Unreal.FacePreviewBridge.Transition(session);Near(((Dictionary<string,double>)liveTransition["From"])["CTRL_expressions_eyeBlinkL"],.8,1e-8,"live layer retained in transition start");Near(((Dictionary<string,double>)liveTransition["To"])["CTRL_expressions_eyeBlinkL"],.8,1e-8,"live layer retained in transition end");session.LayerPreview=null;

            var jaw=session.Animation.Curves.Find(delegate(FacialCurve c){return c.Channel=="jawOpen";});jaw.Locked=true;
            transition=OdysseyLipSync.Unreal.FacePreviewBridge.Transition(session);Check(!((Dictionary<string,double>)transition["From"]).ContainsKey("CTRL_expressions_jawOpen"),"locked source excluded from native smoothing");
            session.Seek(1);Check(OdysseyLipSync.Unreal.FacePreviewBridge.Transition(session)==null,"no blend across silence");session.Seek(.49);Check(OdysseyLipSync.Unreal.FacePreviewBridge.Transition(session)!=null,"backward scrub restores deterministic transition");
            var report=new DialogueAudioMatchReport();report.Matches.Add(new DialogueAudioMatch{Character="MEETRA",Text="Hello.",Start=.2,End=.5});report.Matches.Add(new DialogueAudioMatch{Character="ATTON",Text="Yes.",Start=.5,End=.8});
            session.SetAudio(new PcmAudio(8000,1,new float[8000]));session.SetMatches(report);
            session.Seek(.3);Check(session.Subtitle=="MEETRA: Hello.","matched subtitle");session.Seek(.5);Check(session.Subtitle=="ATTON: Yes.","half-open speaker boundary");session.Seek(.9);Check(session.Subtitle=="","gap clears subtitle");session.Seek(.3);Check(session.Subtitle=="MEETRA: Hello.","backward subtitle scrub");session.SetAudio(new PcmAudio(8000,1,new float[8000]));Check(session.Subtitle=="","changing audio clears stale subtitles");
        }
    }
    private static void DirectionReaderFormatting(string directory)
    {
        string source="[stage] Quiet. Deep. Entirely without urgency.\n[speaker] VITIATE\nLipSync Directions: VITIATE | FACE CALM 5% | EYES EYE LOOK BOTH DOWN 6%\n[speech] Revan.\n[stage] The kneeling Sith lowers his head.\n[speaker] SITH LORD\n[lipsync] SITH LORD | HEAD DIRECTION LOOK DOWN 8% | EYES EYE LOOK BOTH DOWN 10%\nShall I order his destruction?";
        var palette=OdysseyLipSync.UI.OdysseyThemeManager.Palette;
        var prepared=OdysseyLipSync.Controls.ScreenplayReadingControl.Prepare(source,new[]{palette.Text,palette.Accent,palette.Muted,palette.Panel});
        var lines=ScreenplayParser.Parse(source,null);
        Check(prepared.Source==source&&prepared.Speech.Count==2,"direction formatting preserves source and excludes metadata from speech ranges");
        Check(lines.Count==2,"styled directions remain non-spoken parser metadata");
        using(var reader=new OdysseyLipSync.Controls.ScreenplayReadingControl())
        using(var host=new System.Windows.Forms.Form())
        {
            host.ShowInTaskbar=false;host.StartPosition=System.Windows.Forms.FormStartPosition.Manual;host.Location=new System.Drawing.Point(-30000,-30000);host.ClientSize=new System.Drawing.Size(700,370);
            reader.Install(prepared);reader.BindDialogue(lines);host.Controls.Add(reader);host.Show();System.Windows.Forms.Application.DoEvents();
            int label=reader.Text.IndexOf("LipSync Directions:");reader.Select(label,19);
            Check(reader.SelectionFont.Bold&&reader.SelectionFont.Name=="Segoe UI"&&reader.SelectionColor==palette.Accent,"directions have a bold accent label in a distinct font");
            var tint=reader.SelectionBackColor;
            Check(tint!=reader.BackColor,"directions have a shaded background");
            reader.Select(reader.Text.IndexOf("FACE CALM"),9);
            Check(!reader.SelectionFont.Bold&&!reader.SelectionFont.Italic&&reader.SelectionFont.Size==10&&reader.SelectionBackColor==tint,"direction commands use compact regular text with consistent shading");
            Check(!reader.Text.Contains("[lipsync]")&&reader.Text.IndexOf("LipSync Directions:",label+1)>label,"tagged and label syntax share reader formatting");
            foreach(var line in lines)Check(reader.HighlightDialogue(line.Id)&&reader.SelectedText==line.Text,"styled cue preserves following speech identity and highlight offsets");
            reader.HighlightDialogue(null);reader.Select(reader.Text.IndexOf("Revan."),6);
            Check(reader.SelectionFont.Name=="Courier New"&&reader.SelectionBackColor==reader.BackColor,"cue formatting does not bleed into dialogue");
            reader.Select(label,19);Check(reader.SelectionBackColor==tint,"scrubbing preserves direction shading");
            reader.Install(prepared);reader.Select(0,0);reader.ScrollToCaret();
            using(var bitmap=new System.Drawing.Bitmap(reader.Width,reader.Height)){reader.DrawToBitmap(bitmap,new System.Drawing.Rectangle(0,0,reader.Width,reader.Height));bitmap.Save(Path.Combine(directory,"screenplay-direction-formatting.png"));}
            var dark=System.Drawing.Color.FromArgb(30,30,30);
            var themed=OdysseyLipSync.Controls.ScreenplayReadingControl.Prepare(source,new[]{System.Drawing.Color.White,System.Drawing.Color.Cyan,System.Drawing.Color.Gray,dark});
            reader.BackColor=dark;reader.Install(themed);reader.Select(reader.Text.IndexOf("LipSync Directions:"),19);
            Check(reader.SelectionBackColor.R<50&&reader.SelectionBackColor.G<60&&reader.SelectionColor.ToArgb()==System.Drawing.Color.Cyan.ToArgb(),"direction shading adapts to dark reader colors");
        }
    }
    private static void AutoKeyAndDirections(string directory)
    {
        var controls=new List<FacialControlDefinition>(FacialLayerAuthoring.Controls);
        var left=controls.Find(c=>c.Positive.Id=="Eyes_eyeLookRightL");var right=controls.Find(c=>c.Positive.Id=="Eyes_eyeLookRightR");
        var invalid=new FacialAnimation{Duration=4};Reject(delegate{FacialLayerAuthoring.SetAutoKey(invalid,left,1,double.NaN,true,FacialInterpolation.Linear);},"invalid AutoKey value rejected");Check(invalid.Curves.Count==0,"invalid AutoKey leaves tracks unchanged");
        using(var session=new OdysseyLipSync.Application.DocumentSession()){
            session.AddLine();session.SelectedLine.Animation=new FacialAnimation{Duration=4,FramesPerSecond=60,DialogueId=session.SelectedLine.Id};session.Notify();
            session.AutoKeyControls(new[]{left,right},2,.9,true,FacialInterpolation.Linear);Check(session.Animation.Curves.Count==0,"AutoKey off never authors keys");
            session.AutoKey=true;session.AutoKeyControls(new[]{left,right},2,.9,true,FacialInterpolation.Linear);
            Near(session.Animation.Evaluate(left.Positive.WeightChannel,0),0,0,"AutoKey establishes frame zero");
            Near(MetaHumanFaceMap.EvaluatePreview(session.Animation,1,null,null)["CTRL_expressions_eyeLookRightL"],.4,1e-8,"AutoKey interpolates from the initial neutral pose");
            Near(session.Animation.Evaluate(right.Positive.WeightChannel,2),.8,1e-8,"AutoKey keys the linked side");
            session.Undo();Check(session.Animation.Curves.Count==0,"AutoKey linked edit is one undo");session.Redo();
            session.AutoKeyControls(new[]{left,right},2.001,.7,true,FacialInterpolation.Linear);Check(session.Animation.Curves.Find(c=>c.Channel==left.Positive.WeightChannel).Keys.Count==2,"same frame replaces its key");
            session.Seek(3);Near(session.Animation.Evaluate(left.Positive.WeightChannel,2),.4,1e-8,"scrubbing creates no key");
            session.Animation.Curves.Find(c=>c.Channel==right.Positive.WeightChannel).Locked=true;
            Reject(delegate{session.AutoKeyControls(new[]{left,right},3,1,true,FacialInterpolation.Linear);},"locked linked track rejects whole AutoKey operation");
            Check(!session.Animation.Curves.Find(c=>c.Channel==left.Positive.WeightChannel).Keys.Exists(k=>k.Time==3),"failed paired key leaves the other side unchanged");
            session.NewProject();Check(!session.AutoKey,"new document disarms AutoKey");
            session.AddLine();session.SelectedLine.Animation=new FacialAnimation{Duration=4,FramesPerSecond=60,DialogueId=session.SelectedLine.Id};session.Notify();
            var lines=ScreenplayParser.Parse("[speaker] VITIATE\n[lipsync] VITIATE | EYES EYE LOOK BOTH LEFT 40%\n[speech] Revan.",null);
            var report=new DialogueAudioMatchReport{SelectedCharacter="VITIATE"};report.Matches.Add(new DialogueAudioMatch{DialogueId=lines[0].Id,Character="VITIATE",Text="Revan.",Start=.2,End=3});
            LipSyncDirectionAuthoring.Apply(session.Animation,lines,report,CancellationToken.None);
            var baked=MetaHumanFaceMap.BakePreview(session.Animation,null,CancellationToken.None);session.Animation.Curves.AddRange(baked.Curves);session.InvalidatePreview();
            Near(session.CapturePreview().Evaluate()["CTRL_expressions_eyeLookLeftL"],0,1e-8,"direction starts neutral");session.Seek(1);
            Near(session.CapturePreview().Evaluate()["CTRL_expressions_eyeLookLeftL"],.4,1e-8,"directions on");session.UseDetectedDirections=false;
            Near(session.CapturePreview().Evaluate()["CTRL_expressions_eyeLookLeftL"],0,1e-8,"directions off also supersedes cached baked controls");
            Near(MetaHumanFaceMap.BakePreview(session.Animation,null,CancellationToken.None).Evaluate("CTRL_expressions_eyeLookLeftL",1),0,1e-8,"export respects direction toggle");
            var phones=new PhonemeResource();phones.Items.Add(new TimedPhoneme{Symbol="AA",Start=.2,End=.6});var regenerated=FacialAnimationGenerator.Generate(phones,60,1,session.Animation,.08,FacialInterpolation.Linear,new CurveGenerationSettings());LipSyncDirectionAuthoring.Apply(regenerated,lines,report,CancellationToken.None);Check(!LipSyncDirectionAuthoring.Enabled(regenerated),"regeneration preserves directions off");Near(MetaHumanFaceMap.EvaluatePreview(regenerated,1,null,null)["CTRL_expressions_eyeLookLeftL"],0,1e-8,"regenerated directions stay muted");
            session.Undo();Check(session.UseDetectedDirections,"direction switch undo");session.Redo();Check(!session.UseDetectedDirections,"direction switch redo");
            session.AutoKey=true;session.AutoKeyControls(new[]{left},1,.8,true,FacialInterpolation.Linear);
            Near(session.CapturePreview().Evaluate()["CTRL_expressions_eyeLookRightL"],.6,1e-8,"manual correction stays active with directions muted");
            Check(session.Animation.Curves.Find(c=>c.Channel==left.Positive.WeightChannel).Keys.Count==2,"editing muted directions creates an independent manual track without reviving generated keys");
            session.Save(Path.Combine(directory,"autokey-directions.json"));session.Open(Path.Combine(directory,"autokey-directions.json"));session.SelectLine(0);Check(!session.UseDetectedDirections&&!session.AutoKey,"reload preserves directions preference and disarms AutoKey");
            using(var setup=new OdysseyLipSync.Controls.FacialSetupControl(session)){
                object row=null;foreach(object item in (System.Collections.IEnumerable)Field(setup,"rows_"))if(((FacialLayerDefinition)Field(item,"Definition")).Id==left.Positive.Id)row=item;
                var slider=(OdysseyLipSync.Controls.OdysseyStrengthSlider)Field(row,"Slider");session.Seek(2);session.AutoKey=true;slider.Value=95;
                setup.GetType().GetMethod("PreviewLayer",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).Invoke(setup,new object[]{slider,EventArgs.Empty});
                setup.GetType().GetMethod("CommitLayer",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).Invoke(setup,new object[]{slider,EventArgs.Empty});
                Near(session.Animation.Evaluate(left.Positive.WeightChannel,2),.9,1e-8,"slider release commits AutoKey");Check(session.LayerPreview==null,"keyed audition releases to the animation");session.Seek(1);Check(slider.Value==80,"scrubbing displays the keyed pose");
            }
            using(var workspace=new OdysseyLipSync.Controls.ProductionWorkflowControl(session))using(var host=new System.Windows.Forms.Form()){
                host.ShowInTaskbar=false;host.StartPosition=System.Windows.Forms.FormStartPosition.Manual;host.Location=new System.Drawing.Point(-30000,-30000);host.ClientSize=new System.Drawing.Size(1400,900);host.Controls.Add(workspace);host.Show();System.Windows.Forms.Application.DoEvents();workspace.RefreshTransport(false,"");
                var auto=(System.Windows.Forms.Button)Field(workspace,"autoKeyButton_");var directions=(System.Windows.Forms.Button)Field(workspace,"directionsButton_");var cancel=(System.Windows.Forms.Button)Field(workspace,"cancelButton_");
                Check(auto.Left>=cancel.Right&&directions.Left>=auto.Right&&auto.Top==cancel.Top,"authoring buttons sit immediately after Cancel");
                Check(auto.BackColor==System.Drawing.Color.FromArgb(192,57,57),"armed AutoKey uses the requested red surface");auto.PerformClick();Check(!session.AutoKey&&auto.BackColor==System.Drawing.Color.FromArgb(8,122,88),"disarmed AutoKey uses the requested green surface");
                directions.PerformClick();Check(session.UseDetectedDirections&&directions.Text=="Directions: On","direction button restores authored directions");Check(directions.BackColor==OdysseyLipSync.UI.OdysseyThemeManager.Palette.Accent,"enabled directions use the checked-control navy");
                using(var bitmap=new System.Drawing.Bitmap(auto.Parent.Width,auto.Parent.Height)){auto.Parent.DrawToBitmap(bitmap,new System.Drawing.Rectangle(0,0,bitmap.Width,bitmap.Height));bitmap.Save(Path.Combine(directory,"autokey-transport.png"));}
            }
        }
    }
    private static void ReadableScreenplay()
    {
        string source="[section] STAR WARS\n[note] Production notes {draft} \\ revised\n## SCENE 003 – THOSE WHO REMAIN\n[id=11111111-2222-3333-4444-555555555555]\n[speaker] MEETRA\n[delivery] quietly\n[speech] I was wrong. [pause]\n[stage] She looks away.\n[unassigned] Unassigned words\n[branch-choice] LIGHT SIDE";
        using(var reader=new OdysseyLipSync.Controls.ScreenplayReadingControl())
        {
            reader.LoadScreenplay(source);
            string text=reader.Text;
            Check(text.Contains("STAR WARS\nProduction notes {draft} \\ revised\n"),"reader preserves real paragraph breaks and literal RTF characters");
            Check(text.Contains("MEETRA\nquietly\nI was wrong. [pause]\nShe looks away."),"reader separates character, delivery, speech and stagewriting");
            Check(!text.Contains("[speaker]") && !text.Contains("[note]") && !text.Contains("11111111"),"reader hides internal structure and IDs");
            Check(text.Contains("SCENE 003 – THOSE WHO REMAIN") && text.Contains("Unassigned words") && text.Contains("LIGHT SIDE"),"reader retains Unicode, annotations and branches");
            reader.Select(text.IndexOf("MEETRA"),6); Check(reader.SelectionFont.Bold,"character cue is visually distinct");
            reader.Select(text.IndexOf("She looks away."),15); Check(reader.SelectionFont.Italic,"stagewriting is visually distinct");
            Check(reader.ReadOnly && reader.WordWrap,"reading view cannot mutate source and wraps narrow windows");
            var lines=ScreenplayParser.Parse(source,null); reader.BindDialogue(lines);
            Check(reader.HighlightDialogue(lines[0].Id) && reader.SelectedText=="I was wrong. [pause]","follow selects spoken paragraph without stagewriting");
            Check(!reader.HighlightDialogue("missing") && reader.SelectionLength==0,"missing or silent interval clears highlight");
            string repeats="[speaker] ATTON\n[speech] Yes.\n[speaker] MEETRA\n[speech] Yes.\n[speaker] ATTON\n[speech] Yes.";
            reader.LoadScreenplay(repeats); lines=ScreenplayParser.Parse(repeats,null); reader.BindDialogue(lines);
            reader.HighlightDialogue(lines[0].Id); int first=reader.SelectionStart;
            reader.HighlightDialogue(lines[2].Id); Check(reader.SelectionStart>first,"duplicate dialogue follows persistent identity and source occurrence");
            reader.HighlightDialogue(lines[0].Id); Check(reader.SelectionStart==first,"backward scrubbing restores earlier dialogue");
            reader.LoadScreenplay("EXT. SHIP\r\n\r\nMEETRA\r\nHello there.\r\n");
            Check(reader.Text.Contains("MEETRA\nHello there."),"conventional screenplay remains readable");
        }
        using(var reader=new OdysseyLipSync.Controls.ScreenplayReadingControl())
        using(var host=new System.Windows.Forms.Form())
        {
            host.ShowInTaskbar=false;host.StartPosition=System.Windows.Forms.FormStartPosition.Manual;
            host.Location=new System.Drawing.Point(-30000,-30000);host.ClientSize=new System.Drawing.Size(440,180);
            var sourceText=new StringBuilder();for(int i=0;i<40;i++)sourceText.AppendLine("[speaker] ALEX\n[speech] Spoken paragraph "+i+".");
            reader.LoadScreenplay(sourceText.ToString());var lines=ScreenplayParser.Parse(sourceText.ToString(),null);reader.BindDialogue(lines);
            host.Controls.Add(reader);host.Show();System.Windows.Forms.Application.DoEvents();reader.Hide();
            reader.HighlightDialogue(lines[39].Id);reader.Select(0,0);reader.ScrollToCaret();
            reader.Show();System.Windows.Forms.Application.DoEvents();
            Check(reader.SelectedText=="Spoken paragraph 39.","returning to the reader reveals the active playback paragraph");
            var position=reader.GetPositionFromCharIndex(reader.SelectionStart);
            Check(position.Y>=-reader.Font.Height&&position.Y<reader.ClientSize.Height,"restored reader scrolls active dialogue into its visible viewport");
            reader.HighlightDialogue(lines[0].Id);position=reader.GetPositionFromCharIndex(reader.SelectionStart);
            Check(reader.SelectedText=="Spoken paragraph 0."&&position.Y>=-reader.Font.Height&&position.Y<reader.ClientSize.Height,"backward playback seek scrolls the restored reader to earlier dialogue");
            foreach(int height in new[]{180,350}){
                host.ClientSize=new System.Drawing.Size(440,height);
                foreach(int row in new[]{0,20,39}){
                    reader.HighlightDialogue(lines[row].Id);position=reader.GetPositionFromCharIndex(reader.SelectionStart);
                    Check(Math.Abs(position.Y+reader.Font.Height/2-reader.ClientSize.Height/2)<=reader.Font.Height*2,"spoken paragraph centered at document edges and after resizing: "+row);
                }
            }
        }
    }
    private static void FacialSetupLayers(string directory)
    {
        var defs=new List<FacialLayerDefinition>(FacialLayerAuthoring.Definitions);var jaw=defs.Find(delegate(FacialLayerDefinition d){return d.Id=="Jaw_jawOpen";});var blink=defs.Find(delegate(FacialLayerDefinition d){return d.Id=="Eyelids_eyeBlinkL";});var head=defs.Find(delegate(FacialLayerDefinition d){return d.Id=="HeadDirection_Lookleft";});
        var animation=new FacialAnimation{Duration=1};animation.Curves.Add(new FacialCurve{Channel="jawOpen",Keys=new List<FacialKey>{new FacialKey{Time=0,Value=.2}}});
        FacialLayerAuthoring.SetKey(animation,jaw,0,.4,true,FacialInterpolation.Linear);FacialLayerAuthoring.SetKey(animation,blink,0,0,true,FacialInterpolation.Linear);FacialLayerAuthoring.SetKey(animation,blink,.5,.8,true,FacialInterpolation.Linear);FacialLayerAuthoring.SetKey(animation,blink,.8,.8,false,FacialInterpolation.Linear);FacialLayerAuthoring.SetKey(animation,head,.5,.6,true,FacialInterpolation.Linear);
        var evaluated=MetaHumanFaceMap.EvaluatePreview(animation,.5,null,null);Near(evaluated["CTRL_expressions_jawOpen"],.6,1e-8,"keyable jaw layer combines with speech");Near(evaluated["CTRL_expressions_eyeBlinkL"],.8,1e-8,"independent eyelid intensity");Near(evaluated["ODYSSEY_head_HeadDirection_Lookleft"],.6,1e-8,"keyable head direction reaches preview/export");Near(MetaHumanFaceMap.EvaluatePreview(animation,.9,null,null)["CTRL_expressions_eyeBlinkL"],0,1e-8,"keyed enabled state switches off");
        var baked=MetaHumanFaceMap.BakePreview(animation,null,CancellationToken.None);Near(baked.Evaluate("ODYSSEY_head_HeadDirection_Lookleft",0),0,1e-8,"head bake retains initial neutral interval");Near(MetaHumanFaceMap.EvaluatePreview(baked,.5,null,null)["ODYSSEY_head_HeadDirection_Lookleft"],.6,1e-8,"baked animation retains head motion on reload");animation.Curves.AddRange(baked.Curves);Near(MetaHumanFaceMap.EvaluatePreview(animation,.5,null,null)["CTRL_expressions_jawOpen"],.6,1e-8,"cached FDS bake does not apply layers twice");
        var round=PerformanceResourceSerializer.ReadAnimation(PerformanceResourceSerializer.WriteAnimation(animation));Check(FacialLayerAuthoring.Enabled(round,jaw,.5),"enabled keys persist");var weight=round.Curves.Find(delegate(FacialCurve c){return c.Channel==jaw.WeightChannel;});weight.Locked=true;Reject(delegate{FacialLayerAuthoring.SetKey(round,jaw,.3,.1,true,FacialInterpolation.Linear);},"locked expression layer protected");
        using(var session=new OdysseyLipSync.Application.DocumentSession()){
            session.AddLine();animation.DialogueId=session.SelectedLine.Id;session.SelectedLine.Animation=animation;string before=session.Snapshot();FacialLayerAuthoring.SetKey(animation,jaw,.3,.9,true,FacialInterpolation.Linear);session.CommitProperties(before);session.Undo();Near(FacialLayerAuthoring.Strength(session.Animation,jaw,.3),.4,1e-8,"expression key undo uses real session history");session.Redo();Near(FacialLayerAuthoring.Strength(session.Animation,jaw,.3),.9,1e-8,"expression key redo");
            long revision=session.SubtitleRevision;session.AcceptSubtitleState(false,revision+5);Check(!session.ShowSubtitles,"Unreal subtitle toggle accepted");session.AcceptSubtitleState(true,revision+4);Check(!session.ShowSubtitles,"stale subtitle echo ignored");session.ShowSubtitles=true;Check(session.SubtitleRevision>revision+5,"desktop subtitle toggle advances shared revision");
            using(var host=new System.Windows.Forms.Form())using(var setup=new OdysseyLipSync.Controls.FacialSetupControl(session)){
                host.ShowInTaskbar=false;host.StartPosition=System.Windows.Forms.FormStartPosition.Manual;host.Location=new System.Drawing.Point(-30000,-30000);host.Controls.Add(setup);host.ClientSize=new System.Drawing.Size(390,740);host.Show();setup.BindGeneration(60,.09,FacialInterpolation.Bezier,new CurveGenerationSettings{CustomBezier=true,InWeight=.2,OutWeight=.7});Near(setup.LeadSeconds,.09,1e-9,"speech controls preserve source lead in seconds");Near(setup.GenerationSettings.OutWeight,.7,1e-9,"generation handle settings bind actual model");
                var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;var sections=(System.Windows.Forms.FlowLayoutPanel)setup.GetType().GetField("sections_",flags).GetValue(setup);
                foreach(System.Windows.Forms.Control group in sections.Controls)foreach(System.Windows.Forms.Control control in group.Controls){
                    var button=control as System.Windows.Forms.Button;
                    if(button!=null && button.Text.StartsWith("▸") && button.Text.EndsWith("Eyelids"))button.PerformClick();
                }
                DockingInteractionTests.WaitForSections(setup);
                var layerRows=(System.Collections.IEnumerable)setup.GetType().GetField("rows_",flags).GetValue(setup);
                foreach(object row in layerRows){
                    var definition=(FacialLayerDefinition)row.GetType().GetField("Definition").GetValue(row);if(definition.Id!=blink.Id)continue;
                    var slider=(OdysseyLipSync.Controls.OdysseyStrengthSlider)row.GetType().GetField("Slider").GetValue(row);
                    var enabled=(System.Windows.Forms.CheckBox)row.GetType().GetField("Enabled").GetValue(row);
                    var key=(System.Windows.Forms.Button)row.GetType().GetField("Key").GetValue(row);
                    var remove=(System.Windows.Forms.Button)row.GetType().GetField("Remove").GetValue(row);
                    var worker=(System.ComponentModel.BackgroundWorker)setup.GetType().GetField("keyWorker_",flags).GetValue(setup);
                    session.Seek(.5);string untouched=session.Snapshot();enabled.Checked=false;Check(session.Snapshot()==untouched,"enabling expressions never creates keys");enabled.Checked=true;
                    var mouse=new System.Windows.Forms.MouseEventArgs(System.Windows.Forms.MouseButtons.Left,1,slider.Width-6,12,0);slider.GetType().GetMethod("OnMouseDown",flags).Invoke(slider,new object[]{mouse});
                    Near(session.LayerPreview[blink.WeightChannel],1,1e-8,"drag previews full expression strength without reset");slider.GetType().GetMethod("OnMouseUp",flags).Invoke(slider,new object[]{mouse});
                    Check(session.Snapshot()==untouched,"slider release never creates keys");
                    Check(key.CanSelect,"blink key button is visible and enabled");
                    key.PerformClick();var deadline=System.Diagnostics.Stopwatch.StartNew();while(worker.IsBusy&&deadline.ElapsedMilliseconds<3000){System.Windows.Forms.Application.DoEvents();Thread.Sleep(2);}System.Windows.Forms.Application.DoEvents();
                    Near(FacialLayerAuthoring.Strength(session.Animation,blink,.5),1,1e-8,"explicit button asynchronously commits key");Check(session.LayerPreview==null,"keyed audition cleared");
                    session.Undo();Near(FacialLayerAuthoring.Strength(session.Animation,blink,.5),.8,1e-8,"named curve undo restores intensity");session.Redo();
                    remove.PerformClick();deadline.Restart();while(worker.IsBusy&&deadline.ElapsedMilliseconds<3000){System.Windows.Forms.Application.DoEvents();Thread.Sleep(2);}System.Windows.Forms.Application.DoEvents();
                    Check(!session.Animation.Curves.Find(c=>c.Channel==blink.WeightChannel).Keys.Exists(k=>Math.Abs(k.Time-.5)<1e-8),"remove button removes playhead key");session.Undo();Near(FacialLayerAuthoring.Strength(session.Animation,blink,.5),1,1e-8,"remove undo restores key");
                    string status="";setup.StatusChanged+=delegate(string message){status=message;};session.Seek(.6);key.PerformClick();var settings=session.CaptureGenerationSettings();settings.AnticipationSeconds=.1;session.CommitGenerationSettings(settings);deadline.Restart();while(worker.IsBusy&&deadline.ElapsedMilliseconds<3000){System.Windows.Forms.Application.DoEvents();Thread.Sleep(2);}System.Windows.Forms.Application.DoEvents();Check(status.Contains("changed during key editing"),"stale worker reports document change");Check(!session.Animation.Curves.Find(c=>c.Channel==blink.WeightChannel).Keys.Exists(k=>Math.Abs(k.Time-.6)<1e-8),"stale worker cannot overwrite newer document");
                    key.PerformClick();setup.CancelPendingKey();deadline.Restart();while(worker.IsBusy&&deadline.ElapsedMilliseconds<3000){System.Windows.Forms.Application.DoEvents();Thread.Sleep(2);}System.Windows.Forms.Application.DoEvents();Check(status.Contains("cancelled")&&!session.Animation.Curves.Find(c=>c.Channel==blink.WeightChannel).Keys.Exists(k=>Math.Abs(k.Time-.6)<1e-8),"cancelled expression key leaves data unchanged");break;
                }
                foreach(int width in new[]{260,390}){host.ClientSize=new System.Drawing.Size(width,740);System.Windows.Forms.Application.DoEvents();using(var image=new System.Drawing.Bitmap(host.Width,host.Height)){host.DrawToBitmap(image,new System.Drawing.Rectangle(0,0,image.Width,image.Height));image.Save(Path.Combine(directory,"facial-setup-"+width+".png"));}}
            }
        }
    }
    [System.Runtime.InteropServices.DllImport("OdysseyMetaHuman.dll",CallingConvention=System.Runtime.InteropServices.CallingConvention.Cdecl)]
    static extern int odmh_vertices(IntPtr handle,[System.Runtime.InteropServices.Out]float[] vertices,int length);
    static float[] ReadPose(OdysseyLipSync.Rendering.MetaHumanModel model)
    {
        Check(model.Ready,model.Status);
        var ptr=(IntPtr)Field(model,"native_");
        var vertices=new float[odmh_vertices(ptr,null,0)];
        odmh_vertices(ptr,vertices,vertices.Length);
        return vertices;
    }
    static double PoseDifference(float[] a,float[] b)
    {
        double distance=0;
        for(int i=0;i<a.Length;i++)distance=Math.Max(distance,Math.Abs(a[i]-b[i]));
        return distance;
    }
    private static void FeedbackRecording(string directory)
    {
        string json="{\"Format\":\"odyssey.face-feedback\",\"Version\":1,\"Session\":\"desktop\",\"Stream\":\"native\",\"Character\":\"face\",\"Pose\":\"Content pack\",\"Sequence\":1,\"EngineSeconds\":10,\"PlaybackSeconds\":0,\"Curves\":{\"CTRL_expressions_jawOpen\":0.2}}";
        var shared=json.Replace("\"Sequence\":1", "\"Sequence\":1,\"ShowSubtitles\":false,\"SubtitleRevision\":1234,\"PluginVersion\":\"test-version\"");var state=OdysseyLipSync.Unreal.FaceFeedback.Parse(shared,"desktop");Check(state.HasSubtitleState&&!state.ShowSubtitles&&state.SubtitleRevision==1234&&state.PluginVersion=="test-version","native subtitle state and version parsed");
        var frame=OdysseyLipSync.Unreal.FaceFeedback.Parse(json,"desktop");
        var localHead=new Dictionary<string,double>{{"ODYSSEY_head_HeadDirection_Lookleft",.35}};
        Near(frame.Compose(localHead)["ODYSSEY_head_HeadDirection_Lookleft"],.35,1e-9,"legacy face return preserves authored head");
        string bones=json.Replace("\"Curves\":","\"SourceSequence\":50,\"Motion\":{\"neck_01\":[0,0,0,1,-0.1,0,0],\"neck_02\":[0,0,0,1,0,0,0],\"head\":[0,0,0,1,0,0,0],\"Projected\":[-0.2,0,0,0,0,0]},\"Curves\":");
        var linked=OdysseyLipSync.Unreal.FaceFeedback.Parse(bones,"desktop");
        using(var model=new OdysseyLipSync.Rendering.MetaHumanModel()){
            var neutral=new Dictionary<string,double>();
            model.Evaluate(null,neutral);var rest=ReadPose(model);
            var q=new float[21];q[3]=q[10]=q[17]=1;
            model.EvaluatePose(null,localHead,q);
            Check(PoseDifference(rest,ReadPose(model))<.0001,"neutral return replaces local movement");
            for(int bone=0;bone<3;bone++){
                q[bone*7+4]=-.1f;
                model.EvaluatePose(null,neutral,q);
                Check(PoseDifference(rest,ReadPose(model))>.001,"independent live motion on joint "+bone);
                q[bone*7+4]=0;
            }
            model.Evaluate(null,localHead);var authored=ReadPose(model);
            double halfAngle=-.35*45*Math.PI/360;
            q[16]=(float)Math.Sin(halfAngle);q[17]=(float)Math.Cos(halfAngle);
            model.EvaluatePose(null,neutral,q);
            Check(PoseDifference(authored,ReadPose(model))<.0001,"Unreal yaw matches desktop DNA sign and pivot");
            model.Evaluate(null,neutral);
            Check(PoseDifference(rest,ReadPose(model))<.0001,"clearing feedback resets all three joints");
        }
        Check(linked.SourceSequence==50&&linked.Motion.Length==21&&linked.Motion[4]<0,"signed neck motion and source sequence");
        Near(linked.Compose(localHead)["ODYSSEY_head_HeadDirection_Lookright"],.2,1e-6,"returned motion projection");
        Near(linked.Compose(localHead)["ODYSSEY_head_HeadDirection_Lookleft"],0,0,"no double head motion");
        Check(linked.Curves.Count==1&&localHead.Count==1,"authored and return dictionaries isolated");
        Check(OdysseyLipSync.Unreal.FaceFeedback.Parse(bones.Replace("0,0,0,1","0,0,0,0"),"desktop").Motion==null,"invalid quaternion falls back as a unit");
        using(var previewSession=new OdysseyLipSync.Application.DocumentSession())using(var face=new OdysseyLipSync.Controls.FacialPreviewControl(previewSession))using(var image=new System.Drawing.Bitmap(300,400)){
            face.Size=image.Size;frame.Received=DateTime.UtcNow;face.SetFeedback(frame);face.DrawToBitmap(image,new System.Drawing.Rectangle(0,0,300,400));var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;Check(object.ReferenceEquals(face.GetType().GetField("feedback_",flags).GetValue(face),frame),"character preview accepts actual Unreal feedback");Check(previewSession.LayerPreview==null,"returned pose never feeds outgoing live layers");
        }
Near(frame.Curves["CTRL_expressions_jawOpen"],.2,1e-9,"returned evaluated control");Near(OdysseyLipSync.Unreal.FaceFeedback.Parse(json.Replace("CTRL_expressions_jawOpen","ctrl_expressions_jawopen"),"desktop").Curves["CTRL_expressions_jawOpen"],.2,1e-9,"Unreal FName casing accepted and canonicalized");
        Reject(delegate{OdysseyLipSync.Unreal.FaceFeedback.Parse(json,"other");},"return session isolation");Reject(delegate{OdysseyLipSync.Unreal.FaceFeedback.Parse(json.Replace("0.2}","999}"),"desktop");},"unbounded return value rejected");
        var capture=new OdysseyLipSync.Unreal.FeedbackCapture();capture.Start();var overshoot=OdysseyLipSync.Unreal.FaceFeedback.Parse(json.Replace("0.2}","-0.01}"),"desktop");capture.Append(overshoot);capture.Stop();capture.Animation.Validate();Near(capture.Animation.Curves[0].Keys[0].Value,0,0,"native overshoot captured within normalized SDK range");capture.Start();capture.Append(frame);capture.Append(frame);Check(capture.Animation.Curves[0].Keys.Count==1,"duplicate return sample ignored");
        var next=OdysseyLipSync.Unreal.FaceFeedback.Parse(json.Replace("\"Sequence\":1","\"Sequence\":2").Replace("\"EngineSeconds\":10","\"EngineSeconds\":10.1").Replace("0.2}","0.8}"),"desktop");capture.Append(next);capture.Stop();
        Near(capture.Animation.Curves[0].Keys[1].Time,.1,1e-9,"capture uses native elapsed time independently of paused desktop clock");Check(capture.Animation.Curves[0].Manual,"returned take is editable");
        string path=Path.Combine(directory,"captured-return.json");File.WriteAllText(path,PerformanceResourceSerializer.WriteAnimation(capture.Animation));var loaded=PerformanceResourceSerializer.ReadAnimation(File.ReadAllText(path));Near(loaded.Evaluate("CTRL_expressions_jawOpen",.05),.5,1e-8,"capture round trip and interpolation");
        capture.Start();capture.Append(frame);next.EngineSeconds=11;capture.Append(next);Check(!capture.Recording&&capture.Animation.Curves[0].Keys.Count==1,"return gap preserves partial capture without inventing samples");
        capture.Start();capture.Append(frame);next.Stream="different";capture.Append(next);Check(!capture.Recording,"native stream switch stops capture");
        next.Stream=frame.Stream;next.EngineSeconds=10.1;next.Curves.Clear();next.Curves.Add("CTRL_expressions_eyeBlinkL",.5);
        capture.Start();capture.Append(frame);capture.Append(next);capture.Stop();Near(capture.Animation.Evaluate("CTRL_expressions_jawOpen",.1),0,1e-8,"removed return channel resets instead of holding its previous pose");Near(capture.Animation.Evaluate("CTRL_expressions_eyeBlinkL",0),0,1e-8,"new returned channel starts neutral");
        using(var host=new System.Windows.Forms.Form())using(var view=new OdysseyLipSync.Controls.UnrealFeedbackControl()){
            host.ShowInTaskbar=false;host.StartPosition=System.Windows.Forms.FormStartPosition.Manual;host.Location=new System.Drawing.Point(-30000,-30000);host.Size=new System.Drawing.Size(900,500);host.Controls.Add(view);host.Show();
            var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
            frame.Received=next.Received=DateTime.UtcNow;
            view.UpdateFeedback(frame);view.GetType().GetMethod("Record",flags).Invoke(view,new object[]{null,EventArgs.Empty});
            var trace=(OdysseyLipSync.Controls.FeedbackTraceControl)Field(view,"trace_");int paints=0;trace.Invalidated+=delegate{paints++;};
            view.UpdateFeedback(next,false);Check(paints==0,"held feedback records without invalidating the trace");
            view.UpdateFeedback(next,true);Check(paints==1,"resuming feedback refreshes the latest trace once");
            view.GetType().GetMethod("Stop",flags).Invoke(view,new object[]{null,EventArgs.Empty});
            var take=(OdysseyLipSync.Application.DocumentSession)view.GetType().GetField("take_",flags).GetValue(view);Check(take.Animation!=null&&take.Animation.Curves.Count==2,"record and stop attach a separate editable take to the actual graph");
            var settle=System.Diagnostics.Stopwatch.StartNew();while(settle.ElapsedMilliseconds<300){System.Windows.Forms.Application.DoEvents();Thread.Sleep(5);}
            using(var shot=new System.Drawing.Bitmap(host.Width,host.Height)){host.DrawToBitmap(shot,new System.Drawing.Rectangle(0,0,shot.Width,shot.Height));shot.Save(Path.Combine(directory,"unreal-return-captured.png"));}
        }
    }
    private static void LegacyLipAndUnrealCsv(string directory,string fixtures)
    {
        string root=Path.Combine(directory,"legacy-"+Guid.NewGuid().ToString("N").Substring(0,8)); Directory.CreateDirectory(root);
        string lip=Path.Combine(root,"old.lip");
        using(var writer=new BinaryWriter(File.Create(lip))) { writer.Write(Encoding.ASCII.GetBytes("LIP V1.0")); writer.Write(.25f); writer.Write(3u); writer.Write(0f);writer.Write((byte)0);writer.Write(.125f);writer.Write((byte)11);writer.Write(.25f);writer.Write((byte)3); }
        var animation=LegacyLipReader.Load(lip); Near(animation.Evaluate("lipClose",.125),1,1e-9,"LIP MPB closure"); Near(animation.Evaluate("jawOpen",.25),.85,1e-9,"LIP open pose");
        Near(animation.Curves[0].Keys[1].Time,.125,0,"original LIP timestamp retained");Check(animation.Curves[0].Manual,"legacy curves protected");
        byte[] valid=File.ReadAllBytes(lip);byte[] bad=(byte[])valid.Clone();bad[20]=16;File.WriteAllBytes(lip,bad);Reject(delegate{LegacyLipReader.Load(lip);},"invalid legacy shape");
        File.WriteAllBytes(lip,new byte[16]);Reject(delegate{LegacyLipReader.Load(lip);},"bad legacy header"); File.WriteAllBytes(lip,valid);
        var baked=MetaHumanFaceMap.BakePreview(animation,null,CancellationToken.None);
        var culture=Thread.CurrentThread.CurrentCulture; string csv;
        try { Thread.CurrentThread.CurrentCulture=new System.Globalization.CultureInfo("fr-FR"); csv=Odyssey.Classes.Systems.Dialogue.Export.UnrealCurveTableExporter.Write(baked,CancellationToken.None); }
        finally { Thread.CurrentThread.CurrentCulture=culture; }
        Check(csv.StartsWith("Name,0,0.016666"),"standard CurveTable seconds and invariant culture"); Check(csv.Contains("CTRL_expressions_jawOpen,"),"FDS names exported");
        string[] rows=csv.Trim().Split('\n');Check(rows.Length==61,"sixty control rows plus header");foreach(string row in rows)Check(row.Trim().Split(',').Length==rows[0].Trim().Split(',').Length,"rectangular curve CSV");
        File.WriteAllText(Path.Combine(root,"curves.csv"),csv);
        string oldProject=Path.Combine(root,"legacy-project.odlg"); DialogueProjectSerializer.Save(new DialogueProject(),oldProject);
        using(var session=new OdysseyLipSync.Application.DocumentSession()) { session.Open(oldProject); session.Save(oldProject); Check(session.FilePath.EndsWith(".json") && File.Exists(oldProject),"saving a legacy editor project uses JSON and retains the old original"); }

        byte[] mp3=File.ReadAllBytes(Path.Combine(fixtures,"mono-cbr.mp3"));
        string wrapped=Path.Combine(root,"wrapped.wav");
        using(var writer=new BinaryWriter(File.Create(wrapped)))
        {
            writer.Write(Encoding.ASCII.GetBytes("RIFF"));writer.Write((uint)(36+mp3.Length));writer.Write(Encoding.ASCII.GetBytes("WAVEfmt "));writer.Write(16u);
            writer.Write((ushort)1);writer.Write((ushort)1);writer.Write(22050u);writer.Write(44100u);writer.Write((ushort)2);writer.Write((ushort)16);
            writer.Write(Encoding.ASCII.GetBytes("data"));writer.Write(0u);writer.Write(mp3);
        }
        var decoded=OdysseyLipSync.Interoperability.AudioImporter.Load(wrapped);
        Near(decoded.Duration,OdysseyLipSync.Interoperability.Mp3Decoder.Load(Path.Combine(fixtures,"mono-cbr.mp3")).Duration,1e-9,"existing SDK unwraps old WAV-labelled MPEG audio");
        string production=Path.Combine(root,"workspace");var model=OdysseyLipSync.Application.ProductionWorkflow.Create(production);
        string audio=Path.Combine(root,"old.wav");File.WriteAllBytes(audio,new PcmAudio(8000,1,new float[2000]).ToWave()); model.AddAudio(new[]{audio},CancellationToken.None);
        var clip=model.Manifest.Clips[0];Check(File.Exists(model.ClipPath(clip,"source.lip")),"same-stem legacy LIP auto association");
        string legacyScript=Path.Combine(root,"legacy-script.txt");File.WriteAllText(legacyScript,"ALEX: Ah.");model.ImportScript(legacyScript,CancellationToken.None);
        var legacyWords=new WordRecognitionResult {Provider="Reviewed legacy transcript",Language="en",Duration=.25};
        legacyWords.Words.Add(new RecognizedWord {Text="Ah",Start=0,End=.25,Confidence=1});model.SaveTranscript(clip,legacyWords);
        model.Generate(clip,CancellationToken.None,delegate(string status){});var project=DialogueProjectSerializer.Load(model.ClipPath(clip,"recording.json"));
        Check(Path.GetFullPath(Path.Combine(OdysseyLipSync.Application.ProductionWorkflow.ResourceDirectory(model.ClipPath(clip,"recording.json")),project.Lines[0].AudioPath))==model.ClipPath(clip,clip.AudioFile),"generated take resolves project-relative Audio reference");
        Check(project.Lines[0].Phonemes==null && project.Lines[0].Animation.Curves.Count==73,"legacy bypasses recognition without fabricated phones");
        Check(File.Exists(model.ClipPath(clip,"curves.csv")) && File.Exists(model.ClipPath(clip,"unreal-audio.wav")),"standard Unreal exports created");
        Check(Directory.GetFiles(production,"*.olwf",SearchOption.AllDirectories).Length==0 && Directory.GetFiles(production,"*.odlg",SearchOption.AllDirectories).Length==0,"no proprietary extensions emitted");
        File.Move(model.ProjectFilePath,Path.Combine(production,"production.olwf"));File.Move(model.ClipPath(clip,"recording.json"),model.ClipPath(clip,"recording.odlg"));
        model=OdysseyLipSync.Application.ProductionWorkflow.Open(Path.Combine(production,"production.olwf"));Check(File.Exists(model.ClipPath(clip,"recording.json")) && File.Exists(model.ClipPath(clip,"recording.odlg")),"old workspaces migrate without deleting sources");
        string relocated=Path.Combine(root,"relocated-workspace");Directory.Move(production,relocated);
        model=OdysseyLipSync.Application.ProductionWorkflow.Open(Path.Combine(relocated,"production.olwf"));
        var loaded=OdysseyLipSync.Application.ProjectLoader.Load(model.ClipPath(clip,"recording.json"),CancellationToken.None);
        Check(loaded.Workflow!=null&&loaded.ClipId==clip.Id&&loaded.Document.Audio!=null,"opening a relocated generated take finds its project and audio");
    }
    private static void AcousticAlignmentAndWorkflow(string directory)
    {
        var phones=new PhonemeResource { Provider="Acoustic fixture", Estimated=false };
        phones.Items.Add(new TimedPhoneme { Symbol="AA", Word="ah", Start=0, End=.25 });
        string json="{\"Format\":\"odyssey.alignment\",\"Version\":1,\"ReviewWords\":[\"ah\"],\"Words\":{\"Format\":\"odyssey.words\",\"Version\":1,\"Provider\":\"Acoustic fixture\",\"Language\":\"en\",\"Duration\":0.25,\"Words\":[{\"Text\":\"ah\",\"Start\":0,\"End\":0.25,\"Confidence\":0}]},\"Phonemes\":"+PerformanceResourceSerializer.WritePhonemes(phones)+"}";
        var aligned=ForcedAlignmentResult.FromJson(json); Check(!aligned.Phonemes.Estimated && aligned.ReviewWords.Count==1,"typed acoustic alignment and review provenance");
        Reject(delegate { ForcedAlignmentResult.FromJson("{}"); },"missing acoustic alignment envelope");
        Reject(delegate { ForcedAlignmentResult.FromJson(json.Replace("\"Version\":1","\"Version\":2")); },"unsupported alignment version");
        aligned.Phonemes.Estimated=true; Reject(aligned.Validate,"estimated phones rejected by acoustic pipeline"); aligned.Phonemes.Estimated=false;
        aligned.Phonemes.Items[0].Symbol="BOGUS"; Reject(aligned.Validate,"unknown aligned phoneme rejected"); aligned.Phonemes.Items[0].Symbol="AA";
        aligned.Phonemes.Items[0].End=.5; Reject(aligned.Validate,"phones beyond recording rejected"); aligned.Phonemes.Items[0].End=.25;
        foreach(int fps in new[]{24,25,30,48,50,60,120})
        {
            var source=FacialAnimationGenerator.Generate(phones,fps,1,null);
            var baked=MetaHumanFaceMap.BakePreview(source,null,CancellationToken.None);
            Check(baked.Curves.Count==74 && baked.Format=="ofac","complete MetaHuman bake "+fps);
            for(int frame=0;frame<=Math.Ceiling(source.Duration*fps);++frame)
            {
                double time=Math.Min(source.Duration,(double)frame/fps);
                foreach(var value in MetaHumanFaceMap.EvaluatePreview(source,time,null,null)) Near(baked.Evaluate(value.Key,time),value.Value,1e-12,"baked/live sample parity");
            }
            Check(baked.Curves.Find(delegate(FacialCurve c){return c.Channel=="CTRL_expressions_eyeBlinkL";}).Keys.Count<=2,"constant rig curves compressed");
        }
        var abstractAnimation=FacialAnimationGenerator.Generate(phones,30,1,null);
        var raw=MetaHumanFaceMap.BakePreview(abstractAnimation,null,CancellationToken.None);
        abstractAnimation.Curves.AddRange(raw.Curves);
        var jaw=abstractAnimation.Curves.Find(delegate(FacialCurve c){return c.Channel=="jawOpen";}); jaw.Manual=true;foreach(var key in jaw.Keys)key.Value=.123;
        Near(MetaHumanFaceMap.EvaluatePreview(abstractAnimation,.1,null,null)["CTRL_expressions_jawOpen"],.123,1e-12,"manual abstract correction supersedes automatic rig bake");
        var rawJaw=raw.Curves.Find(delegate(FacialCurve c){return c.Channel=="CTRL_expressions_jawOpen";});rawJaw.Manual=true;foreach(var key in rawJaw.Keys)key.Value=.456;
        Near(MetaHumanFaceMap.EvaluatePreview(abstractAnimation,.1,null,null)["CTRL_expressions_jawOpen"],.456,1e-12,"manual FDS override remains authoritative");
        Check(PerformanceResourceSerializer.ReadAnimation(PerformanceResourceSerializer.WriteAnimation(raw)).Curves[0].RigBaked,"optional bake provenance roundtrip");
        using(var cancelled=new CancellationTokenSource()) { cancelled.Cancel(); bool caught=false;try{MetaHumanFaceMap.BakePreview(abstractAnimation,null,cancelled.Token);}catch(OperationCanceledException){caught=true;}Check(caught,"bake cancellation"); }
        string installed=OdysseyLipSync.Application.ApplicationPaths.SharedPath("Tools/LipSyncAlignment");
        if(File.Exists(Path.Combine(installed,"python.exe")))
        {
            var provider=new ExternalForcedAlignmentProvider(installed,Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Providers/align_phonemes.py"),Path.Combine(installed,"models"));
            using(var cancellation=new CancellationTokenSource())
            using(var timer=new Timer(delegate(object state){cancellation.Cancel();},null,500,Timeout.Infinite))
            {
                bool caught=false;var clock=System.Diagnostics.Stopwatch.StartNew();
                try{provider.Align(new PcmAudio(8000,1,new float[2000]),"ah","en",cancellation.Token);}catch(OperationCanceledException){caught=true;}
                Check(caught && clock.Elapsed.TotalSeconds<10,"external acoustic process-tree cancellation");
            }
        }
        string root=Path.Combine(directory,"production-"+Guid.NewGuid().ToString("N").Substring(0,8));
        var model=OdysseyLipSync.Application.ProductionWorkflow.Create(root);
        string script=Path.Combine(root,"source.txt"), audio=Path.Combine(root,"source.wav"); File.WriteAllText(script,"ALEX: Ah."); File.WriteAllBytes(audio,new PcmAudio(8000,1,new float[2000]).ToWave());
        model.ImportScript(script,CancellationToken.None); string originalId=DialogueProjectSerializer.Load(model.ScriptPath).Lines[0].Id;
        model.AddAudio(new[]{audio,audio},CancellationToken.None);
        Check(model.Manifest.Clips.Count==2 && model.Manifest.Clips[0].Id!=model.Manifest.Clips[1].Id,"duplicate audio names get independent takes");
        model=OdysseyLipSync.Application.ProductionWorkflow.Open(model.ProjectFilePath);Check(model.Manifest.Clips.Count==2,"queue persistence");
        var clip=model.Manifest.Clips[0]; Reject(delegate{model.ClipPath(clip,"../outside");},"workflow resource traversal");Reject(delegate{model.ClipPath(clip,"..");},"workflow parent path");
        model.SaveTranscript(clip,ForcedAlignmentResult.FromJson(json).Words);Check(model.Stage(clip).StartsWith("Script matched"),"saved transcript resumes matching stage");
        File.WriteAllText(model.ClipPath(clip,"alignment.json"),json);
        model.Generate(clip,CancellationToken.None,delegate(string status){});
        var project=DialogueProjectSerializer.Load(model.ClipPath(clip,"recording.json"));Check(!project.Lines[0].Phonemes.Estimated,"workflow does not substitute estimated phones");
        Check(project.Lines[0].Animation.Curves.Count==75 && File.Exists(model.ClipPath(clip,"animation.json")),"workflow creates editor channels and precomputed MetaHuman resource");
        string saved=File.ReadAllText(model.ClipPath(clip,"recording.json"));model.Generate(clip,CancellationToken.None,delegate(string status){});Check(File.ReadAllText(model.ClipPath(clip,"recording.json"))==saved,"completed/manual results never silently regenerated");
        var authored=project.Lines[0].Animation.Curves.Find(delegate(FacialCurve c){return c.Channel=="upperLipDown";});
        authored.Manual=true;authored.Keys.Clear();authored.Keys.Add(new FacialKey{Time=0,Value=.37});
        DialogueProjectSerializer.Save(project,model.ClipPath(clip,"recording.json"));
        model.Manifest.AnticipationSeconds=.12;model.Save();
        model=OdysseyLipSync.Application.ProductionWorkflow.Open(model.ProjectFilePath);
        Near(model.Manifest.AnticipationSeconds,.12,0,"workspace timing persistence");
        model.Generate(clip,CancellationToken.None,delegate(string status){});
        project=DialogueProjectSerializer.Load(model.ClipPath(clip,"recording.json"));
        Near(project.Lines[0].Animation.AnticipationSeconds,.12,0,"changed preparation regenerates cached animation");
        Near(project.Lines[0].Animation.Evaluate("upperLipDown",.1),.37,1e-9,"timing regeneration preserves authored track");
        Check(Directory.GetFiles(model.ClipPath(clip,"History"),"recording.json",SearchOption.AllDirectories).Length==1,"timing regeneration backs up old project");
        saved=File.ReadAllText(model.ClipPath(clip,"recording.json"));model.Generate(clip,CancellationToken.None,delegate(string status){});
        Check(File.ReadAllText(model.ClipPath(clip,"recording.json"))==saved,"unchanged preparation does not regenerate twice");
        Check(project.FramesPerSecond==60 && project.Lines[0].Animation.FramesPerSecond==60,"workflow generates at default 60 FPS");
        model.Manifest.FramesPerSecond=30;model.Save();model.Generate(clip,CancellationToken.None,delegate(string status){});
        project=DialogueProjectSerializer.Load(model.ClipPath(clip,"recording.json"));
        Check(project.FramesPerSecond==30 && project.Lines[0].Animation.FramesPerSecond==30,"explicit legacy fallback regenerates at 30 FPS");
        Near(project.Lines[0].Animation.Evaluate("upperLipDown",.1),.37,1e-9,"rate regeneration preserves authored curve");
        project.Lines[0].Markers.Add(new TimelineMarker{Time=.1,Name="Contact"});DialogueProjectSerializer.Save(project,model.ClipPath(clip,"recording.json"));
        model.Manifest.GenerationInterpolation=FacialInterpolation.EaseOut;model.Save();model.Generate(clip,CancellationToken.None,delegate(string status){});
        project=DialogueProjectSerializer.Load(model.ClipPath(clip,"recording.json"));Check(project.GenerationInterpolation==FacialInterpolation.EaseOut&&project.Lines[0].Animation.GenerationInterpolation==FacialInterpolation.EaseOut,"Create animation applies changed source interpolation");
        Check(project.Lines[0].Markers.Count==1,"generation retains recording markers");Near(project.Lines[0].Animation.Evaluate("upperLipDown",.1),.37,1e-9,"interpolation regeneration protects manual keys");
        model.Manifest.FramesPerSecond=60;model.Save();
        string oldManifest=File.ReadAllText(model.ProjectFilePath).Replace("\"AnticipationSeconds\":0.12,","");
        File.WriteAllText(Path.Combine(root,"old-production.json"),oldManifest);
        Near(OdysseyLipSync.Application.ProductionWorkflow.Open(Path.Combine(root,"old-production.json")).Manifest.AnticipationSeconds,.08,0,"older workspace defaults to 80ms");
        var corrected=ForcedAlignmentResult.FromJson(json).Words;corrected.Words[0].Start=.02;corrected.Words[0].End=.20;
        string authoredBefore=File.ReadAllText(model.ClipPath(clip,"recording.json"));model.SaveTranscript(clip,corrected);
        Check(!model.AnimationCurrent(clip),"timing edits invalidate generated animation");Check(File.ReadAllText(model.ClipPath(clip,"recording.json"))==authoredBefore,"timing save preserves authored project");
        var correctedAlignment=ForcedAlignmentResult.FromJson(File.ReadAllText(model.ClipPath(clip,"alignment.json")));Near(correctedAlignment.Words.Words[0].Start,.02,1e-9,"aligned start timing persists");Near(correctedAlignment.Words.Words[0].End,.20,1e-9,"aligned end timing persists");
        model.Generate(clip,CancellationToken.None,delegate(string status){});var regenerated=DialogueProjectSerializer.Load(model.ClipPath(clip,"recording.json"));Near(regenerated.Lines[0].Animation.Evaluate("upperLipDown",.1),.37,1e-9,"timing regeneration preserves manual curves");
        Check(regenerated.Lines[0].Phonemes.Items.Exists(delegate(TimedPhoneme phone){return phone.Manual;}),"timing edits reach actual phoneme model");
        string matchesBefore=File.ReadAllText(model.ClipPath(clip,"matches.json"));corrected.Words[0].End=.01;Reject(delegate{model.SaveTranscript(clip,corrected);},"reversed transcript interval rejected");Check(File.ReadAllText(model.ClipPath(clip,"matches.json"))==matchesBefore,"invalid timing does not alter saved transcript");
        Check(DialogueProjectSerializer.Load(model.ScriptPath).Lines[0].Id==originalId,"source screenplay identifiers preserved");
        string animationBefore=File.ReadAllText(model.ClipPath(clip,"recording.json"));
        string alignmentBefore=File.ReadAllText(model.ClipPath(clip,"alignment.json"));
        File.WriteAllText(script,"[id="+originalId+"]\n[speaker] REVISED\n[speech] Ah.");
        model.ImportScript(script,CancellationToken.None);
        var rematched=model.Match(clip,CancellationToken.None);
        Check(rematched.Matches.Count==1 && rematched.Matches[0].Character=="REVISED","replacement script updates existing cached matches");
        Check(!String.IsNullOrEmpty(rematched.ScreenplaySha256),"matches identify their screenplay revision");
        Check(File.ReadAllText(model.ClipPath(clip,"recording.json"))==animationBefore && File.ReadAllText(model.ClipPath(clip,"alignment.json"))==alignmentBefore,"script replacement preserves authored animation and acoustic alignment");
        Check(model.Manifest.Clips.Count==2,"script replacement retains all recordings");
        Check(Directory.GetFiles(Path.Combine(root,"History"),"screenplay.json",SearchOption.AllDirectories).Length==1,"replacement saves previous screenplay");
        string scriptBefore=File.ReadAllText(model.ScriptPath);
        File.WriteAllText(script,""); Reject(delegate{model.ImportScript(script,CancellationToken.None);},"invalid replacement script rejected");
        Check(File.ReadAllText(model.ScriptPath)==scriptBefore,"invalid script leaves current screenplay intact");
        var canceled=new CancellationTokenSource();canceled.Cancel();bool canceledImport=false;
        try{model.ImportScript(script,canceled.Token);}catch(OperationCanceledException){canceledImport=true;}finally{canceled.Dispose();}
        Check(canceledImport && File.ReadAllText(model.ScriptPath)==scriptBefore,"cancelled script replacement preserves screenplay");
        string existingRoot=Path.Combine(directory,"existing-root-"+Guid.NewGuid().ToString("N").Substring(0,8));Directory.CreateDirectory(existingRoot);
        File.WriteAllText(Path.Combine(existingRoot,"script.txt"),"ALEX: Ah.");
        var existing=OdysseyLipSync.Application.ProductionWorkflow.Create(existingRoot);
        Check(File.Exists(existing.ProjectFilePath) && File.ReadAllText(Path.Combine(existingRoot,"script.txt"))=="ALEX: Ah.","workspace uses selected root and preserves source files");
        existing.AddAudio(new[]{audio},CancellationToken.None);
        Reject(delegate{existing.Match(existing.Manifest.Clips[0],CancellationToken.None);},"missing script rejected before acoustic recognition");
        existing.ImportScript(Path.Combine(existingRoot,"script.txt"),CancellationToken.None);
        existing.SaveTranscript(existing.Manifest.Clips[0],aligned.Words);
        Check(existing.Match(existing.Manifest.Clips[0],CancellationToken.None).Matches.Count==1,"audio-first workflow recovers after adding script");
        model.Manifest.Clips[0].AudioFile="../outside.wav";Reject(model.Save,"manifest rejects unsafe audio paths");
        string bad=Path.Combine(root,"bad.olwf");File.WriteAllText(bad,"{}");Reject(delegate{OdysseyLipSync.Application.ProductionWorkflow.Open(bad);},"missing production envelope");
    }
    private static void CharacterSelection(string directory)
    {
        var lines=ScreenplayParser.Parse("VITIATE: Revan.\nGUARD: Wait outside.\nVITIATE: No.\nGUARD: Shall I go?\nVITIATE: Yes.",null);
        var words=new WordRecognitionResult {Provider="Acoustic fixture",Language="en",Duration=6};
        string[] text={"Revan.","Wait","outside.","No.","Shall","I","go?","Yes."};
        double[] start={.1,1,1.3,2,3,3.2,3.4,4.5};
        for(int i=0;i<text.Length;++i) words.Words.Add(new RecognizedWord {Text=text[i],Start=start[i],End=start[i]+.15,Confidence=.9});
        var report=DialogueAudioMatcher.MatchCharacter(lines,words,"VITIATE",CancellationToken.None);
        Check(report.Matches.Count==3,"short replies recovered with other speakers retained as matching context");
        Check(report.Matches[0].Text=="Revan." && report.Matches[1].Text=="No." && report.Matches[2].Text=="Yes.","all three Emperor replies matched");
        foreach(var match in report.Matches) Check(match.Character=="VITIATE","report contains only selected speaker");
        var phones=new PhonemeResource();
        foreach(var word in words.Words) phones.Items.Add(new TimedPhoneme {Symbol="AA",Word=word.Text,Start=word.Start,End=word.End});
        phones.Items.Add(new TimedPhoneme {Symbol="SIL",Start=5,End=6});
        var complete=DialogueAudioMatcher.MatchRecording(lines,words,"VITIATE",CancellationToken.None);
        Check(complete.IncludesAllSpeakers && complete.Matches.Count==5 && complete.Matches[1].Character=="GUARD","recording review retains both screenplay speakers");
        complete=DialogueAudioMatchReport.FromJson(complete.ToJson());
        Check(complete.IncludesAllSpeakers && complete.SelectedCharacter=="VITIATE","complete report round trips animation selection");
        var scoped=DialogueAudioMatcher.CharacterPhonemes(phones,complete);
        var animation=FacialAnimationGenerator.Generate(scoped,60,1,null,.08);
        Near(animation.Duration,FacialAnimationGenerator.Generate(phones,60,1,null,.08).Duration,1e-9,"character filtering retains full recording duration");
        Near(animation.Evaluate("jawOpen",1.1),0,1e-9,"other speaker mouth remains closed");
        Near(animation.Evaluate("jawOpen",3.3),0,1e-9,"later other speaker remains closed");
        Check(animation.Evaluate("jawOpen",2.1)>0 && animation.Evaluate("jawOpen",4.6)>0,"selected short replies animate");
        Check(phones.Items[1].Symbol=="AA" && scoped.Items[1].Symbol=="SIL","original alignment remains unmodified");
        Reject(delegate{DialogueAudioMatcher.MatchCharacter(lines,words,"",CancellationToken.None);},"missing character rejected");
        Reject(delegate{DialogueAudioMatcher.MatchCharacter(lines,words,"UNKNOWN",CancellationToken.None);},"unknown character rejected");
        var root=Path.Combine(directory,"character-"+Guid.NewGuid().ToString("N").Substring(0,8));
        var model=OdysseyLipSync.Application.ProductionWorkflow.Create(root);
        string script=Path.Combine(root,"script.txt");File.WriteAllText(script,"[speaker] VITIATE\n[lipsync] VITIATE | Eyes | Down\n[speech] Revan.\nGUARD: Wait outside.\nVITIATE: No.\nGUARD: Shall I go?\nVITIATE: Yes.");
        model.ImportScript(script,CancellationToken.None);
        Check(String.IsNullOrEmpty(model.Manifest.Character) && model.Characters().Length==2,"multiple speakers require an explicit selection");
        Reject(model.RequireCharacter,"guided processing cannot proceed without character");
        model.SelectCharacter("vitiate");
        model=OdysseyLipSync.Application.ProductionWorkflow.Open(model.ProjectFilePath);
        Check(model.Manifest.Character=="VITIATE","speaker selection persists canonically");
        string audio=Path.Combine(root,"audio.wav");File.WriteAllBytes(audio,new PcmAudio(8000,1,new float[48000]).ToWave());model.AddAudio(new[]{audio},CancellationToken.None);
        var clip=model.Manifest.Clips[0];model.SaveTranscript(clip,words);
        Check(model.Match(clip,CancellationToken.None).Matches.Count==5,"all speakers retained in selected character cache");
        string cachedPath=model.ClipPath(clip,"matches.json");
        var oldCache=model.Match(clip,CancellationToken.None);oldCache.IncludesAllSpeakers=false;oldCache.Matches.RemoveAll(delegate(DialogueAudioMatch match){return match.Character!="VITIATE";});File.WriteAllText(cachedPath,oldCache.ToJson());
        Check(model.Match(clip,CancellationToken.None).Matches.Count==5,"old selected-only cache upgrades using existing transcript");
        var alignment=new ForcedAlignmentResult{Words=words,Phonemes=phones};
        File.WriteAllText(model.ClipPath(clip,"alignment.json"),new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(alignment));
        model.Generate(clip,CancellationToken.None,delegate(string message){});
        var generated=DialogueProjectSerializer.Load(model.ClipPath(clip,"recording.json"));
        Near(generated.Lines[0].Animation.Evaluate("jawOpen",1.1),0,1e-9,"complete report generation excludes guard speech");
        Check(generated.Lines[0].Animation.Evaluate("jawOpen",2.1)>0,"complete report generation animates selected speech");
        Check(model.Match(clip,CancellationToken.None).Matches.Count==5,"forced alignment preserves all matched speakers");
        Check(generated.Lines[0].Animation.Curves.Exists(delegate(FacialCurve c){return c.Channel=="ODYSSEY_direction_Eyes_eyeLookUpL";}),"production generation applies screenplay directions before native baking");
        File.WriteAllText(cachedPath,File.ReadAllText(cachedPath).Replace("User-reviewed transcript / Acoustic fixture","faster-whisper 1.2.1 / small.en / CPU int8"));
        var reviewed=model.Match(clip,CancellationToken.None);
        Check(reviewed.Recognition.Provider.StartsWith("User-reviewed transcript") && reviewed.Recognition.Words.Count==8,"legacy manually reviewed words are retained without rerunning recognition");
        model.SelectCharacter("GUARD");
        var changed=model.Match(clip,CancellationToken.None);
        Check(changed.Matches.Count==5 && changed.SelectedCharacter=="GUARD","switching character rematches cached acoustic words");
        Check(!model.AnimationCurrent(clip),"old character animation cannot be reused");
        model.Generate(clip,CancellationToken.None,delegate(string message){});
        generated=DialogueProjectSerializer.Load(model.ClipPath(clip,"recording.json"));
        Near(generated.Lines[0].Animation.Evaluate("jawOpen",2.1),0,1e-9,"switching speaker excludes previous character speech");
        Check(generated.Lines[0].Animation.Evaluate("jawOpen",1.1)>0,"switching speaker animates guard speech");
        File.WriteAllText(script,"OTHER: Revan.\nOTHER TWO: No.");model.ImportScript(script,CancellationToken.None);
        Check(String.IsNullOrEmpty(model.Manifest.Character),"removed character clears selection on replacement script");
        Reject(model.RequireCharacter,"removed speaker requires reselection");
    }
    private static void WriterDirections()
    {
        var lines=ScreenplayParser.Parse("## SCENE 005\n[stage] Quiet. Deep. Entirely without urgency.\n[speaker] VITIATE\n[lipsync] VITIATE | Controlled anger | STARES at SITH LORD; restrained jaw.\n[speech] Revan.\n[speaker] SITH LORD\n[speech] Shall I order his destruction?",null);
        Check(lines.Count==2&&lines[0].Text=="Revan.","LipSync Directions never become spoken or matched words");
        Check(lines[0].Direction.Contains("restrained jaw")&&lines[0].StageDirections.Contains("without urgency"),"writer brief and stage context survive together");
        Check(lines[1].Direction=="","writer direction does not leak to another character");
        var restored=ScreenplayParser.Parse(ScreenplayParser.ToTaggedText(lines),lines);
        Check(restored[0].Direction==lines[0].Direction&&restored[0].Id==lines[0].Id,"writer brief retains stable dialogue identity through save and reimport");
        var plain=ScreenplayParser.Parse("VITIATE\nLipSync Directions: VITIATE | Calm | LOOKS forward; small jaw movement.\nRevan.\nSITH LORD\nMy Emperor.",null);
        Check(plain.Count==2&&plain[0].Direction.Contains("small jaw")&&plain[1].Direction=="","writer-friendly label scopes to current speaker cue");
        var branched=ScreenplayParser.Parse("[speaker] VITIATE\n[lipsync] VITIATE | Calm | STARES at SITH LORD.\n[speech] Revan.\n[branch-choice] DARK SIDE\n[speech] No.",null);
        Check(branched[1].Direction=="","writer direction clears at a branch choice");
        Reject(delegate{ScreenplayParser.Parse("[lipsync] Quiet.\nVITIATE: Revan.",null);},"direction before speaker rejected clearly");
        Reject(delegate{ScreenplayParser.Parse("VITIATE\nLipSync Directions:\nRevan.",null);},"empty writer direction rejected");
        Reject(delegate{ScreenplayParser.Parse("[speaker] VITIATE\n[lipsync] SITH LORD | Anger | STARES forward\n[speech] Revan.",null);},"writer direction cannot silently target another character");
        Reject(delegate{ScreenplayParser.Parse("[speaker] VITIATE\n[lipsync] VITIATE | Anger\n[speech] Revan.",null);},"writer direction requires character type and action");
        var custom=ScreenplayParser.Parse("[speaker] VITIATE\n[lipsync] vitiate | Disgruntled squint | LOOKS left at [PERSON: SITH LORD]\n[speech] No.",null);
        Check(custom[0].Direction.Contains("VITIATE | Disgruntled squint | LOOKS left")&&custom[0].Text=="No.","custom expression types and target brackets retained outside speech");
    }
    private static void BasicDirectionAnimation()
    {
        var lines=ScreenplayParser.Parse("[speaker] VITIATE\n[lipsync] Vitiate | Looks | Down | 2s | Looks | Neutral | Snaps | Right | STARES | Angry\n[speech] Revan.\n[speaker] SITH LORD\n[lipsync] SITH LORD | Looks | Left\n[speech] My Emperor.",null);
        var report=new DialogueAudioMatchReport{SelectedCharacter="VITIATE",IncludesAllSpeakers=true};
        report.Matches.Add(new DialogueAudioMatch{DialogueId=lines[0].Id,Character="VITIATE",Text="Revan.",Start=.2,End=5.5});
        report.Matches.Add(new DialogueAudioMatch{DialogueId=lines[1].Id,Character="SITH LORD",Text="My Emperor.",Start=5.6,End=6.5});
        var animation=new FacialAnimation{Duration=7,FramesPerSecond=60};
        var warnings=LipSyncDirectionAuthoring.Apply(animation,lines,report,CancellationToken.None);
        Check(warnings.Count==0,"basic gaze sequence compiles without unresolved directions");
        var rig=MetaHumanFaceMap.CreatePreviewProfile();
        var down=MetaHumanFaceMap.EvaluatePreview(animation,1,null,rig);
        Near(down["CTRL_expressions_eyeLookDownL"],.2,1e-9,"explicit down gaze held for two seconds");
        Near(down["CTRL_expressions_eyeLookDownR"],down["CTRL_expressions_eyeLookDownL"],1e-9,"directed eyes stay linked");
        string partitionBefore=PerformanceResourceSerializer.WriteAnimation(animation);
        var graphLayers=MetaHumanFaceMap.EvaluateGraphLayers(animation,1,null,rig,null);
        Near(graphLayers["Directions"]["CTRL_expressions_eyeLookDownL"],.2,1e-9,"graph receives separate generated gaze");
        double speechGaze;graphLayers["Speech"].TryGetValue("CTRL_expressions_eyeLookDownL",out speechGaze);
        Near(speechGaze,0,1e-9,"graph speech source excludes generated gaze");
        Check(PerformanceResourceSerializer.WriteAnimation(animation)==partitionBefore,"graph partition does not modify recording");
        var liveOverride=new Dictionary<string,double>{{"ODYSSEY_layer_Eyes_eyeLookDownL",.6}};
        var liveLayers=MetaHumanFaceMap.EvaluateGraphLayers(animation,1,null,rig,liveOverride);
        Near(liveLayers["Speech"]["CTRL_expressions_eyeLookDownL"],.6,1e-9,"live slider remains in manual source");
        double duplicate;liveLayers["Directions"].TryGetValue("CTRL_expressions_eyeLookDownL",out duplicate);
        Near(duplicate,0,1e-9,"live override does not double apply generated direction");
        var right=MetaHumanFaceMap.EvaluatePreview(animation,4,null,rig);
        Near(right["CTRL_expressions_eyeLookRightL"],.25,1e-9,"snap reaches right gaze after neutral transition");
        Check(right["CTRL_expressions_browDownL"]>0&&right["CTRL_expressions_eyeSquintInnerL"]>0,"angry stare creates a restrained face pose");
        var rest=MetaHumanFaceMap.EvaluatePreview(animation,6,null,rig);Near(rest["CTRL_expressions_eyeLookRightL"],0,1e-9,"directed acting ends before the other speaker");
        Check(!animation.Curves.Exists(delegate(FacialCurve c){return c.Manual;}),"generated direction curves remain regeneratable");
        string before=PerformanceResourceSerializer.WriteAnimation(animation);LipSyncDirectionAuthoring.Apply(animation,lines,report,CancellationToken.None);
        Check(PerformanceResourceSerializer.WriteAnimation(animation)==before,"direction regeneration is idempotent");
        var protectedCurve=animation.Curves.Find(delegate(FacialCurve c){return c.Channel=="ODYSSEY_layer_Eyes_eyeLookRightL";});protectedCurve.Manual=true;
        string protectedBefore=new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(protectedCurve);
        warnings=LipSyncDirectionAuthoring.Apply(animation,lines,report,CancellationToken.None);
        Check(warnings.Exists(delegate(string w){return w.Contains("manual or locked");})&&new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(protectedCurve)==protectedBefore,"directed regeneration preserves authored controls");
        lines[0].Direction="";LipSyncDirectionAuthoring.Apply(animation,lines,report,CancellationToken.None);
        Check(animation.Curves.Exists(delegate(FacialCurve c){return c==protectedCurve;})&&!animation.Curves.Exists(delegate(FacialCurve c){return c.Channel=="ODYSSEY_layer_Eyes_eyeLookUpR";}),"removing directions clears generated controls while retaining edited tracks");
        var eyesOnly=new FacialAnimation{Duration=7,FramesPerSecond=60};lines[0].Direction="LipSync Directions: VITIATE | Eyes | Left | 1s | Face | Happy";
        LipSyncDirectionAuthoring.Apply(eyesOnly,lines,report,CancellationToken.None);
        Check(!eyesOnly.Curves.Exists(delegate(FacialCurve c){return c.Channel.Contains("HeadDirection");}),"Eyes directions leave head movement independent");
        lines[0].Direction="LipSync Directions: VITIATE | Face | Angry | 1s | Face | Neutral";
        var face=new FacialAnimation{Duration=7,FramesPerSecond=60};LipSyncDirectionAuthoring.Apply(face,lines,report,CancellationToken.None);
        Near(MetaHumanFaceMap.EvaluatePreview(face,3,null,rig)["CTRL_expressions_browDownL"],0,1e-9,"Face Neutral clears the pose without adding gaze");
        lines[0].Direction="LipSync Directions: VITIATE | Anger | STARES at [PERSON: SITH LORD]";
        warnings=LipSyncDirectionAuthoring.Apply(new FacialAnimation{Duration=7,FramesPerSecond=60},lines,report,CancellationToken.None);
        Check(warnings.Count==1&&warnings[0].Contains("target resolution"),"unresolved named targets reported instead of guessed");
        lines[0].Direction="LipSync Directions: VITIATE | Eyes | Down | 60s";
        warnings=LipSyncDirectionAuthoring.Apply(new FacialAnimation{Duration=7,FramesPerSecond=60},lines,report,CancellationToken.None);
        Check(warnings.Exists(delegate(string w){return w.Contains("clipped");}),"long holds are clipped and reported at the speaking boundary");
        lines[0].Direction="LipSync Directions: VITIATE | Eyes | Down | 99s";
        Reject(delegate{LipSyncDirectionAuthoring.Apply(new FacialAnimation{Duration=7,FramesPerSecond=60},lines,report,CancellationToken.None);},"excessive duration rejected");
    }
    private static void DirectionTiming(string directory)
    {
        var lines=ScreenplayParser.Parse("[speaker] VITIATE\n[lipsync] VITIATE | HEAD DIRECTION LOOK LEFT 30% | EYES EYE LOOK BOTH LEFT 20% | A=0.600 B=1.200 C=0.800\n[speech] A deliberate turn.",null);
        var report=new DialogueAudioMatchReport{SelectedCharacter="VITIATE",IncludesAllSpeakers=true};report.Matches.Add(new DialogueAudioMatch{DialogueId=lines[0].Id,Character="VITIATE",Text=lines[0].Text,Start=1,End=7});
        report.Matches.Add(new DialogueAudioMatch{DialogueId="other",Character="SITH LORD",Text="Next line",Start=7,End=8});
        var animation=new FacialAnimation{Duration=8,FramesPerSecond=60};var warnings=LipSyncDirectionAuthoring.Apply(animation,lines,report,CancellationToken.None);
        Check(warnings.Count==0,"seconds-based A/B/C parsed from screenplay");
        Check(animation.DirectionCues.Count==1,"generated pose retains a structured direction cue");
        var cueRoundTrip=PerformanceResourceSerializer.ReadAnimation(PerformanceResourceSerializer.WriteAnimation(animation));
        Near(cueRoundTrip.DirectionCues[0].Transition,.6,1e-12,"cue transition survives recording serialization");
        Near(cueRoundTrip.DirectionCues[0].Hold,1.2,1e-12,"cue hold survives recording serialization");
        Near(cueRoundTrip.DirectionCues[0].Release,.8,1e-12,"cue release survives recording serialization");
        var cuePacket=MetaHumanFaceMap.CurrentDirectionCue(animation,1.3,null);
        Check(cuePacket!=null&&(string)cuePacket["Character"]=="VITIATE","cue carries screenplay character");
        Near(((Dictionary<string,double>)cuePacket["Pose"])["ODYSSEY_head_HeadDirection_Lookleft"],.3,1e-9,"cue exposes target head turn before envelope sampling");
        Check(MetaHumanFaceMap.CurrentDirectionCue(animation,.5,null)==null,"future cue not applied early");
        string head="ODYSSEY_layer_HeadDirection_Lookleft";
        Near(animation.Evaluate(head,1),0,1e-9,"A starts at line time");Near(animation.Evaluate(head,1.3),.15,1e-9,"A half-duration uses smooth easing");Near(animation.Evaluate(head,1.6),.3,1e-9,"A reaches requested strength at exact duration");Near(animation.Evaluate(head,2.79),.3,1e-9,"B holds full strength");Near(animation.Evaluate(head,3.2),.15,1e-9,"C smoothly returns over its own duration");Near(animation.Evaluate(head,3.6),0,1e-9,"C ends at neutral instead of holding until line end");Near(animation.Evaluate(head,6),0,1e-9,"timed pose remains neutral afterward");
        for(int i=0;i<=160;++i){double t=i/20.0;Near(animation.Evaluate("ODYSSEY_layer_Eyes_eyeLookLeftL",t),animation.Evaluate("ODYSSEY_layer_Eyes_eyeLookLeftR",t),1e-9,"both-eye A/B/C timing stays synchronized");}
        string baseline=PerformanceResourceSerializer.WriteAnimation(animation);LipSyncDirectionAuthoring.Apply(animation,lines,report,CancellationToken.None);Check(baseline==PerformanceResourceSerializer.WriteAnimation(animation),"timed direction regeneration deterministic");
        var rig=MetaHumanFaceMap.CreatePreviewProfile();var baked=MetaHumanFaceMap.BakePreview(animation,rig,CancellationToken.None);Near(baked.Evaluate("CTRL_expressions_eyeLookLeftL",3.2),.1,1e-6,"A/B/C release reaches native export");
        report.Matches[0].End=2;report.Matches[1].Start=3;warnings=LipSyncDirectionAuthoring.Apply(animation,lines,report,CancellationToken.None);Check(warnings.Count==1&&warnings[0].Contains("hold shortened"),"short line trims B with a warning");Near(animation.Evaluate(head,1.3),.15,1e-9,"clipping does not accelerate A");Near(animation.Evaluate(head,2.6),.15,1e-9,"clipping preserves full C duration");Near(animation.Evaluate(head,3),0,1e-9,"shortened hold releases by speaker boundary");
        report.Matches[0].End=1.4;report.Matches[1].Start=1.5;warnings=LipSyncDirectionAuthoring.Apply(animation,lines,report,CancellationToken.None);Check(warnings.Exists(delegate(string w){return w.Contains("skipped rather than accelerated");}),"impossible A+C reported rather than snapped");Near(animation.Evaluate(head,1.4),0,1e-9,"impossible timed pose not emitted");report.Matches[0].End=7;report.Matches[1].Start=7;
        string valid=lines[0].Direction;
        foreach(string bad in new[]{"A=600 B=1200 C=800","A=0 B=1 C=.5","A=-1 B=1 C=1","A=0.0001 B=1 C=1","A=0.6 B=1","A=NaN B=1 C=1","B=1 A=1 C=1"}){lines[0].Direction="LipSync Directions: VITIATE | HEAD DIRECTION LOOK LEFT 30% | "+bad;string before=PerformanceResourceSerializer.WriteAnimation(animation);Reject(delegate{LipSyncDirectionAuthoring.Apply(animation,lines,report,CancellationToken.None);},"invalid seconds timing rejected: "+bad);Check(before==PerformanceResourceSerializer.WriteAnimation(animation),"bad timing leaves original animation untouched");}
        lines[0].Direction="LipSync Directions: VITIATE | A=0.600 B=1.200 C=0.800 | HEAD DIRECTION LOOK LEFT 30%";Reject(delegate{LipSyncDirectionAuthoring.Apply(animation,lines,report,CancellationToken.None);},"orphan timing is rejected");
        lines[0].Direction=valid+" | HEAD DIRECTION LOOK RIGHT 20% | A=0.500 B=0.000 C=0.500";LipSyncDirectionAuthoring.Apply(animation,lines,report,CancellationToken.None);Near(animation.Evaluate("ODYSSEY_layer_HeadDirection_Lookright",4.1),.2,1e-9,"next timed pose starts after previous release, zero hold allowed");Near(animation.Evaluate("ODYSSEY_layer_HeadDirection_Lookright",4.6),0,1e-9,"second pose releases to neutral");
        lines[0].Direction=valid;
        var settings=new DirectionTimingSettings{Enabled=true,Transition=1,Hold=.5,Release=1};animation.Curves.AddRange(LipSyncDirectionAuthoring.TimingCurves(settings));LipSyncDirectionAuthoring.Apply(animation,lines,report,CancellationToken.None);Near(animation.Evaluate(head,1.5),.15,1e-9,"recording timing overrides screenplay A");Near(animation.Evaluate(head,3),.15,1e-9,"recording timing overrides screenplay C");
        var reloaded=PerformanceResourceSerializer.ReadAnimation(PerformanceResourceSerializer.WriteAnimation(animation));var timing=LipSyncDirectionAuthoring.ReadTiming(reloaded);Check(timing.Enabled&&timing.Transition==1&&timing.Hold==.5&&timing.Release==1,"timing settings survive serialization");
        var generated=FacialAnimationGenerator.Generate(new PhonemeResource(),60,1,animation,.08,FacialInterpolation.SmoothStep);Check(LipSyncDirectionAuthoring.ReadTiming(generated).Enabled,"timing override survives speech regeneration");
        using(var session=new OdysseyLipSync.Application.DocumentSession()){
            session.AddLine();session.SelectedLine.Animation=animation;animation.DialogueId=session.SelectedLine.Id;
            using(var setup=new OdysseyLipSync.Controls.FacialSetupControl(session)){
                var enabled=(System.Windows.Forms.CheckBox)Field(setup,"directionOverride_");var numbers=(System.Windows.Forms.NumericUpDown[])Field(setup,"directionTimes_");Check(enabled.Checked&&numbers[0].Value==1&&numbers[0].DecimalPlaces==3,"Direction Control loads seconds to three decimals");
                numbers[0].Value=.75m;Near(LipSyncDirectionAuthoring.ReadTiming(animation).Transition,.75,1e-9,"Direction Control edits recording metadata");session.Undo();Near(numbers[0].Value==1?1:0,1,0,"timing undo refreshes fields");session.Redo();Near(LipSyncDirectionAuthoring.ReadTiming(animation).Transition,.75,1e-9,"timing redo");
                string command=null;setup.Command+=delegate(string value){command=value;};typeof(System.Windows.Forms.Button).GetMethod("OnClick",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).Invoke(Field(setup,"directionApply_"),new object[]{EventArgs.Empty});Check(command=="workflow:directions","Apply requests direction-only regeneration");
                enabled.Checked=false;Check(!LipSyncDirectionAuthoring.ReadTiming(animation).Enabled&&!numbers[0].Enabled,"switch restores per-cue screenplay timing");
                using(var host=new System.Windows.Forms.Form()){host.ShowInTaskbar=false;host.StartPosition=System.Windows.Forms.FormStartPosition.Manual;host.Location=new System.Drawing.Point(-30000,-30000);host.ClientSize=new System.Drawing.Size(370,800);host.Controls.Add(setup);host.Show();System.Windows.Forms.Application.DoEvents();var group=numbers[0].Parent.Parent.Parent;using(var picture=new System.Drawing.Bitmap(group.Width,group.Height)){group.DrawToBitmap(picture,group.ClientRectangle);picture.Save(Path.Combine(directory,"direction-control.png"));}host.Controls.Remove(setup);}

            }
            session.Save(Path.Combine(directory,"direction-timing.json"));using(var restored=new OdysseyLipSync.Application.DocumentSession()){restored.Open(Path.Combine(directory,"direction-timing.json"));restored.SelectLine(0);Near(LipSyncDirectionAuthoring.ReadTiming(restored.Animation).Transition,.75,1e-9,"timing values retained while override disabled");}
        }
    }
    private static void NamedDirectionControls()
    {
        var lines=ScreenplayParser.Parse("[speaker] VITIATE\n[lipsync] Vitiate | HEAD DIRECTION LOOK LEFT 30% HEAD DIRECTION LOOK UP 20% | 2s | HEAD DIRECTION LOOK LEFT 0% | HEAD DIRECTION LOOK UP 0%\n[speech] Revan.",null);
        var report=new DialogueAudioMatchReport{SelectedCharacter="VITIATE",IncludesAllSpeakers=true};report.Matches.Add(new DialogueAudioMatch{DialogueId=lines[0].Id,Character="VITIATE",Text="Revan.",Start=.2,End=5});
        var animation=new FacialAnimation{Duration=6,FramesPerSecond=60};var warnings=LipSyncDirectionAuthoring.Apply(animation,lines,report,CancellationToken.None);
        Check(warnings.Count==0,"named compound facial control instructions resolve without warnings");
        Near(animation.Evaluate("ODYSSEY_layer_HeadDirection_Lookleft",1),.3,1e-9,"30 percent left means endpoint strength, not centered slider position");
        Near(animation.Evaluate("ODYSSEY_layer_HeadDirection_Lookup",1),.2,1e-9,"up and left controls combine in the same pose");
        Near(animation.Evaluate("ODYSSEY_layer_HeadDirection_Lookleft",.29)/.3,animation.Evaluate("ODYSSEY_layer_HeadDirection_Lookup",.29)/.2,1e-9,"compound controls share the same transition timing");
        Near(animation.Evaluate("ODYSSEY_layer_HeadDirection_Lookleft",3.2),0,1e-9,"explicit zero releases directional strength after the hold");
        Check(!animation.Curves.Exists(delegate(FacialCurve c){return c.Channel.Contains("Eyes_");}),"explicit head control leaves eye axes independent");
        lines[0].Direction="LipSync Directions: VITIATE | NECK POSITION LEFT 10% | FACE ANGRY 20% | EYES EYE LOOK RIGHT LEFT 15% | EYES EYE LOOK RIGHT RIGHT 15%";
        var combined=new FacialAnimation{Duration=6,FramesPerSecond=60};warnings=LipSyncDirectionAuthoring.Apply(combined,lines,report,CancellationToken.None);
        Check(warnings.Count==0,"neck rename, face pose and both eye control names resolve from installed vocabulary");
        Near(combined.Evaluate("ODYSSEY_layer_HeadPosition_Left",1),.1,1e-9,"neck position uses existing compatible channel");
        Near(combined.Evaluate("ODYSSEY_layer_Angry",1),.2,1e-9,"named face pose respects explicit strength");
        Near(combined.Evaluate("ODYSSEY_layer_Eyes_eyeLookRightL",1),combined.Evaluate("ODYSSEY_layer_Eyes_eyeLookRightR",1),1e-9,"explicit paired eye strengths match");
        foreach(string direction in new[]{"Left","Right","Up","Down"})
        {
            var pairedLines=ScreenplayParser.Parse("[speaker] VITIATE\n[lipsync] Vitiate | eyes eye look both "+direction+" 15% | 1s | EYES EYE LOOK BOTH "+direction+" 0%\n[speech] Revan.",null);
            pairedLines[0].Id=lines[0].Id;
            var paired=new FacialAnimation{Duration=6,FramesPerSecond=60};warnings=LipSyncDirectionAuthoring.Apply(paired,pairedLines,report,CancellationToken.None);
            Check(warnings.Count==0,"both-eye direction imports and resolves: "+direction);
            string channel="ODYSSEY_layer_Eyes_eyeLook"+direction;
            Near(paired.Evaluate(channel+"L",1),.15,1e-9,"both-eye endpoint strength: "+direction);
            foreach(double time in new[]{.2,.24,.29,.38,1.0,1.42,1.56,3.0,5.0})
                Near(paired.Evaluate(channel+"L",time),paired.Evaluate(channel+"R",time),1e-9,"both eyes share transition and release: "+direction);
            Near(paired.Evaluate(channel+"L",3),0,1e-9,"both-eye zero releases axis: "+direction);
            Check(!paired.Curves.Exists(delegate(FacialCurve c){return c.Channel.Contains("HeadDirection_");}),"both-eye command leaves head independent");
        }
        lines[0].Direction="LipSync Directions: VITIATE | EYES EYE LOOK BOTH LEFT 15% EYES EYE LOOK BOTH UP 10%";
        var diagonal=new FacialAnimation{Duration=6,FramesPerSecond=60};warnings=LipSyncDirectionAuthoring.Apply(diagonal,lines,report,CancellationToken.None);
        Check(warnings.Count==0,"both-eye horizontal and vertical controls combine");
        foreach(string side in new[]{"L","R"})
        {
            Near(diagonal.Evaluate("ODYSSEY_layer_Eyes_eyeLookLeft"+side,1),.15,1e-9,"diagonal both-eye left strength");
            Near(diagonal.Evaluate("ODYSSEY_layer_Eyes_eyeLookUp"+side,1),.10,1e-9,"diagonal both-eye up strength");
        }
        foreach(string conflict in new[]{"EYES EYE LOOK BOTH RIGHT 20%","EYES EYE LOOK RIGHT LEFT 20%","EYES EYE LOOK LEFT RIGHT 15%"})
        {
            lines[0].Direction="LipSync Directions: VITIATE | EYES EYE LOOK BOTH LEFT 15% | "+conflict;
            Reject(delegate{LipSyncDirectionAuthoring.Apply(new FacialAnimation{Duration=6,FramesPerSecond=60},lines,report,CancellationToken.None);},"both-eye overlap rejected: "+conflict);
        }
        lines[0].Direction="LipSync Directions: VITIATE | EYES EYE LOOK BOTH LEFT/RIGHT 15%";
        var ambiguous=new FacialAnimation{Duration=6,FramesPerSecond=60};warnings=LipSyncDirectionAuthoring.Apply(ambiguous,lines,report,CancellationToken.None);
        Check(warnings.Count==1&&ambiguous.Curves.Count==0,"literal left/right requires choosing a direction");
        lines[0].Direction="LipSync Directions: VITIATE | HEAD DIRECTION LOOK LEFT 101%";
        Reject(delegate{LipSyncDirectionAuthoring.Apply(new FacialAnimation{Duration=6,FramesPerSecond=60},lines,report,CancellationToken.None);},"out of range facial strength rejected");
        lines[0].Direction="LipSync Directions: VITIATE | HEAD DIRECTION LOOK LEFT 30% | HEAD DIRECTION LOOK RIGHT 20%";
        Reject(delegate{LipSyncDirectionAuthoring.Apply(new FacialAnimation{Duration=6,FramesPerSecond=60},lines,report,CancellationToken.None);},"conflicting endpoints in one pose rejected");
        lines[0].Direction="LipSync Directions: VITIATE | INVENTED CONTROL 20%";
        var empty=new FacialAnimation{Duration=6,FramesPerSecond=60};warnings=LipSyncDirectionAuthoring.Apply(empty,lines,report,CancellationToken.None);
        Check(warnings.Count==1&&empty.Curves.Count==0,"unknown controls reported without inventing animation");
        var shortForm=ScreenplayParser.Parse("[speaker] VITIATE\n[lipsync] VITIATE | HEAD DIRECTION LOOK LEFT 30%\n[speech] Revan.",null);
        Check(shortForm.Count==1&&shortForm[0].Text=="Revan.","single named control imports without a redundant emotion field");
    }
    private static void ScreenplayEdits()
    {
        string source="# Chapter\r\n[stage] Preserve this note.\r\n[speaker] ALEX\r\n[lipsync] ALEX | HEAD DIRECTION LOOK UP 20%\r\n[speech] Same words.\r\n\r\n[branch] Alternate\r\n[speaker] ALEX\r\n[lipsync] ALEX | HEAD DIRECTION LOOK UP 20%\r\n[speech] Same words.\r\n";
        var project=new DialogueProject{Screenplay=source};project.Lines=ScreenplayParser.Parse(source,null);string first=project.Lines[0].Id,second=project.Lines[1].Id;
        var changed=ScreenplayParser.Edit(project,second,"Corrected words.",-1,null);
        Check(changed.Screenplay==source.Substring(0,source.LastIndexOf("Same words."))+source.Substring(source.LastIndexOf("Same words.")).Replace("Same words.","Corrected words."),"only the identified duplicate dialogue span changes, preserving CRLF and notes");
        Check(changed.Lines[0].Id==first&&changed.Lines[1].Id==second&&project.Screenplay==source,"edits preserve identities and do not mutate the source project");
        changed=ScreenplayParser.Edit(changed,second,null,0,"ALEX | HEAD DIRECTION LOOK DOWN 35%");
        Check(changed.Lines[0].Direction.Contains("UP 20%")&&changed.Lines[1].Direction.Contains("DOWN 35%"),"identical cues in separate branches edit independently");
        Check(changed.Screenplay.StartsWith(source.Substring(0,source.IndexOf("[branch]"))),"all source before the edited branch remains identical");
        Reject(delegate{ScreenplayParser.Edit(project,second,null,0,"OTHER | HEAD DIRECTION LOOK UP 20%");},"cue cannot change speaker");
        Reject(delegate{ScreenplayParser.Edit(project,second,"new\nOTHER: text",-1,null);},"dialogue edits cannot inject screenplay structure");
        var prefix=new DialogueProject{Screenplay="[speaker] ALEX\n[speech] speech\n\nBOB: BOB\n"};prefix.Lines=ScreenplayParser.Parse(prefix.Screenplay,null);
        var prefixEdit=ScreenplayParser.Edit(prefix,prefix.Lines[0].Id,"dialogue",-1,null);prefixEdit=ScreenplayParser.Edit(prefixEdit,prefix.Lines[1].Id,"Changed.",-1,null);Check(prefixEdit.Screenplay=="[speaker] ALEX\n[speech] dialogue\n\nBOB: Changed.\n","source mapping excludes matching words in structural prefixes");
        var spacing=new DialogueProject{Screenplay="ALEX\nLipSync Directions:   ALEX | HEAD DIRECTION LOOK UP 20%  \nSpoken words.\n"};spacing.Lines=ScreenplayParser.Parse(spacing.Screenplay,null);
        var spaced=ScreenplayParser.Edit(spacing,spacing.Lines[0].Id,null,0,"ALEX | HEAD DIRECTION LOOK UP 30%");Check(spaced.Screenplay==spacing.Screenplay.Replace("UP 20%","UP 30%"),"cue editing preserves label spacing and trailing whitespace");
        var canonical=new DialogueProject{Screenplay=ScreenplayParser.ToTaggedText(changed.Lines),Lines=changed.Lines};
        var canonicalEdit=ScreenplayParser.Edit(canonical,second,null,0,"ALEX | HEAD DIRECTION LOOK UP 10%");Check(canonicalEdit.Lines[1].Direction.Contains("UP 10%"),"canonical delivery tags retain editable cue source ranges");
        var multi=new DialogueProject{Screenplay="ALEX\nHello [quietly] there,\nmy friend.\n\nBOB: Leave this alone.\n"};multi.Lines=ScreenplayParser.Parse(multi.Screenplay,null);
        var multiEdit=ScreenplayParser.Edit(multi,multi.Lines[0].Id,"Good evening.",-1,null);Check(multiEdit.Lines[0].Text=="Good evening."&&multiEdit.Lines[0].Direction==multi.Lines[0].Direction&&multiEdit.Screenplay.EndsWith("BOB: Leave this alone.\n"),"multiline edit preserves inline directions and unrelated paragraphs");
    }
    private static void DetectedDirectionsTab(string directory)
    {
        string root=Path.Combine(directory,"detected-directions-"+Guid.NewGuid().ToString("N").Substring(0,8));
        var model=OdysseyLipSync.Application.ProductionWorkflow.Create(root);
        string audio=Path.Combine(root,"source.wav");File.WriteAllBytes(audio,new PcmAudio(8000,1,new float[80000]).ToWave());
        model.AddAudio(new[]{audio,audio},CancellationToken.None);model.Manifest.Character="VITIATE";model.Save();
        var script=new DialogueProject();
        script.Screenplay="VITIATE\n[lipsync] VITIATE | EYES EYE LOOK BOTH LEFT 15%\nYou have returned.\n\nSITH LORD\n[lipsync] SITH LORD | HEAD DIRECTION LOOK UP 20%\nYes, my Emperor.\n\nVITIATE\n(quietly)\nThen speak.\n";
        script.Lines=ScreenplayParser.Parse(script.Screenplay,null);
        Check(script.Lines.Count==3,"direction tab fixture parses three lines");
        DialogueProjectSerializer.Save(script,model.ScriptPath);
        var report=new DialogueAudioMatchReport{SelectedCharacter="VITIATE",IncludesAllSpeakers=true,Recognition=new WordRecognitionResult{Provider="test",Language="en",Duration=10}};
        for(int i=0;i<script.Lines.Count;++i)report.Matches.Add(new DialogueAudioMatch{DialogueId=script.Lines[i].Id,Character=script.Lines[i].Character,Text=script.Lines[i].Text,Start=1+i*2,End=2+i*2});
        report.Matches.Add(new DialogueAudioMatch{DialogueId=script.Lines[0].Id,Character="VITIATE",Text=script.Lines[0].Text,Start=7,End=8});
        report.Matches.Add(new DialogueAudioMatch{DialogueId=Guid.NewGuid().ToString(),Character="VITIATE",Text="Unrelated branch",Start=8,End=9});
        File.WriteAllText(model.ClipPath(model.Manifest.Clips[0],"matches.json"),report.ToJson());
        using(var session=new OdysseyLipSync.Application.DocumentSession())
        using(var host=new System.Windows.Forms.Form())
        using(var workflow=new OdysseyLipSync.Controls.ProductionWorkflowControl(session))
        {
            host.ShowInTaskbar=false;host.StartPosition=System.Windows.Forms.FormStartPosition.Manual;host.Location=new System.Drawing.Point(-30000,-30000);host.ClientSize=new System.Drawing.Size(1400,900);host.Controls.Add(workflow);host.Show();
            Action wait=delegate{var watch=System.Diagnostics.Stopwatch.StartNew();while(workflow.HasBackgroundWork&&watch.Elapsed.TotalSeconds<5){System.Windows.Forms.Application.DoEvents();Thread.Sleep(5);}Check(!workflow.HasBackgroundWork,"direction catalog finishes");};
            workflow.OpenProduction(model.ProjectFilePath);wait();
            var tabs=(System.Windows.Forms.TabControl)Field(workflow,"tabs_");var grid=(System.Windows.Forms.DataGridView)Field(workflow,"directions_");
            Check(tabs.TabPages.Count==4&&tabs.TabPages[1].Text=="Dialogue Sync"&&tabs.TabPages[2].Text=="LipSync Director Cues"&&tabs.TabPages[3].Text=="Timing Tuning","Dialogue System has four named documents and a separate output pane");
            tabs.SelectedIndex=2;System.Windows.Forms.Application.DoEvents();
            Check(!grid.ReadOnly&&!grid.Columns["Directions"].ReadOnly&&grid.Columns["Text"].ReadOnly&&grid.RowCount==3,"only explicit matched directions displayed, including repeated takes");
            Check(Convert.ToString(grid.Rows[0].Cells["Character"].Value)=="VITIATE"&&Convert.ToString(grid.Rows[1].Cells["Character"].Value)=="SITH LORD","direction review retains both speakers");
            Check(Convert.ToString(grid.Rows[0].Cells["Directions"].Value).Contains("EYES EYE LOOK BOTH LEFT 15%"),"paired eye direction and strength retained");
            Near(Convert.ToDouble(grid.Rows[1].Cells["Start"].Value),3,0,"direction start comes from recording match");
            Near(Convert.ToDouble(grid.Rows[2].Cells["End"].Value),8,0,"repeat uses its own timing");
            var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
            workflow.ExecuteCommand("load");wait();tabs.SelectedIndex=2;
            session.Seek(7.5);Check(grid.CurrentRow!=null&&grid.CurrentRow.Index==2,"follow directions resolves repeated dialogue by timing");
            workflow.GetType().GetMethod("SeekMatch",flags).Invoke(workflow,new object[]{grid,new System.Windows.Forms.DataGridViewCellEventArgs(0,1)});
            Near(session.Position,3,.001,"double click direction seeks even for other speaker");
            session.Seek(4.5);Check(grid.SelectedRows.Count==0,"direction selection clears during silence");
            using(var bitmap=new System.Drawing.Bitmap(workflow.Width,workflow.Height)){workflow.DrawToBitmap(bitmap,new System.Drawing.Rectangle(0,0,bitmap.Width,bitmap.Height));bitmap.Save(Path.Combine(directory,"detected-directions.png"));}
            workflow.SetWorkspace("Unreal Engine Export");Check(!((WF.SplitContainer)Field(workflow,"dialogueSplit_")).Panel2Collapsed,"export workspace still opens output");
            var sync=(WF.DataGridView)Field(workflow,"matches_");tabs.SelectedIndex=1;
            sync.Rows[0].Cells["Text"].Value="You came back.";sync.Rows[0].Cells["Start"].Value=1.1;sync.Rows[0].Cells["End"].Value=2.2;
            tabs.SelectedIndex=2;grid.Rows[0].Cells["Directions"].Value="VITIATE | EYES EYE LOOK BOTH LEFT 30%";
            workflow.SavePendingEdits();wait();
            var persisted=DialogueProjectSerializer.Load(model.ScriptPath);var persistedReport=DialogueAudioMatchReport.FromJson(File.ReadAllText(model.ClipPath(model.Manifest.Clips[0],"matches.json")));
            Check(persisted.Lines[0].Text=="You came back."&&persisted.Lines[0].Direction.Contains("LEFT 30%")&&persisted.Lines[1].Text==script.Lines[1].Text,"UI Save persists targeted dialogue and cue changes without changing another speaker");
            Near(persistedReport.Matches[0].Start,1.1,0,"edited dialogue start persists");Near(persistedReport.Matches[0].End,2.2,0,"edited dialogue end persists");
            Check(persistedReport.Matches[3].Text=="You came back."&&persistedReport.Matches[3].Start==7,"shared script text updates every take without retiming other takes");
            workflow.OpenProduction(model.ProjectFilePath);wait();Check(Convert.ToString(sync.Rows[0].Cells["Text"].Value)=="You came back."&&Convert.ToString(grid.Rows[0].Cells["Directions"].Value).Contains("30%"),"reopening retains saved edits");
            sync.Rows[0].Cells["Text"].Value="Unsaved";workflow.GetType().GetMethod("RevertDialogueClick",flags).Invoke(workflow,new object[]{null,EventArgs.Empty});Check(Convert.ToString(sync.Rows[0].Cells["Text"].Value)=="You came back.","Revert restores saved dialogue");
            string reportBefore=File.ReadAllText(model.ClipPath(model.Manifest.Clips[0],"matches.json")),scriptBefore=File.ReadAllText(model.ScriptPath);
            sync.Rows[0].Cells["Text"].Value="A pending edit.";var external=DialogueProjectSerializer.Load(model.ScriptPath);external.Name="Externally changed";DialogueProjectSerializer.Save(external,model.ScriptPath);bool conflict=false;try{workflow.SavePendingEdits();}catch(IOException){conflict=true;}
            Check(conflict&&File.ReadAllText(model.ClipPath(model.Manifest.Clips[0],"matches.json"))==reportBefore&&DialogueProjectSerializer.Load(model.ScriptPath).Name=="Externally changed","external script changes reject the save without overwriting either resource");
            File.WriteAllText(model.ScriptPath,scriptBefore);workflow.GetType().GetMethod("RevertDialogueClick",flags).Invoke(workflow,new object[]{null,EventArgs.Empty});
            sync.Rows[0].Cells["End"].Value=11.0;Reject(delegate{workflow.SavePendingEdits();},"out-of-recording dialogue time cannot be saved");Check(File.ReadAllText(model.ClipPath(model.Manifest.Clips[0],"matches.json"))==reportBefore,"invalid dialogue timing leaves the saved report intact");workflow.GetType().GetMethod("RevertDialogueClick",flags).Invoke(workflow,new object[]{null,EventArgs.Empty});
            workflow.ShowOutput();workflow.WriteOutput("Info","Dialogue and cue edits saved.");using(var bitmap=new System.Drawing.Bitmap(workflow.Width,workflow.Height)){workflow.DrawToBitmap(bitmap,new System.Drawing.Rectangle(0,0,bitmap.Width,bitmap.Height));bitmap.Save(Path.Combine(directory,"dialogue-system.png"));}
            var queue=(System.Windows.Forms.DataGridView)Field(workflow,"queue_");queue.CurrentCell=queue.Rows[1].Cells[0];wait();
            Check(grid.RowCount==0&&((System.Windows.Forms.Label)Field(workflow,"directionsStatus_")).Text.Contains("Match a recording"),"unmatched recording clears previous directions: rows="+grid.RowCount+", status="+((System.Windows.Forms.Label)Field(workflow,"directionsStatus_")).Text+", selected="+Field(workflow,"selectedId_")+", current="+queue.CurrentRow.Index+", error="+workflow.WorkspaceStatus);
            workflow.ResetWorkspace();wait();Check(grid.RowCount==0,"workspace reset clears directions");
        }
    }
    private static void RecordingRemoval(string directory)
    {
        string root=Path.Combine(directory,"remove-recording-"+Guid.NewGuid().ToString("N").Substring(0,8));
        var model=OdysseyLipSync.Application.ProductionWorkflow.Create(root);
        string audio=Path.Combine(root,"source.wav");File.WriteAllBytes(audio,new PcmAudio(8000,1,new float[8000]).ToWave());
        model.AddAudio(new[]{audio,audio},CancellationToken.None);
        var first=model.Manifest.Clips[0];var second=model.Manifest.Clips[1];
        string source=model.ClipPath(first,first.AudioFile), generated=model.ClipPath(first,"recording.json");
        File.WriteAllText(generated,"retained authored file");
        second.AudioFile="../invalid.wav";Reject(delegate{model.RemoveClip(first);},"failed removal save rejected");
        Check(model.Manifest.Clips.Count==2&&Object.ReferenceEquals(model.Manifest.Clips[0],first),"failed removal restores exact clip order");second.AudioFile="audio.wav";
        model.RemoveClip(first);
        Check(OdysseyLipSync.Application.ProductionWorkflow.Open(model.ProjectFilePath).Manifest.Clips.Count==1,"removal persists project membership");
        Check(File.Exists(source)&&File.ReadAllText(generated)=="retained authored file"&&File.Exists(audio),"removal retains copied audio, authored animation and source");
        Reject(delegate{model.RemoveClip(first);},"already removed recording rejected");
        Reject(delegate{model.RemoveClip(null);},"null recording rejected");
        using(var session=new OdysseyLipSync.Application.DocumentSession())
        using(var host=new System.Windows.Forms.Form())
        using(var workflow=new OdysseyLipSync.Controls.ProductionWorkflowControl(session))
        {
            host.ShowInTaskbar=false;host.StartPosition=System.Windows.Forms.FormStartPosition.Manual;host.Location=new System.Drawing.Point(-30000,-30000);host.Controls.Add(workflow);host.Show();
            Action wait=delegate{var watch=System.Diagnostics.Stopwatch.StartNew();while(workflow.HasBackgroundWork&&watch.Elapsed.TotalSeconds<5){System.Windows.Forms.Application.DoEvents();Thread.Sleep(5);}Check(!workflow.HasBackgroundWork,"recording operation and catalog finish");};
            workflow.OpenProduction(model.ProjectFilePath);wait();
            Check(workflow.CanCommand("remove"),"recording removal available without a character or script");
            var assets=(System.Windows.Forms.TreeView)Field(workflow,"assets_");
            var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
            var menuOpening=workflow.GetType().GetMethod("AssetMenuOpening",flags);
            System.Windows.Forms.ToolStripItem removeItem=null,reloadItem=null;
            foreach(System.Windows.Forms.ToolStripItem item in assets.ContextMenuStrip.Items){if(item.Text=="Remove recording")removeItem=item;if(item.Text=="Reload recording")reloadItem=item;}
            Check(removeItem!=null&&reloadItem!=null,"recording context includes reload and remove");
            assets.SelectedNode=assets.Nodes[0].Nodes[1].Nodes[0];
            workflow.GetType().GetMethod("RefreshAssets",flags).Invoke(workflow,null);wait();
            menuOpening.Invoke(workflow,new object[]{null,new System.ComponentModel.CancelEventArgs()});
            Check(assets.SelectedNode!=null&&removeItem.Enabled&&reloadItem.Enabled&&workflow.CanCommand("load"),"recording reload and removal available without a character or script");
            assets.SelectedNode=assets.Nodes[0].Nodes[0];menuOpening.Invoke(workflow,new object[]{null,new System.ComponentModel.CancelEventArgs()});
            Check(!removeItem.Enabled&&!reloadItem.Enabled,"script context cannot reload or remove a recording");
            workflow.ExecuteCommand("load");wait();Check(session.Audio!=null,"removal fixture loads audio");
            assets.SelectedNode=assets.Nodes[0].Nodes[1].Nodes[0];menuOpening.Invoke(workflow,new object[]{null,new System.ComponentModel.CancelEventArgs()});
            File.WriteAllBytes(model.ClipPath(second,second.AudioFile),new PcmAudio(8000,1,new float[16000]).ToWave());
            workflow.BeforePreview=delegate{return false;};reloadItem.PerformClick();wait();
            Near(session.Audio.Duration,1,.001,"cancelled reload preserves loaded recording");
            workflow.BeforePreview=delegate{return true;};reloadItem.PerformClick();wait();
            Near(session.Audio.Duration,2,.001,"context reload reads regenerated recording from disk");
            Check(!session.IsPlaying&&session.Position==0,"reload leaves recording stopped at start");
            workflow.BeforePreview=delegate{return false;};workflow.ExecuteCommand("remove");wait();
            Check(session.Audio!=null&&model.Manifest.Clips.Count==1,"unsaved document cancellation keeps recording loaded");
            workflow.BeforePreview=delegate{return true;};workflow.ExecuteCommand("remove");wait();
            Check(OdysseyLipSync.Application.ProductionWorkflow.Open(model.ProjectFilePath).Manifest.Clips.Count==0,"UI removes final recording");
            Check(session.Audio==null&&session.Animation==null&&String.IsNullOrEmpty(session.FilePath),"removing loaded take clears playback, curves and path");
            Check(!workflow.CanCommand("remove")&&!workflow.CanCommand("play")&&!workflow.CanCommand("generate"),"empty project disables recording commands");
            Check(((System.Windows.Forms.DataGridView)Field(workflow,"matches_")).RowCount==0&&((System.Windows.Forms.DataGridView)Field(workflow,"transcript_")).RowCount==0,"final recording removal clears matched lines and transcript");
            Check(File.Exists(model.ClipPath(second,second.AudioFile)),"UI removal retains audio on disk");
        }
    }
    private static void UpperFace()
    {
        var profile=MetaHumanFaceMap.CreateProfile(); profile.Validate();
        Check(profile.Bindings.Count==26 && profile.Bones.Count==22,"MetaHuman eye/brow map counts");
        Check(profile.Bones.Exists(delegate(FacialBoneReference b){return b.Name=="FACIAL_L_ForeheadIn";}),"MetaHuman forehead joint identity");
        Check(profile.Bindings.Exists(delegate(FacialRigBinding b){return b.Target=="CTRL_expressions_eyeBlinkR";}),"MetaHuman FDS control identity");
        Check(PerformanceResourceSerializer.ReadRig(PerformanceResourceSerializer.WriteRig(profile)).Bones.Count==22,"bone map serialization");
        var oldRig=PerformanceResourceSerializer.ReadRig("{\"Format\":\"orig\",\"Version\":1,\"Name\":\"Old\",\"TargetSystem\":\"Custom\",\"Bindings\":[]}"); Check(oldRig.Bones.Count==0,"legacy profile without optional bones");
        profile.Bones[0].Controls.Add("missing");Reject(profile.Validate,"dangling bone control rejected");
        var animation=new FacialAnimation{Duration=10};var jaw=new FacialCurve{Channel="jawOpen",Manual=true};jaw.Keys.Add(new FacialKey{Time=0,Value=.7});animation.Curves.Add(jaw);
        var previewRig=MetaHumanFaceMap.CreatePreviewProfile();previewRig.Validate();
        Check(previewRig.Bindings.Count==74,"MetaHuman speech and upper-face preview profile");
        var preview=MetaHumanFaceMap.EvaluatePreview(animation,0,null,null);Near(preview["CTRL_expressions_jawOpen"],.7,1e-9,"speech enters real FDS jaw input");
        var close=new FacialCurve{Channel="lipClose"};close.Keys.Add(new FacialKey{Time=0,Value=.8});animation.Curves.Add(close);
        preview=MetaHumanFaceMap.EvaluatePreview(animation,0,null,null);
        Near(preview["CTRL_expressions_mouthLipsTogetherUL"],.8,1e-9,"lip closure maps to upper left");
        Near(preview["CTRL_expressions_mouthLipsTogetherDR"],.8,1e-9,"lip closure maps to lower right");
        var calibration=new FacialRigProfile();calibration.Bindings.Add(new FacialRigBinding{Source="jawOpen",Target="CTRL_expressions_jawOpen",Scale=.5});
        Near(MetaHumanFaceMap.EvaluatePreview(animation,0,null,calibration)["CTRL_expressions_jawOpen"],.35,1e-9,"character preview calibration");
        calibration.Bindings.Add(new FacialRigBinding{Source="jawOpen",Target="CustomMorph"});
        Check(!MetaHumanFaceMap.EvaluatePreview(animation,0,null,calibration).ContainsKey("CustomMorph"),"non-FDS calibration excluded from MetaHuman stream");
        var rawJaw=new FacialCurve{Channel="CTRL_expressions_jawOpen"};rawJaw.Keys.Add(new FacialKey{Time=0,Value=.2});animation.Curves.Add(rawJaw);
        Near(MetaHumanFaceMap.EvaluatePreview(animation,0,null,calibration)["CTRL_expressions_jawOpen"],.2,1e-9,"authored FDS overrides estimated mapping");
        animation.Curves.Remove(rawJaw);animation.Curves.Remove(close);
        var pose=UpperFaceAuthoring.Preset(FacialEmotion.Sad,.8); UpperFaceAuthoring.Apply(animation,pose,2,5,.25);
        Check(Object.ReferenceEquals(animation.Curves[0],jaw),"expression authoring leaves speech object untouched");
        Near(animation.Evaluate("browRaiseInL",3),.64,1e-9,"sad inner brow raised");Near(animation.Evaluate("browRaiseOuterL",3),0,0,"sad outer brow independent");
        Near(animation.Evaluate("browRaiseInL",1),0,0,"neutral before expression");Near(animation.Evaluate("browRaiseInL",7),0,0,"neutral after expression");
        var locked=animation.Curves.Find(delegate(FacialCurve c){return c.Channel=="browRaiseInL";});locked.Locked=true;
        UpperFaceAuthoring.Apply(animation,UpperFaceAuthoring.Preset(FacialEmotion.Angry,1),2,5,.25);Near(animation.Evaluate("browRaiseInL",3),.64,1e-9,"locked upper-face channel preserved");
        foreach(FacialEmotion emotion in Enum.GetValues(typeof(FacialEmotion))) { var p=UpperFaceAuthoring.Preset(emotion,.7);Check(p.Count==26,"complete upper-face preset "+emotion);foreach(double value in p.Values)Check(value>=0&&value<=1,"bounded expression control"); }
        var unilateral=UpperFaceAuthoring.Neutral();unilateral["eyeBlinkL"]=1;var values=MetaHumanFaceMap.Evaluate(null,0,unilateral);
        Near(values["CTRL_expressions_eyeBlinkL"],1,0,"left eye independent");Near(values["CTRL_expressions_eyeBlinkR"],0,0,"right eye independent");
        foreach(FacialInterpolation interpolation in Enum.GetValues(typeof(FacialInterpolation)))
        {
            var c=new FacialCurve{Channel="browRaiseInR",Manual=true};c.Keys.Add(new FacialKey{Time=0,Value=.2,Interpolation=interpolation,OutTangent=.08});c.Keys.Add(new FacialKey{Time=10,Value=.8,InTangent=-.02});
            var a=new FacialAnimation{Duration=10};a.Curves.Add(c);double before=c.Evaluate(1),after=c.Evaluate(8);
            UpperFaceAuthoring.Apply(a,new System.Collections.Generic.Dictionary<string,double>{{"browRaiseInR",.9}},3,6,.5);
            Near(a.Evaluate("browRaiseInR",1),before,1e-9,"outside range start preserved "+interpolation);Near(a.Evaluate("browRaiseInR",8),after,1e-9,"outside range end preserved "+interpolation);
            Near(c.Evaluate(1),before,1e-9,"source curve retained "+interpolation);
        }
        Reject(delegate{UpperFaceAuthoring.Apply(animation,pose,5,2,.2);},"inverted expression interval");
        Reject(delegate{UpperFaceAuthoring.Apply(animation,new System.Collections.Generic.Dictionary<string,double>{{"jawOpen",1}},0,1,.2);},"upper face cannot overwrite speech");
        Reject(delegate{UpperFaceAuthoring.Preset(FacialEmotion.Happy,Double.NaN);},"nonfinite expression intensity");
        var legacy=new FacialAnimation{Duration=10};var legacyBrow=new FacialCurve{Channel="browUpLeft"};legacyBrow.Keys.Add(new FacialKey{Time=0,Value=.6});legacy.Curves.Add(legacyBrow);
        UpperFaceAuthoring.Apply(legacy,UpperFaceAuthoring.Preset(FacialEmotion.Neutral,1),2,5,.25);
        Near(MetaHumanFaceMap.Evaluate(legacy,1,null)["CTRL_expressions_browRaiseInL"],.6,1e-9,"legacy expression remains visible outside new range");
        var extrapolated=new FacialAnimation{Duration=10};var endCurve=new FacialCurve{Channel="eyeBlinkL"};endCurve.Keys.Add(new FacialKey{Time=0,Value=.3,Interpolation=FacialInterpolation.Cubic,OutTangent=2});extrapolated.Curves.Add(endCurve);
        UpperFaceAuthoring.Apply(extrapolated,new System.Collections.Generic.Dictionary<string,double>{{"eyeBlinkL",1}},5,7,.2);Near(extrapolated.Evaluate("eyeBlinkL",3),.3,1e-9,"clamped endpoint extrapolation retained");
        var overshot=new FacialAnimation{Duration=10};var overshoot=new FacialCurve{Channel="eyeBlinkL"};overshoot.Keys.Add(new FacialKey{Time=0,Value=0,Interpolation=FacialInterpolation.Cubic,OutTangent=5});overshoot.Keys.Add(new FacialKey{Time=10,Value=0});overshot.Curves.Add(overshoot);
        Reject(delegate{UpperFaceAuthoring.Apply(overshot,new System.Collections.Generic.Dictionary<string,double>{{"eyeBlinkL",1}},3,6,.2);},"clipped cubic boundary rejected instead of changing outside animation");Check(Object.ReferenceEquals(overshot.Curves[0],overshoot),"rejected upper-face edit is atomic");
    }
    private static void WordTimedEstimates()
    {
        var words = new WordRecognitionResult { Provider = "test acoustic words", Language = "en", Duration = 4 };
        words.Words.Add(new RecognizedWord { Text = "Hello,", Start = 0.5, End = 1, Confidence = 0.9 });
        words.Words.Add(new RecognizedWord { Text = "there.", Start = 2, End = 3, Confidence = 0.8 });
        var generator = new WordTimedPhonemeEstimator(null, new EnglishGraphemeProvider());
        var phones = generator.Generate(words, CancellationToken.None);
        Check(phones.Estimated && phones.Provider.Contains("not phoneme forced alignment"), "word estimate provenance");
        Near(phones.Items[0].End, 0.5, 1e-10, "initial word gap retained");
        Near(phones.Items[phones.Items.Count-1].End, 4, 1e-10, "recording tail retained");
        bool gap = false;
        foreach(var phone in phones.Items)
        {
            Check(phone.Confidence == 0, "no invented acoustic phone confidence");
            if(phone.Symbol == "SIL" && phone.Start == 1 && phone.End == 2) gap = true;
            if(phone.Symbol != "SIL") Check((phone.Start >= .5 && phone.End <= 1) || (phone.Start >= 2 && phone.End <= 3), "phones stay inside acoustic word intervals");
        }
        Check(gap, "inter-word silence retained");
        var animation = FacialAnimationGenerator.Generate(phones, 30, 1, null);
        Near(animation.Evaluate("jawOpen",1.5),0,1e-10,"neutral between words");
        bool movement=false; for(double t=.5;t<1;t+=.03) movement |= animation.Evaluate("jawOpen",t)>.01;
        Check(movement,"word estimates drive articulation");
        words.Words.Add(new RecognizedWord { Text = "overlap", Start = 2.5, End = 3.5, Confidence = .5 });
        words.Words.Add(new RecognizedWord { Text = "zero", Start = 3.6, End = 3.6, Confidence = .5 });
        generator.Generate(words,CancellationToken.None).Validate(); Check(true,"overlap and zero duration handled");
        var cancel = new CancellationTokenSource(); cancel.Cancel(); bool cancelled=false;
        try { generator.Generate(words,cancel.Token); } catch(OperationCanceledException) { cancelled=true; }
        Check(cancelled,"word estimate cancellation"); cancel.Dispose();
        words.Words[0].End=Double.NaN; Reject(delegate { generator.Generate(words,CancellationToken.None); },"malformed estimate input rejected");
    }
    private static void WordImport(string directory)
    {
        string path = Path.Combine(directory, "word-valid.docx");
        string id = "ab30fd33-122c-443b-bbeb-5d94dfb60a88";
        string body = "<w:p><w:r><w:t># Opening</w:t></w:r></w:p>" +
            "<w:p><w:pPr><w:pStyle w:val='SceneHeading'/></w:pPr><w:r><w:t>THE STUDIO</w:t></w:r></w:p>" +
            "<w:p><w:r><w:t>[id=" + id + "]</w:t></w:r></w:p>" +
            "<w:p><w:pPr><w:pStyle w:val='Character'/></w:pPr><w:r><w:t>Alex</w:t></w:r></w:p>" +
            "<w:p><w:pPr><w:pStyle w:val='Parenthetical'/></w:pPr><w:r><w:t>quietly</w:t></w:r></w:p>" +
            "<w:p><w:r><w:t xml:space='preserve'>Hello </w:t></w:r><w:r><w:t>there.</w:t></w:r>" +
            "<w:del><w:r><w:delText>deleted</w:delText><w:t>hidden</w:t></w:r></w:del>" +
            "<w:ins><w:r><w:t xml:space='preserve'> Café!</w:t></w:r></w:ins>" +
            "<w:r><w:instrText>UNSAFE FIELD</w:instrText></w:r></w:p>" +
            "<w:p><w:pPr><w:pStyle w:val='Action'/></w:pPr><w:r><w:t>He leaves.</w:t></w:r></w:p>" +
            "<w:tbl><w:tr><w:tc><w:p><w:r><w:t>JAMIE: Goodbye.</w:t><w:br/><w:t>See you soon.</w:t><w:tab/><w:t>Okay?</w:t></w:r></w:p></w:tc></w:tr></w:tbl>";
        WordPackage(path, body, false, false, false);
        string text = ScreenplayDocumentImporter.Load(path);
        string originalBytes=Convert.ToBase64String(File.ReadAllBytes(path));
        DateTime originalWriteTime=File.GetLastWriteTimeUtc(path);
        using(var wordHandle=new FileStream(path,FileMode.Open,FileAccess.ReadWrite,FileShare.ReadWrite | FileShare.Delete))
            Check(ScreenplayDocumentImporter.Load(path)==text,"Word document remains importable while another editor holds write access");
        Check(Convert.ToBase64String(File.ReadAllBytes(path))==originalBytes && File.GetLastWriteTimeUtc(path)==originalWriteTime,"Word import leaves source bytes and modification time unchanged");
        foreach(string extension in new[]{".txt",".fountain"})
        {
            string shared=Path.Combine(directory,"shared-script"+extension);File.WriteAllText(shared,"ALEX: Saved text.");
            using(var editor=new FileStream(shared,FileMode.Open,FileAccess.ReadWrite,FileShare.ReadWrite | FileShare.Delete))
                Check(ScreenplayDocumentImporter.Load(shared)=="ALEX: Saved text.","shared text import "+extension);
        }
        Check(text.Contains("Hello there. Café!"), "Word Unicode and split runs");
        Check(!text.Contains("deleted") && !text.Contains("hidden") && !text.Contains("UNSAFE FIELD"), "Word revision and field handling");
        Check(text.Contains("\nSee you soon.\tOkay?"), "Word line breaks and tabs");
        var lines = ScreenplayParser.Parse(text, null);
        Check(lines.Count == 2, "Word styled dialogue and action boundaries");
        Check(lines[0].Id == id && lines[0].Character == "ALEX", "Word persistent ID and character style");
        Check(lines[0].Scene == "THE STUDIO" && lines[0].Chapter == "Opening", "Word scene and chapter");
        Check(lines[0].Direction == "quietly", "Word parenthetical style");
        Check(lines[1].Text == "Goodbye. See you soon.\tOkay?", "Word table reading order");
        // Re-import after editing speech retains the explicit identity and associated MP3.
        lines[0].AudioPath = "Audio/take.mp3";
        var revised = ScreenplayParser.Parse(text.Replace("Hello there.", "Morning!"), lines);
        Check(revised[0].Id == id && revised[0].AudioPath == "Audio/take.mp3", "Word revision preserves audio and identity");
        string strict = Path.Combine(directory, "strict.docx");
        WordPackage(strict, "<w:p><w:r><w:t>ALEX: Strict document.</w:t></w:r></w:p>", true, false, false);
        Check(ScreenplayDocumentImporter.Load(strict).Contains("Strict document."), "Strict Word namespace");
        string malformed = Path.Combine(directory, "bad.docx");
        File.WriteAllText(malformed, "not a package");
        Reject(delegate { ScreenplayDocumentImporter.Load(malformed); }, "malformed Word package");
        WordPackage(malformed, "<w:p>", false, false, false);
        Reject(delegate { ScreenplayDocumentImporter.Load(malformed); }, "malformed Word XML");
        WordPackage(malformed, body, false, true, false);
        Reject(delegate { ScreenplayDocumentImporter.Load(malformed); }, "Word external main relationship rejected");
        WordPackage(malformed, body, false, false, true);
        Reject(delegate { ScreenplayDocumentImporter.Load(malformed); }, "Word DTD rejected");
        Reject(delegate { ScreenplayDocumentImporter.Load(Path.Combine(directory, "legacy.doc")); }, "legacy Word guidance");
        string plain = Path.Combine(directory, "plain.fountain"); File.WriteAllText(plain, "ALEX: Unicode café.", Encoding.Unicode);
        Check(ScreenplayDocumentImporter.Load(plain) == "ALEX: Unicode café.", "text import detects Unicode BOM");
        File.WriteAllText(plain, new string('x', 4000001));
        Reject(delegate { ScreenplayDocumentImporter.Load(plain); }, "oversize text rejected");
        File.Delete(plain);
        string formatted = Path.Combine(directory, "formatted.docx");
        string rich = "<w:p><w:r><w:rPr><w:b/></w:rPr><w:t>SCENE 003 — THE ARRIVAL</w:t></w:r></w:p>" +
            "<w:p><w:r><w:rPr><w:b/></w:rPr><w:t>ALEX (V.O.)</w:t></w:r></w:p>" +
            "<w:p><w:r><w:t>\"Hello there.\"</w:t></w:r></w:p><w:p/>" +
            "<w:p><w:r><w:rPr><w:i/></w:rPr><w:t>The camera moves.</w:t></w:r></w:p><w:p/>" +
            "<w:p><w:r><w:t>“Stay [quietly] beside me.”</w:t></w:r></w:p>" +
            "<w:p><w:r><w:rPr><w:b/></w:rPr><w:t>JAMIE</w:t></w:r></w:p>" +
            "<w:p><w:r><w:t>\"I will.\"</w:t></w:r></w:p>" +
            "<w:p><w:r><w:rPr><w:b/></w:rPr><w:t>ALEX (V.O.)</w:t></w:r></w:p>" +
            "<w:p><w:r><w:t>\"Good.</w:t></w:r></w:p><w:p><w:r><w:t>We should go.\"</w:t></w:r></w:p>" +
            "<w:p><w:r><w:rPr><w:b/></w:rPr><w:t>[LIGHT SIDE]</w:t></w:r></w:p>" +
            "<w:p><w:r><w:t>\"Help them.\"</w:t></w:r></w:p>" +
            "<w:tbl><w:tr><w:tc><w:p><w:r><w:rPr><w:b/></w:rPr><w:t>DARK SIDE</w:t></w:r></w:p>" +
            "<w:p><w:r><w:t>\"This is a design-table example.\"</w:t></w:r></w:p></w:tc></w:tr></w:tbl>";
        WordPackage(formatted, rich, false, false, false);
        var richLines = ScreenplayParser.Parse(ScreenplayDocumentImporter.Load(formatted), null);
        Check(richLines.Count == 5, "formatted cues and reference table exclusion");
        Check(richLines[0].Character == "ALEX" && richLines[0].Direction == "V.O.", "delivery qualifier separated from speaker");
        Check(richLines[1].Character == "ALEX" && richLines[1].Text == "Stay beside me.", "speaker persists through blank lines and stagewriting");
        Check(richLines[1].StageDirections == "The camera moves." && richLines[1].Direction.Contains("quietly"), "stagewriting and inline delivery excluded from speech");
        Check(richLines[3].Text == "Good. We should go.", "quoted speech spanning paragraphs");
        Check(richLines[4].BranchContext == "LIGHT SIDE" && richLines[4].Character == "ALEX", "bracketed choices retain current speaker");
        var roundtrip = ScreenplayParser.Parse(ScreenplayParser.ToTaggedText(richLines), richLines);
        Check(roundtrip[1].StageDirections == richLines[1].StageDirections && roundtrip[4].BranchContext == "LIGHT SIDE", "formatted roles survive canonical tags");
        Check(roundtrip[0].Id == richLines[0].Id && roundtrip[4].Id == richLines[4].Id, "formatted IDs survive revisions");
        string directed=Path.Combine(directory,"directed.docx");
        string brief="<w:p><w:r><w:t>LipSync Directions: ALEX | Calm | STARES forward; Still head; restrained jaw.</w:t></w:r></w:p>";
        WordPackage(directed,rich.Replace("<w:t>ALEX (V.O.)</w:t></w:r></w:p>","<w:t>ALEX (V.O.)</w:t></w:r></w:p>"+brief),false,false,false);
        var directedLines=ScreenplayParser.Parse(ScreenplayDocumentImporter.Load(directed),null);
        Check(directedLines.Count==richLines.Count&&directedLines[0].Direction.Contains("Still head")&&directedLines[0].Text=="Hello there.","formatted Word preserves LipSync Directions outside spoken dialogue");
        Check(directedLines[2].Direction=="","formatted Word directions reset for another speaker");
        richLines[0].BranchContext="LIGHT SIDE";richLines[1].BranchContext="LIGHT SIDE";richLines[1].Scene="A different scene";
        roundtrip=ScreenplayParser.Parse(ScreenplayParser.ToTaggedText(richLines),richLines);
        Check(roundtrip[1].BranchContext=="LIGHT SIDE","branch context retained across scene boundaries");
    }

    private static void WordMatching()
    {
        var script = ScreenplayParser.Parse("## Earlier\nALEX: Something unrelated.\n\n## Arrival\nALEX: Please open the door.\n\nJAMIE: No, we must stay here.\n\nALEX: Thank you for coming.\n\n## Later\nJAMIE: Goodbye.", null);
        var words = new WordRecognitionResult { Provider="test acoustic fixture", Language="en", Duration=10 };
        string[] spoken = "Please open the door thank you for coming".Split(' ');
        for(int i=0;i<spoken.Length;++i) words.Words.Add(new RecognizedWord {Text=spoken[i], Start=i*0.4,End=i*0.4+0.3,Confidence=0.95});
        var report = DialogueAudioMatcher.Match(script,words,CancellationToken.None);
        Check(report.Matches.Count == 2 && report.RecordingCoverage == 1, "recording locates script excerpt and skips unused branch");
        Check(report.Matches[0].DialogueId == script[1].Id && report.Matches[1].DialogueId == script[3].Id, "word matches retain persistent IDs");
        Near(report.Matches[1].Start,1.6,0.000001,"recording-relative matched start");
        Check(report.Matches[0].Coverage == 1 && !report.Matches[0].NeedsReview,"complete multiword match metrics");
        var partial = new WordRecognitionResult {Provider="test acoustic fixture",Language="en",Duration=4};
        partial.Words.Add(new RecognizedWord {Text="door",Start=1,End=1.3,Confidence=0.4});
        var incomplete=DialogueAudioMatcher.Match(script,partial,CancellationToken.None);
        Check(incomplete.Matches[0].NeedsReview && incomplete.Matches[0].Coverage < 1,"short incomplete matches flagged");
        partial.Words[0].Start=Double.NaN; Reject(delegate {partial.Validate();},"nonfinite recognized timing");
        partial.Words[0].Start=1;partial.Words[0].Confidence=2;Reject(delegate {partial.Validate();},"invalid recognition confidence");
        Reject(delegate {WordRecognitionResult.FromJson("{}");},"missing acoustic envelope");
        bool cancelled=false;try {DialogueAudioMatcher.Match(script,words,new CancellationToken(true));} catch(OperationCanceledException){cancelled=true;}
        Check(cancelled,"word alignment cancellation");
        string serialized=report.ToJson();Check(serialized.Contains("odyssey.audio-match") && serialized.Contains(script[1].Id),"versioned matching report");
        Check(DialogueAudioMatchReport.FromJson(serialized).Matches[1].DialogueId==script[3].Id,"saved match report retains IDs");
        Reject(delegate {DialogueAudioMatchReport.FromJson("{}");},"missing match envelope");
        report.Version=2; Reject(delegate {DialogueAudioMatchReport.FromJson(report.ToJson());},"unsupported match version"); report.Version=1;
        report.Matches[0].End=99; Reject(delegate {DialogueAudioMatchReport.FromJson(report.ToJson());},"match beyond recording"); report.Matches[0].End=1.5;
        report.Matches[0].DialogueId="bad"; Reject(delegate {DialogueAudioMatchReport.FromJson(report.ToJson());},"invalid matched identity"); report.Matches[0].DialogueId=script[1].Id;
        report.RecordingSha256="bad"; Reject(delegate {DialogueAudioMatchReport.FromJson(report.ToJson());},"invalid recording digest");
    }

    private static void ExternalProvider(string directory, string fixtures)
    {
        string python=Path.GetFullPath(Path.Combine(fixtures,"../../../Build/Tools/LipSyncSpeech/Scripts/python.exe"));
        if(!File.Exists(python)){Console.WriteLine("SKIP: external process protocol tests (optional speech runtime not installed)");return;}
        string worker=Path.Combine(directory,"protocol-fixture.py");
        string audio=Path.Combine(fixtures,"mono-cbr.mp3");
        File.WriteAllText(worker,"import json,sys\nfrom pathlib import Path\noutput=Path(sys.argv[sys.argv.index('--output')+1])\noutput.write_text(json.dumps({'Format':'odyssey.words','Version':1,'Provider':'protocol fixture','Language':'en','Duration':1,'Words':[{'Text':'hello','Start':0.1,'End':0.5,'Confidence':0.8}]}),encoding='utf8')\n");
        var provider=new ExternalWordRecognitionProvider(python,worker,directory);
        var result=provider.Recognize(audio,"en",CancellationToken.None);
        Check(result.Words.Count==1 && result.Provider=="protocol fixture","external process typed protocol");
        File.WriteAllText(worker,"import sys\nprint('controlled failure',file=sys.stderr)\nsys.exit(7)\n");
        bool rejected=false;try{provider.Recognize(audio,"en",CancellationToken.None);}catch(InvalidOperationException error){rejected=error.Message.Contains("controlled failure");}
        Check(rejected,"external process error propagation");
        File.WriteAllText(worker,"import time,os\nfrom pathlib import Path\nPath(__file__).with_suffix('.pid').write_text(str(os.getpid()))\ntime.sleep(60)\n");
        using(var cancel=new CancellationTokenSource())
        using(var timer=new Timer(delegate(object state){cancel.Cancel();},null,1000,Timeout.Infinite))
        {
            bool cancelled=false;try{provider.Recognize(audio,"en",cancel.Token);}catch(OperationCanceledException){cancelled=true;}
            Check(cancelled,"external process cancellation");
        }
        string pidFile=Path.ChangeExtension(worker,".pid");
        if(File.Exists(pidFile))
        {
            int pid=Int32.Parse(File.ReadAllText(pidFile));bool running=false;
            try{using(var process=System.Diagnostics.Process.GetProcessById(pid)){running=!process.HasExited;}}catch(ArgumentException){}
            Check(!running,"cancelled child process terminated");File.Delete(pidFile);
        }
        File.Delete(worker);
    }

    private static void WordPackage(string path, string body, bool strict, bool external, bool dtd)
    {
        using (Package package = Package.Open(path, FileMode.Create, FileAccess.ReadWrite))
        {
            string relationship = strict ? "http://purl.oclc.org/ooxml/officeDocument/relationships/officeDocument" : "http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument";
            package.CreateRelationship(new Uri(external ? "https://example.invalid/document.xml" : "word/document.xml", external ? UriKind.Absolute : UriKind.Relative), external ? TargetMode.External : TargetMode.Internal, relationship);
            var part = package.CreatePart(new Uri("/word/document.xml", UriKind.Relative), "application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml", CompressionOption.Normal);
            using (var writer = new StreamWriter(part.GetStream(FileMode.Create, FileAccess.Write), Encoding.UTF8))
            {
                if (dtd) writer.Write("<!DOCTYPE document [<!ENTITY attack SYSTEM 'file:///does-not-exist'>]>");
                writer.Write("<w:document xmlns:w='" + (strict ? "http://purl.oclc.org/ooxml/wordprocessingml/main" : "http://schemas.openxmlformats.org/wordprocessingml/2006/main") + "'><w:body>" + body + "</w:body></w:document>");
            }
        }
    }

    private static void Mp3Import(string directory, string fixtures)
    {
        string monoPath = Path.Combine(fixtures, "mono-cbr.mp3");
        var mono = OdysseyLipSync.Interoperability.AudioImporter.Load(monoPath);
        Check(mono.Channels == 1 && mono.SampleRate == 44100, "native MP3 mono dimensions");
        Near(mono.Duration, 0.6, 0.08, "MP3 duration including codec padding");
        Near(mono.Rms(3000, 20000), 0.125 / Math.Sqrt(2) * 0.95, 0.008, "MP3 decoded signal amplitude");
        Check(mono.Waveform(100).Length == 100 && mono.Peak(3000,20000) > 0.10, "MP3 waveform and peaks");
        var stereo = OdysseyLipSync.Interoperability.AudioImporter.Load(Path.Combine(fixtures, "stereo-vbr.mp3"));
        Check(stereo.Channels == 2 && stereo.SampleRate == 48000, "native MP3 stereo VBR dimensions");
        Near(stereo.Duration, 0.6, 0.08, "VBR duration");
        double left = 0, right = 0;
        for (int i = 3000; i < 20000; ++i) { left += stereo.Sample(i,0)*stereo.Sample(i,0); right += stereo.Sample(i,1)*stereo.Sample(i,1); }
        Near(Math.Sqrt(left/right), 2, 0.12, "MP3 channels remain independent");
        var decoder = new OdysseyLipSync.Interoperability.Mp3Decoder();
        using (var stream = File.OpenRead(monoPath))
        {
            IAudioDecoder contract = decoder;
            var decoded = contract.Decode(stream);
            Check(stream.CanRead && decoded.FrameCount == mono.FrameCount, "SDK decoder contract and caller stream ownership");
        }
        string bad = Path.Combine(directory, "bad.mp3"); File.WriteAllText(bad, "not MPEG audio");
        Reject(delegate { OdysseyLipSync.Interoperability.AudioImporter.Load(bad); }, "malformed MP3");
        File.WriteAllBytes(bad, new byte[0]);
        Reject(delegate { OdysseyLipSync.Interoperability.AudioImporter.Load(bad); }, "empty MP3");
        File.WriteAllBytes(bad, mono.ToWave());
        Reject(delegate { OdysseyLipSync.Interoperability.AudioImporter.Load(bad); }, "renamed WAV is not MP3");
        string unicode = Path.Combine(directory, "recording-café.MP3"); File.Copy(monoPath, unicode, true);
        Check(OdysseyLipSync.Interoperability.AudioImporter.Load(unicode).FrameCount == mono.FrameCount, "Unicode path and uppercase MP3 extension");
        using (var session = new OdysseyLipSync.Application.DocumentSession())
        {
            session.SetScreenplay("ALEX: Hello there."); session.ExtractDialogue(); session.SelectLine(0);
            string project = Path.Combine(directory, "mp3-project.json"); session.Save(project);
            session.AssociateAudio(unicode); session.SetAudio(mono); session.Save(project);
            session.Open(project);
            Check(session.Project.Lines[0].AudioPath == Path.GetFileName(unicode), "MP3 relative association roundtrip");
            session.SetAudio(OdysseyLipSync.Interoperability.AudioImporter.Load(Path.Combine(directory, session.Project.Lines[0].AudioPath)));
            session.Seek(0.3); Near(session.Position, 0.3, 0.0001, "MP3 synchronized transport position");
        }
        using (var stream = new MemoryStream(mono.ToWave()))
            Near(new WaveDecoder().Decode(stream).Duration, mono.Duration, 0, "MP3 PCM playback conversion");
        File.Delete(bad); File.Delete(unicode);
    }

    private static void Audio()
    {
        var samples = new float[16000]; for (int i=0;i<8000;++i) { samples[i*2] = (float)(0.5*Math.Sin(i*2*Math.PI*440/8000)); samples[i*2+1] = 0.25f; }
        var clip = new PcmAudio(8000,2,samples); samples[0]=0.9f;
        Near(clip.Sample(0,0),0,0,"owned samples"); Near(clip.Duration,1,0,"duration"); Near(clip.Peak(0,8000),0.5,0.001,"peak");
        Near(clip.Rms(0,8000),Math.Sqrt((0.125+0.0625)/2),0.001,"multichannel RMS");
        using (var stream = new MemoryStream(clip.ToWave())) { var decoded = new WaveDecoder().Decode(stream); Check(stream.CanRead,"decoder leaves stream open"); Check(decoded.Channels==2 && decoded.FrameCount==8000,"WAV dimensions"); Near(decoded.Sample(123,1),0.25,0.00004,"PCM16 roundtrip"); }
        Near(clip.Normalize(0.9).Peak(0,8000),0.9,0.00001,"normalize"); Near(clip.Trim(0.25,0.75).Duration,0.5,0,"trim");
        var resampled = clip.Resample(16000); Check(resampled.FrameCount==16000,"resample frame count"); Near(resampled.Rms(100,15900),clip.Rms(100,7900),0.01,"resample amplitude");
        var high = new float[4800]; for(int i=0;i<high.Length;++i) high[i]=(float)Math.Sin(i*2*Math.PI*18000/48000);
        var down = new PcmAudio(48000,1,high).Resample(8000); Check(down.Rms(30,down.FrameCount-30)<0.04,"downsampling anti-alias rejection");
        var silence = new PcmAudio(8000,1,new float[8000]); var intervals = silence.DetectSilence(0.01,0.2); Check(intervals.Count==1,"silence count"); Near(intervals[0][1],1,0,"trailing silence");
        Near(silence.Normalize(1).Peak(0,8000),0,0,"silent normalization"); Check(clip.Waveform(100).Length==100,"waveform buckets");
        Reject(delegate { new PcmAudio(8000,1,new[] { Single.NaN }); },"NaN PCM"); Reject(delegate { clip.Trim(0.8,0.2); },"reversed trim");
        Reject(delegate { new WaveDecoder().Decode(new MemoryStream(new byte[13])); },"bad WAV magic");
        var truncated = clip.ToWave(); Array.Resize(ref truncated,truncated.Length-1); Reject(delegate { new WaveDecoder().Decode(new MemoryStream(truncated)); },"truncated WAV");
        foreach(int bits in new[]{8,16,24,32})
        {
            using(var stream=new MemoryStream(Wave(bits,1))) { var decoded=new WaveDecoder().Decode(stream); Near(decoded.Sample(0,0),-1,0.0000001,"PCM"+bits+" negative full scale"); }
        }
        using(var stream=new MemoryStream(Wave(32,3))) Near(new WaveDecoder().Decode(stream).Sample(0,0),0.5,0,"float32 WAV");
        var badAlign=Wave(16,1);badAlign[32]=7;Reject(delegate {new WaveDecoder().Decode(new MemoryStream(badAlign));},"invalid block alignment");
    }
    private static byte[] Wave(int bits,int format)
    {
        using(var stream=new MemoryStream())
        {
            var w=new BinaryWriter(stream); int bytes=bits/8;w.Write(Encoding.ASCII.GetBytes("RIFF"));w.Write(36+bytes+(bytes%2));w.Write(Encoding.ASCII.GetBytes("WAVEfmt "));w.Write(16);w.Write((short)format);w.Write((short)1);w.Write(8000);w.Write(8000*bytes);w.Write((short)bytes);w.Write((short)bits);w.Write(Encoding.ASCII.GetBytes("data"));w.Write(bytes);
            if(format==3)w.Write(0.5f);else if(bits==8)w.Write((byte)0);else if(bits==16)w.Write(Int16.MinValue);else if(bits==24)w.Write(new byte[]{0,0,128});else w.Write(Int32.MinValue);
            if(bytes%2!=0)w.Write((byte)0);w.Flush();return stream.ToArray();
        }
    }
    private static void Script()
    {
        string source="# Opening\nINT. ROOM - DAY\n\nALEX\n(whispering)\nHello there.\n\nJAMIE: Hello there.\n";
        var lines=ScreenplayParser.Parse(source,null);Check(lines.Count==2,"screenplay line count");Check(lines[0].Direction=="whispering","directions excluded");
        lines[0].AudioPath="Audio/hello.wav"; lines[0].Takes.Add("Audio/hello-2.wav");
        var revision=ScreenplayParser.Parse(ScreenplayParser.ToTaggedText(lines).Replace("Hello there.","Good morning."),lines);
        Check(revision[0].Id==lines[0].Id && revision[1].Id==lines[1].Id,"persistent IDs across rewritten text");Check(revision[0].AudioPath==lines[0].AudioPath,"audio association preserved");
        Check(!Object.ReferenceEquals(revision[0].Takes,lines[0].Takes),"takes copied");
        var reordered=ScreenplayParser.Parse("JAMIE: Hello there.\n\nALEX: Hello there.",null); Check(reordered[0].Id!=reordered[1].Id,"separate identical dialogue IDs");
        string duplicate="[id="+lines[0].Id+"] ALEX: First\n\n[id="+lines[0].Id+"] ALEX: Second";
        Reject(delegate { ScreenplayParser.Parse(duplicate,lines); },"duplicate IDs rejected");
        var exact=ScreenplayParser.Parse(source,lines);Check(exact[0].Id==lines[0].Id,"untagged exact match retains ID");
        string explicitNew=Guid.NewGuid().ToString("D");var tagged=ScreenplayParser.Parse("# Opening\nINT. ROOM - DAY\n[id="+explicitNew+"] ALEX: Hello there.",lines);Check(tagged[0].Id==explicitNew,"explicit new ID not overwritten by text match");
        var multiline=ScreenplayParser.Parse("ALEX\nA sentence\non two lines.\n",null);Check(multiline[0].Text=="A sentence on two lines.","multiline dialogue");
        Reject(delegate{ScreenplayParser.Parse("[id=bad] ALEX: hello",null);},"malformed identity tag");
    }
    private static void Phonetics()
    {
        var dictionary=new PronunciationDictionary();dictionary.Load(new StringReader("HELLO HH AH0 L OW1\nHELLO(2) HH EH0 L OW1"));
        Check(dictionary.Pronounce("hello","en-GB").Count==2,"alternative pronunciation");Check(dictionary.Pronounce("hello","fr").Count==0,"language boundary");
        var generator=new ScriptPhonemeGenerator(dictionary,new EnglishGraphemeProvider());var resource=generator.Generate("Hello, ship!","en",150,0.4,CancellationToken.None);
        Check(resource.Estimated && resource.Items[0].Confidence==0,"estimated provenance");Check(resource.Items[0].Symbol=="HH","dictionary lookup");
        Check(resource.Items.Exists(delegate(TimedPhoneme p){return p.Symbol=="SH";}),"grapheme digraph");Check(resource.Items[resource.Items.Count-1].Symbol=="SIL","trailing pause");
        var unknown=generator.Generate("bonjour","fr",150,0,CancellationToken.None);Check(unknown.Items[0].Symbol=="UNK","unsupported language remains unknown");
        var cancellation=new CancellationTokenSource();cancellation.Cancel();bool cancelled=false;try{generator.Generate("hello","en",150,0,cancellation.Token);}catch(OperationCanceledException){cancelled=true;}Check(cancelled,"script cancellation");cancellation.Dispose();
        var round=PerformanceResourceSerializer.ReadPhonemes(PerformanceResourceSerializer.WritePhonemes(resource));Check(round.Items.Count==resource.Items.Count,"phonetic roundtrip");
        round.Items[0].Confidence=Double.NaN;Reject(round.Validate,"NaN confidence");resource.Items[1].Start=0;Reject(resource.Validate,"overlapping alignment");
        var profile=VisemeProfile.CreateEnglish();profile.Validate();Check(profile.Resolve("P")=="Closed" && profile.Resolve("UW")=="Round","viseme mapping");Check(profile.Resolve("NOTAPHONE")=="Neutral","unknown viseme neutral");
        var profileRound=PerformanceResourceSerializer.ReadVisemes(PerformanceResourceSerializer.WriteVisemes(profile));Near(profileRound.Weight("P","lipClose"),1,0,"viseme roundtrip");
    }
    private static void Animation()
    {
        var curve=new FacialCurve { Channel="test" };curve.Keys.Add(new FacialKey {Time=0,Value=0,Interpolation=FacialInterpolation.Linear});curve.Keys.Add(new FacialKey {Time=1,Value=1});
        Near(curve.Evaluate(0.25),0.25,1e-10,"linear");curve.Keys[0].Interpolation=FacialInterpolation.Constant;Near(curve.Evaluate(0.5),0,0,"constant");
        curve.Keys[0].Interpolation=FacialInterpolation.SmoothStep;Near(curve.Evaluate(0.25),0.15625,1e-10,"smoothstep");curve.Keys[0].Interpolation=FacialInterpolation.Cubic;Near(curve.Evaluate(0.25),0.15625,1e-10,"Hermite");Near(curve.Evaluate(-1),0,0,"left endpoint");Near(curve.Evaluate(2),1,0,"right endpoint");
        var phones=new PhonemeResource();phones.Items.Add(new TimedPhoneme {Symbol="AA",Start=0.1,End=0.4});phones.Items.Add(new TimedPhoneme {Symbol="P",Start=0.4,End=0.6});
        foreach(int fps in new[]{24,25,30,48,50,60,120})
        {
            var animation=FacialAnimationGenerator.Generate(phones,fps,1,null);animation.Validate();Check(animation.Curves.Count==25,"generated channels "+fps);
            Check(animation.Evaluate("jawOpen",0.25)>0.5,"open vowel");Check(animation.Evaluate("lipClose",0.5)>0.95,"bilabial closure");Check(animation.Evaluate("jawOpen",0.5)<0.01,"closure constrains jaw");
            Near(animation.Evaluate("jawOpen",animation.Duration),0,0.00001,"neutral tail");
        }
        var first=FacialAnimationGenerator.Generate(phones,30,1,null);first.Curves[0].Manual=true;first.Curves[0].Keys[0].Value=0.123;
        var regenerated=FacialAnimationGenerator.Generate(phones,30,0.2,first);Near(regenerated.Curves[0].Keys[0].Value,0.123,0,"manual curve retained");Check(!Object.ReferenceEquals(first.Curves[0],regenerated.Curves[0]),"manual data ownership");
        var copy=PerformanceResourceSerializer.ReadAnimation(PerformanceResourceSerializer.WriteAnimation(regenerated));Check(copy.Curves[0].Manual,"manual flag roundtrip");
        copy.Curves[0].Keys[1].Time=copy.Curves[0].Keys[0].Time;Reject(copy.Validate,"duplicate key times");Reject(delegate{FacialAnimationGenerator.Generate(phones,29,1,null);},"unsupported fps");
        var unknown=new PhonemeResource();unknown.Items.Add(new TimedPhoneme{Symbol="BOGUS",Start=0,End=0.5});Near(FacialAnimationGenerator.Generate(unknown,30,1,null).Evaluate("jawOpen",0.25),0,0,"unknown articulation neutral");
        first.Curves[0].Keys[0].Time=-0.01;Reject(first.Validate,"negative key time");
    }
    private static void RigsAndExpressions()
    {
        var phones=new PhonemeResource();phones.Items.Add(new TimedPhoneme{Symbol="AA",Start=0,End=1});var animation=FacialAnimationGenerator.Generate(phones,30,1,null);
        var rig=new FacialRigProfile{Name="Test morph rig",TargetSystem="MorphTargets"};
        rig.Bindings.Add(new FacialRigBinding{Source="jawOpen",Target="Jaw",Scale=2,Maximum=0.75});rig.Bindings.Add(new FacialRigBinding{Source="jawOpen",Target="JawInverse",Invert=true,Scale=2,Offset=-1,Minimum=-1,Maximum=1});
        var targets=rig.Evaluate(animation,0.5);Near(targets["Jaw"],0.75,0,"rig constraint");Near(targets["JawInverse"],-0.7,0.0001,"rig inversion/calibration");
        Check(PerformanceResourceSerializer.ReadRig(PerformanceResourceSerializer.WriteRig(rig)).Bindings.Count==2,"rig roundtrip");
        rig.Bindings.Add(new FacialRigBinding{Source="lipClose",Target="Jaw"});Reject(rig.Validate,"duplicate rig target");rig.Bindings.RemoveAt(2);
        rig.Bindings[0].Scale=Double.PositiveInfinity;Reject(rig.Validate,"nonfinite calibration");
        double jaw=animation.Evaluate("jawOpen",0.5);
        foreach(FacialEmotion emotion in Enum.GetValues(typeof(FacialEmotion)))
        {
            ExpressionComposer.Apply(animation,new[]{new ExpressionLayer{Emotion=emotion,Intensity=0.8,Start=0,End=animation.Duration}});animation.Validate();Near(animation.Evaluate("jawOpen",0.5),jaw,0,"expression protects speech: "+emotion);
        }
        ExpressionComposer.Apply(animation,new[]{new ExpressionLayer{Emotion=FacialEmotion.Happy,Intensity=0.8,Start=0,End=animation.Duration},new ExpressionLayer{Emotion=FacialEmotion.Happy,Intensity=0.8,Start=0,End=animation.Duration}});
        Near(animation.Evaluate("cheekRaise",0.5),1,0,"expression layer saturation");Near(animation.Evaluate("cheekRaise",0),0,0,"expression transition onset");Near(animation.Evaluate("cheekRaise",animation.Duration),0,0,"expression neutral tail");
        var cheek=animation.Curves.Find(delegate(FacialCurve c){return c.Channel=="cheekRaise";});cheek.Manual=true;cheek.Keys[0].Value=0.123;
        ExpressionComposer.Apply(animation,new ExpressionLayer[0]);Near(animation.Evaluate("cheekRaise",0),0.123,0,"manual expression preserved");
        animation.Format="ofac";Check(PerformanceResourceSerializer.ReadAnimation(PerformanceResourceSerializer.WriteAnimation(animation)).Format=="ofac","facial layer resource roundtrip");
        Reject(delegate{ExpressionComposer.Apply(animation,new[]{new ExpressionLayer{Intensity=Double.NaN}});},"invalid expression envelope");
        Reject(delegate{PerformanceResourceSerializer.ReadRig("{}");},"missing rig envelope");Reject(delegate{PerformanceResourceSerializer.ReadVisemes("{}");},"missing viseme envelope");
    }
    private static void Serialization(string directory)
    {
        Directory.CreateDirectory(directory);var project=new DialogueProject();project.Lines=ScreenplayParser.Parse("ALEX: Hello.",null);project.Screenplay=ScreenplayParser.ToTaggedText(project.Lines);
        string file=Path.Combine(directory,"regression.odlg");DialogueProjectSerializer.Save(project,file);project.Name="Revised";DialogueProjectSerializer.Save(project,file);
        Check(File.Exists(file+".bak"),"atomic backup");Check(DialogueProjectSerializer.Load(file).Name=="Revised","project roundtrip");Check(DialogueProjectSerializer.Load(file+".bak").Name=="Untitled","backup retains previous document");
        Reject(delegate{DialogueProjectSerializer.Deserialize("{}");},"empty envelope");project.Version=2;Reject(delegate{DialogueProjectSerializer.Serialize(project);},"future version");project.Version=1;
        project.Lines[0].AudioPath="../outside.wav";Reject(delegate{DialogueProjectSerializer.Serialize(project);},"path traversal");project.Lines[0].AudioPath="C:/outside.wav";Reject(delegate{DialogueProjectSerializer.Serialize(project);},"absolute path");project.Lines[0].AudioPath="";
        project.Lines[0].Branches.Add(Guid.NewGuid().ToString());Reject(delegate{DialogueProjectSerializer.Serialize(project);},"dangling branch");project.Lines[0].Branches.Clear();
        project.Lines.Add(project.Lines[0]);Reject(delegate{DialogueProjectSerializer.Serialize(project);},"duplicate dialogue identity");
        Reject(delegate{PerformanceResourceSerializer.ReadAnimation("{}");},"empty animation envelope");
        Reject(delegate{DialogueProjectSerializer.Deserialize("{\"Format\":\"odlg\",\"Version\":1,\"Id\":\""+Guid.NewGuid()+"\",\"Lines\":[{}]}");},"missing nested identity");
    }
}

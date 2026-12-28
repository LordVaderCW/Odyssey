// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using UI=OdysseyLipSync.UI;
internal static class ThemePersistenceTests
{
    private static int assertions;
    private static void Check(bool value,string message){assertions++;if(!value)throw new Exception(message);}
    private static void Reject(Action action,string label)
    {
        var before=UI.OdysseyThemeManager.CaptureTheme();int revision=UI.OdysseyThemeManager.Revision;bool rejected=false;
        try{action();}catch(ArgumentException){rejected=true;}catch(FormatException){rejected=true;}catch(System.Xml.XmlException){rejected=true;}
        Check(rejected,label+" rejected");Check(UI.OdysseyThemeManager.Revision==revision,label+" preserves revision");
        Equal(before,UI.OdysseyThemeManager.CaptureTheme(),label+" preserves active theme");
    }
    private static void Equal(UI.OdysseyThemeDefinition a,UI.OdysseyThemeDefinition b,string label)
    {
        Check(a.Name==b.Name&&a.BasePreset==b.BasePreset&&a.Colors.Count==b.Colors.Count,label+" metadata");
        foreach(var role in a.Colors)Check(b.Colors.ContainsKey(role.Key)&&b.Colors[role.Key]==role.Value,label+" "+role.Key);
    }
    private static int Ink(Bitmap image,Color color,Rectangle bounds)
    {
        int count=0;for(int y=bounds.Top;y<bounds.Bottom;y++)for(int x=bounds.Left;x<bounds.Right;x++)
        {var pixel=image.GetPixel(x,y);if(pixel.A>200&&Math.Abs(pixel.R-color.R)+Math.Abs(pixel.G-color.G)+Math.Abs(pixel.B-color.B)<=6)count++;}
        return count;
    }
    private static void RevisionSemantics(UI.OdysseyThemeDefinition source)
    {
        var theme=source.Copy();UI.OdysseyThemeManager.ApplyTheme(theme);
        int revision=UI.OdysseyThemeManager.Revision;var palette=UI.OdysseyThemeManager.Palette;
        UI.OdysseyThemeManager.ApplyTheme(theme.Copy());
        Check(UI.OdysseyThemeManager.Revision==revision&&Object.ReferenceEquals(palette,UI.OdysseyThemeManager.Palette),"identical theme retains revision and palette identity");
        UI.OdysseyThemeManager.ApplyTheme(new UI.OdysseyThemeDefinition{Name=theme.Name,BasePreset=theme.BasePreset});
        Check(UI.OdysseyThemeManager.Revision==revision,"equivalent expanded base palette retains revision");
        theme.Colors["Text"]="#abcdef";UI.OdysseyThemeManager.ApplyTheme(theme);
        Check(UI.OdysseyThemeManager.Revision==++revision&&UI.OdysseyThemeManager.Palette.Text.ToArgb()==ColorTranslator.FromHtml("#ABCDEF").ToArgb(),"changed scalar role advances revision");
        theme.Colors["Text"]="#ABCDEF";UI.OdysseyThemeManager.ApplyTheme(theme);
        Check(UI.OdysseyThemeManager.Revision==revision,"hex normalization does not invalidate an unchanged palette");
        theme.Colors["PlotTracks[5]"]="#123456";UI.OdysseyThemeManager.ApplyTheme(theme);
        Check(UI.OdysseyThemeManager.Revision==++revision,"changed indexed role advances revision");
        theme.Name="Revision metadata regression";UI.OdysseyThemeManager.ApplyTheme(theme);
        Check(UI.OdysseyThemeManager.Revision==++revision&&UI.OdysseyThemeManager.Preset==theme.Name,"changed theme name publishes metadata");
        theme.BasePreset=theme.BasePreset=="Light"?"Dark":"Light";UI.OdysseyThemeManager.ApplyTheme(theme);
        Check(UI.OdysseyThemeManager.Revision==++revision&&UI.OdysseyThemeManager.BasePreset==theme.BasePreset,"changed base metadata publishes even with identical full color overrides");
        var malformed=theme.Copy();malformed.Colors["Text"]="invalid";
        Reject(delegate{UI.OdysseyThemeManager.ApplyTheme(malformed);},"invalid same-identity theme");
        UI.OdysseyThemeManager.ApplyTheme(source);
    }
    private static void ArtworkRoles(UI.OdysseyThemeDefinition source)
    {
        var theme=source.Copy();theme.Name="Artwork theme regression";theme.BasePreset="Light";theme.Colors["Icon"]="#20C040";theme.Colors["PlaybackFace"]="#D9C0E0";
        UI.OdysseyThemeManager.ApplyTheme(theme);var first=UI.OdysseyIconRegistry.Get("play",24);
        theme.Colors["Icon"]="#E02060";UI.OdysseyThemeManager.ApplyTheme(theme);var next=UI.OdysseyIconRegistry.Get("play",24);
        Check(!Object.ReferenceEquals(first,next)&&first.Width==24,"editing an existing theme refreshes procedural icon color without disposing shared images");
        using(var icon=new Bitmap(next))Check(Ink(icon,ColorTranslator.FromHtml("#E02060"),new Rectangle(0,0,24,24))>10,"procedural icon uses updated role");
        using(var button=new UI.OdysseyButton())using(var image=new Bitmap(64,48))
        {
            button.Size=image.Size;button.Text="";button.MediaPlaybackButton=true;button.PreserveImageColors=true;button.Image=UI.OdysseyIconRegistry.GetMedia("play",24);
            button.DrawToBitmap(image,new Rectangle(Point.Empty,image.Size));
            Check(image.GetPixel(4,4).ToArgb()==ColorTranslator.FromHtml("#D9C0E0").ToArgb(),"custom Light media face uses PlaybackFace");
            Check(Ink(image,ColorTranslator.FromHtml("#E02060"),new Rectangle(Point.Empty,image.Size))>10,"custom media glyph uses themed foreground while retaining alpha");
        }
        theme.BasePreset="Dark";theme.Colors["Panel"]="#292C31";theme.Colors["Text"]="#EDF1F5";theme.Colors["Navy"]="#0D304E";UI.OdysseyThemeManager.ApplyTheme(theme);
        using(var arrow=new Bitmap(UI.OdysseyIconRegistry.GetScrollbarComponent("Arrows","ArrowDown_Enabled")))
        {
            Check(Ink(arrow,ColorTranslator.FromHtml("#EDF1F5"),new Rectangle(48,48,160,160))>20,"custom Dark scrollbar arrow keeps Text-role contrast");
            Check(arrow.GetPixel(0,0).A==0,"custom component remap preserves transparency");
        }
    }
    public static int Run(string directory)
    {
        assertions=0;var previous=UI.OdysseyThemeManager.CaptureTheme();string oldDirectory=UI.OdysseyThemeManager.ThemeStorageDirectory;
        string root=Path.Combine(directory,"theme-persistence-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
        try
        {
            UI.OdysseyThemeManager.ThemeStorageDirectory=Path.Combine(root,"library");UI.OdysseyThemeManager.SetPreset("Light");
            var light=UI.OdysseyThemeManager.CaptureTheme();
            RevisionSemantics(light);
            foreach(var field in typeof(UI.OdysseyPalette).GetFields(BindingFlags.Instance|BindingFlags.Public))
            {
                if(field.FieldType==typeof(Color))Check(light.Colors.ContainsKey(field.Name),"captured scalar role "+field.Name);
                if(field.FieldType==typeof(Color[]))for(int i=0;i<((Color[])field.GetValue(UI.OdysseyThemeManager.Palette)).Length;i++)Check(light.Colors.ContainsKey(field.Name+"["+i+"]"),"captured indexed role "+field.Name+"["+i+"]");
            }
            Check(light.Colors.ContainsKey("MeshSurface")&&light.Colors.ContainsKey("PlotTracks[5]")&&light.Colors.ContainsKey("AutoKeyOn"),"all preview and workflow roles are editable");
            var custom=light.Copy();custom.Name="Ocean & dusk <custom> Ω";custom.BasePreset="Dark";int color=0x102030;
            foreach(string key in custom.Colors.Keys.ToArray()){custom.Colors[key]="#"+color.ToString("X6");color+=0x010203;}
            UI.OdysseyThemeManager.ApplyTheme(custom);Equal(custom,UI.OdysseyThemeManager.CaptureTheme(),"apply complete palette");
            custom.Colors["Text"]="#abcdef";Check(UI.OdysseyThemeManager.CaptureTheme().Colors["Text"]!="#ABCDEF","active state owns its palette");
            UI.OdysseyThemeManager.ApplyTheme(custom);custom=UI.OdysseyThemeManager.CaptureTheme();Check(custom.Colors["Text"]=="#ABCDEF","hex values normalize");
            string export=Path.Combine(root,"export.odml");UI.OdysseyThemeManager.SaveTheme(export,custom);Equal(custom,UI.OdysseyThemeManager.LoadTheme(export),"ODML round trip");
            Check(File.ReadAllText(export).Contains("version=\"1\"")&&File.ReadAllText(export).Contains("&amp;"),"versioned XML escapes theme names");
            UI.OdysseyThemeManager.SaveCustomTheme(custom);Check(UI.OdysseyThemeManager.ThemeNames().Contains(custom.Name),"stored theme discoverable");
            UI.OdysseyThemeManager.SavePreset(custom.Name);UI.OdysseyThemeManager.SetPreset("Light");UI.OdysseyThemeManager.LoadSettings();Equal(custom,UI.OdysseyThemeManager.CaptureTheme(),"startup reloads custom palette");
            custom.Colors["Panel"]="#314159";UI.OdysseyThemeManager.SaveCustomTheme(custom);Check(Directory.GetFiles(UI.OdysseyThemeManager.ThemeStorageDirectory,"*.odml").Length==1,"saving an existing name replaces its library entry");
            UI.OdysseyThemeManager.SetPreset(custom.Name.ToUpperInvariant());Equal(custom,UI.OdysseyThemeManager.CaptureTheme(),"saved names resolve without case sensitivity");
            var partial=new UI.OdysseyThemeDefinition{Name="Partial",BasePreset="Dark"};partial.Colors.Add("Text","#A1B2C3");UI.OdysseyThemeManager.ApplyTheme(partial);
            Check(UI.OdysseyThemeManager.Palette.Panel.ToArgb()==ColorTranslator.FromHtml("#292C31").ToArgb(),"partial definitions inherit the selected base");
            Check(UI.OdysseyThemeManager.Palette.Text.ToArgb()==ColorTranslator.FromHtml("#A1B2C3").ToArgb(),"partial overrides apply");
            ArtworkRoles(light);
            string valid=File.ReadAllText(export),bad=Path.Combine(root,"invalid.odml");
            string[] invalid={valid.Replace("version=\"1\"","version=\"2\""),valid.Replace("role=\"Text\"","role=\"UnknownRole\""),valid.Replace("#ABCDEF","#80ABCDEF"),valid.Replace("base=\"Dark\"","base=\"Unknown\""),valid.Replace("</Colors>","<Color role=\"Text\" value=\"#000000\" /></Colors>"),valid.Replace("<Colors>","<Colors unexpected=\"1\">"),valid.Replace("</Colors>","<Unknown /></Colors>"),"<!DOCTYPE OdysseyTheme [<!ENTITY x SYSTEM 'file:///not-read'>]><OdysseyTheme version=\"1\" name=\"x\" base=\"Light\"><Colors /></OdysseyTheme>",new string('x',65537),"<OdysseyTheme"};
            foreach(string xml in invalid){File.WriteAllText(bad,xml);Reject(delegate{UI.OdysseyThemeManager.LoadTheme(bad);},"invalid ODML");}
            var malformed=custom.Copy();malformed.Colors.Add("Tracks[6]","#123456");Reject(delegate{UI.OdysseyThemeManager.ApplyTheme(malformed);},"unknown indexed role");
            string original=File.ReadAllText(export);Reject(delegate{UI.OdysseyThemeManager.SaveTheme(export,malformed);},"invalid save");Check(File.ReadAllText(export)==original,"invalid save preserves existing file");
            var reserved=custom.Copy();reserved.Name="Dark";Reject(delegate{UI.OdysseyThemeManager.SaveCustomTheme(reserved);},"reserved builtin name");
            Reject(delegate{UI.OdysseyThemeManager.SetPreset("Missing theme");},"unknown theme selection");
            File.WriteAllText(Path.Combine(UI.OdysseyThemeManager.ThemeStorageDirectory,"theme.txt"),"Missing theme");UI.OdysseyThemeManager.LoadSettings();Check(UI.OdysseyThemeManager.Preset=="Light","invalid saved selection falls back to builtin Light");
            File.WriteAllText(Path.Combine(UI.OdysseyThemeManager.ThemeStorageDirectory,"bad.odml"),"broken");Check(UI.OdysseyThemeManager.ThemeNames().Contains(custom.Name),"malformed library entry does not hide valid themes");
            UI.OdysseyThemeManager.SetPreset("Slate");Check(UI.OdysseyThemeManager.Preset=="Dark","retired Slate setting migrates to Dark");
            Equal(light,light.Copy(),"definition copies preserve the complete palette");
        }
        finally{UI.OdysseyThemeManager.ThemeStorageDirectory=oldDirectory;UI.OdysseyThemeManager.ApplyTheme(previous);}
        return assertions;
    }
}

//using System;
//using System.IO;

//using Odyssey.Classes.Systems.PluginSystem;
//using Odyssey.Classes.Systems.ScriptSystem;

//public class PluginSystemExample
//{
//    public static void Run()
//    {
//        clsPluginManager manager =
//            new clsPluginManager(
//                @"C:\Odyssey\Plugins");

//        manager.ProgressChanged +=
//            delegate(
//                object sender,
//                clsPluginProgressEventArgs e)
//            {
//                Console.WriteLine(
//                    "{0}% - {1}",
//                    e.ProgressValue,
//                    e.Status);
//            };

//        manager.ReloadPlugins();

//        clsPluginDefinition decompiler =
//            manager.FindPluginForResource(
//                "ncs",
//                "decompile");

//        if (decompiler == null)
//        {
//            clsPluginDefinition availablePlugin =
//                manager.FindAvailablePluginById(
//                    "ncsdecomp");

//            if (availablePlugin == null)
//            {
//                throw new InvalidOperationException(
//                    "DeNCS is not listed in AvailablePlugins.xml.");
//            }

//            manager.InstallAvailablePlugin(
//                availablePlugin,
//                @"C:\Odyssey\Plugins\_Downloads",
//                @"C:\Program Files\7-Zip\7z.exe");
//        }

//        byte[] ncsData = File.ReadAllBytes(
//            @"C:\Odyssey\Resources\k_test.ncs");

//        clsNCSDecompileResult result =
//            clsNCS.Decompile(
//                manager,
//                ncsData,
//                "k_test.ncs",
//                "k_test",
//                0,
//                @"C:\Odyssey\Working\NCSDecompile",
//                delegate(clsPluginProgressEventArgs e)
//                {
//                    Console.WriteLine(e.ToString());
//                });

//        Console.WriteLine(result.SourceText);

//        result.SaveSource(
//            @"C:\Odyssey\Export\k_test.nss",
//            true);

//        result.DeleteWorkspace();
//    }
//}
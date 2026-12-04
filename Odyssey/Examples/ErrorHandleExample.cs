//using System;
//using System.IO;

//using Odyssey.Classes.Systems.ErrorSystem;

//namespace Odyssey.Classes.Systems.FileFormats
//{
//    public static class ResourceLoadingExample
//    {
//        public static byte[] LoadResource(
//            string filePath)
//        {
//            try
//            {
//                return File.ReadAllBytes(filePath);
//            }
//            catch (Exception exception)
//            {
//                clsErrorManager.ReportException(
//                    exception,
//                    "ResourceLoader",
//                    "LoadResource");

//                throw;
//            }
//        }
//    }
//}
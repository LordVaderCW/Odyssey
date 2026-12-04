// Odyssey SDK: ErrorHandleExample.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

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
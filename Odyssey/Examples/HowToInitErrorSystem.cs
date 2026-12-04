// Odyssey SDK: HowToInitErrorSystem.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

//using System;

//using Odyssey.Classes.Systems.ErrorSystem;

//public static class Program
//{
//    public static void Main()
//    {
//        clsErrorManager.Initialize(
//            true);

//        clsErrorManager.AutomaticLogging = true;

//        clsErrorManager.MaximumHistory = 100;

//        clsErrorManager.ErrorReported +=
//            OnErrorReported;

//        clsErrorManager.FatalErrorReported +=
//            OnFatalErrorReported;

//        try
//        {
//            RunApplication();
//        }
//        catch (Exception exception)
//        {
//            clsErrorManager.ReportException(
//                exception,
//                true,
//                false,
//                "Application",
//                "Main");

//            Environment.ExitCode = 1;
//        }
//        finally
//        {
//            clsErrorManager.ErrorReported -=
//                OnErrorReported;

//            clsErrorManager.FatalErrorReported -=
//                OnFatalErrorReported;

//            clsErrorManager.Shutdown();
//        }
//    }

//    private static void RunApplication()
//    {
//        Console.WriteLine(
//            "Odyssey initialised.");

//        // Application execution.
//    }

//    private static void OnErrorReported(
//        object sender,
//        ErrorReportEventArgs arguments)
//    {
//        Console.Error.WriteLine(
//            arguments.Report.DiagnosticText);
//    }

//    private static void OnFatalErrorReported(
//        object sender,
//        ErrorReportEventArgs arguments)
//    {
//        Console.Error.WriteLine(
//            "A fatal error was reported.");

//        Console.Error.WriteLine(
//            "Report ID: " +
//            arguments.Report.ReportID);

//        Console.Error.WriteLine(
//            "Log file: " +
//            arguments.Report.LogFilePath);
//    }
//}
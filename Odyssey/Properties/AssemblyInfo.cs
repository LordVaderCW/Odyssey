// Odyssey SDK: AssemblyInfo.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// General Information about an assembly is controlled through the following 
// set of attributes. Change these attribute values to modify the information
// associated with an assembly.
[assembly: AssemblyTitle("Odyssey")]
[assembly: AssemblyDescription("Odyssey SDK for KotOR and KotOR II resources. GNU GPL v3; see LICENSE and third-party notices.")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCompany("LordVaderCW")]
[assembly: AssemblyProduct("Odyssey")]
[assembly: AssemblyCopyright("Copyright © LordVaderCW 2026")]
[assembly: AssemblyTrademark("")]
[assembly: AssemblyCulture("")]

// Setting ComVisible to false makes the types in this assembly not visible 
// to COM components.  If you need to access a type in this assembly from 
// COM, set the ComVisible attribute to true on that type.
[assembly: ComVisible(false)]

// The following GUID is for the ID of the typelib if this project is exposed to COM
[assembly: Guid("e8f9d5ef-bdc1-4325-b358-b9fa56f0e0d5")]

// Version information for an assembly consists of the following four values:
//
//      Major Version
//      Minor Version 
//      Build Number
//      Revision
//
// You can specify all the values or you can default the Build and Revision Numbers 
// by using the '*' as shown below:
// [assembly: AssemblyVersion("1.0.*")]
[assembly: AssemblyVersion("1.3.10.0")]
[assembly: AssemblyFileVersion("1.3.10.0")]
// Odyssey exposes unsigned integer types and native binary
// resource structures that are not universally CLS-compliant.
[assembly: CLSCompliant(false)]

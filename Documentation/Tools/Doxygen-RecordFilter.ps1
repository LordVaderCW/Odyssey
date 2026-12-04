# Copyright (C) 2026 LordVaderCW
# SPDX-License-Identifier: GPL-3.0-only
# Licensed under GNU GPL version 3 only; see LICENSE. No warranty.
<#
.SYNOPSIS
Projects the managed client's positional record into class syntax for Doxygen 1.18.
.DESCRIPTION
Reads the real declaration and XML parameter comments. Writes only to stdout;
never changes the source file. Doxygen cannot parse positional record syntax.
The source browser displays this explicitly labelled documentation projection.
.PARAMETER SourcePath
The OdysseyResult.cs path supplied by Doxygen's input-filter mechanism.
#>
param([Parameter(Mandatory = $true)][string]$SourcePath)
$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = New-Object System.Text.UTF8Encoding($false)
$source = [IO.File]::ReadAllText($SourcePath)
$pattern = '(?ms)(?<docs>(?:^///[^\r\n]*\r?\n)+)public sealed record (?<name>OdysseyResult)\((?<parameters>[^)]*)\)\s*\{'
$match = [regex]::Match($source, $pattern)
if (-not $match.Success) { throw 'OdysseyResult record shape changed; update the Doxygen record projection.' }
$parameterList = $match.Groups['parameters'].Value
$parameterDocs = [regex]::Matches($match.Groups['docs'].Value, '(?m)^/// <param name="(?<name>\w+)">(?<text>.*?)</param>\r?$')
$descriptions = @{}
foreach ($doc in $parameterDocs) { $descriptions[$doc.Groups['name'].Value] = $doc.Groups['text'].Value }
$properties = New-Object 'System.Collections.Generic.List[string]'
foreach ($part in $parameterList.Split(',')) {
    $parameter = [regex]::Match($part.Trim(), '^(?<type>\w+)\s+(?<name>\w+)$')
    if (-not $parameter.Success) { throw 'Unsupported record parameter syntax; update the documentation projection.' }
    $name = $parameter.Groups['name'].Value
    $type = $parameter.Groups['type'].Value
    if (-not $descriptions.ContainsKey($name)) { throw ('Missing record parameter documentation: ' + $name) }
    $properties.Add('    /// <summary>' + $descriptions[$name] + '</summary>')
    $properties.Add('    /// <remarks>Positional record property with a public init accessor in the real source.</remarks>')
    $properties.Add('    public ' + $type + ' ' + $name + ' { get; }')
}
$summary = [regex]::Replace($match.Groups['docs'].Value, '(?m)^/// <param[^\r\n]*\r?\n', '')
$projection = @(
    '// DOCUMENTATION PROJECTION ONLY: the original OdysseyResult.cs declares a sealed C# record.',
    '// Constructor and positional properties below are derived from that record for Doxygen.',
    $summary.TrimEnd(),
    '/// <remarks>A sealed C# record represented as a class for Doxygen parsing. Compiler-generated equality, deconstruction and cloning members are not enumerated.</remarks>',
    'public sealed class OdysseyResult',
    '{',
    '    /// <summary>Initializes the positional result record.</summary>'
)
foreach ($doc in $parameterDocs) { $projection += '    ' + $doc.Value.TrimEnd() }
$projection += '    public OdysseyResult(' + $parameterList + ') {}'
$projection += $properties
$result = $source.Substring(0, $match.Index) + ($projection -join "`n") + $source.Substring($match.Index + $match.Length)
[Console]::Write($result)

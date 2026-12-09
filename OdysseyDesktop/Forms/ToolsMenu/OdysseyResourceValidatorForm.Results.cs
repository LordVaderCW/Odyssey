// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Linq;
using System.Windows.Forms;
using Odyssey.Classes.Systems.Diagnostics;

namespace OdysseyDesktop.Forms.ToolsMenu
{
    public partial class OdysseyResourceValidatorForm
    {
        private void ClearResults() { LastReport = null; reportXml = null; findings.Clear(); tvwDependencies.Nodes.Clear(); lvwDependencyDetails.Items.Clear(); prgValidationSummary.SelectedObject = null; RenderFindings(); RefreshQueue(); }
        private void BuildFindings()
        {
            findings.Clear(); tvwDependencies.Nodes.Clear();
            foreach (var item in LastReport.Items) {
                foreach (string text in item.Findings.Errors) findings.Add(new Finding { Item = item,Severity = "Error",Text = text,Rule = "Validation" });
                foreach (string text in item.Findings.Warnings) findings.Add(new Finding { Item = item,Severity = "Warning",Text = text,Rule = "Review" });
                foreach (string text in item.Findings.SkippedChecks) findings.Add(new Finding { Item = item,Severity = "Message",Text = "Not checked: "+text,Rule = "Coverage" });
                foreach (string text in item.Findings.Notes) findings.Add(new Finding { Item = item,Severity = "Message",Text = text,Rule = "Context" });
                foreach (string text in item.Findings.Checks) findings.Add(new Finding { Item = item,Severity = "Passed",Text = text,Rule = "Completed check" });
                if (item.Status == "Not attempted" || item.Status == "Cancelled" || item.Status == "Not checked") findings.Add(new Finding { Item = item,Severity = "Message",Text = item.Status,Rule = "Coverage" });
                if (item.Dependencies.Count > 0) { var node = new TreeNode(item.Resource.Name+" ("+item.Dependencies.Count+")") { Tag = item }; foreach (var d in item.Dependencies) node.Nodes.Add(new TreeNode(d.Name+" — "+d.Status) { Tag = item }); tvwDependencies.Nodes.Add(node); }
            }
            RenderFindings();
        }
        private void RenderFindings()
        {
            lvwValidationResults.BeginUpdate(); lvwValidationResults.Items.Clear();
            foreach (var row in findings.Where(r => r.Severity == "Error" ? tsbShowErrors.Checked : r.Severity == "Warning" ? tsbShowWarnings.Checked : r.Severity == "Passed" ? tsbShowPassed.Checked : tsbShowMessages.Checked).Take(10000)) lvwValidationResults.Items.Add(new ListViewItem(new[] { row.Severity,row.Rule == "Coverage" ? "NOT-CHECKED" : "",row.Item.Resource.Name,row.Text,row.Rule,row.Item.Resource.Path }) { Tag = row });
            lvwValidationResults.EndUpdate(); int errors = findings.Count(f => f.Severity == "Error"),warnings = findings.Count(f => f.Severity == "Warning"); tsbShowErrors.Text = "Errors ("+errors+")"; tsbShowWarnings.Text = "Warnings ("+warnings+")"; tsbShowMessages.Text = "Messages ("+findings.Count(f => f.Severity == "Message")+")"; tsbShowPassed.Text = "Checks passed ("+findings.Count(f => f.Severity == "Passed")+")"; stlErrorCount.Text = "Errors: "+errors; stlWarningCount.Text = "Warnings: "+warnings; stlPassedCount.Text = "Checked: "+(LastReport?.Items.Count(i => i.Status == "Checked") ?? 0); stlFailedCount.Text = "Failed: "+(LastReport?.Items.Count(i => i.Status == "Failed") ?? 0); if (findings.Count > 10000) Log("The findings list displays at most 10000 rows. Narrow the selection or export the report to review the remaining findings."); UpdateState();
        }
        private void ShowDependencies(ResourceValidationItem item) { tabDiagnostics.SelectedTab = tpgDependencies; foreach (TreeNode node in tvwDependencies.Nodes) if (ReferenceEquals(node.Tag,item)) { tvwDependencies.SelectedNode = node; node.Expand(); break; } RenderDependencyDetails(item); }
        private void RenderDependencyDetails(ResourceValidationItem item) { lvwDependencyDetails.Items.Clear(); if (item == null) return; foreach (var d in item.Dependencies) lvwDependencyDetails.Items.Add(new ListViewItem(new[] { d.Name,System.IO.Path.GetExtension(d.Name),d.Status,d.Source })); }
        private void CopyFindings(bool all) { var selected = all ? findings : lvwValidationResults.SelectedItems.Cast<ListViewItem>().Select(i => (Finding)i.Tag); var text = String.Join(Environment.NewLine,selected.Select(f => f.Severity+": "+f.Item.Resource.Name+": "+f.Text+" ["+f.Item.Resource.Path+"]")); if (text.Length > 8*1024*1024) throw new InvalidOperationException("Too many findings to copy. Narrow the selection."); if (text.Length > 0) Clipboard.SetText(text); }
    }
}

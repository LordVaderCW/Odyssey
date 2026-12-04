// C# 4 method-body statements; SDK namespaces are imported by the demo runner.
// Run with: sdk run "Demos\Creature.cs" "Demonstration Creature"
var creature = new clsUTCEditor(session.GameIndex);
creature.Tag = "OdysseyTerminalDemo";
creature.FirstName = args.Length == 0 ? "Demonstration Creature" : args[0];
session.Variables["creature"] = creature;
Console.WriteLine(creature.FullName + " (" + creature.Tag + ")");
Console.WriteLine("The editor is available as session.Variables[\"creature\"] in subsequent scripts.");
Console.WriteLine("No file was written. SDK validation:");
Console.WriteLine(creature.GetValidationInformation());

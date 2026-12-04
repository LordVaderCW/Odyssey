// First configure a game with: game set 1 "C:\Games\KotOR"
// Then: sdk run "Demos\InspectResource.cs" appearance 2da
if (args.Length != 2)
    throw new ArgumentException("Supply a resource name and extension.");
byte[] data = session.App.GetGameResource(session.GameIndex, args[0], args[1]);
if (data == null)
    throw new FileNotFoundException("Resource not found.");
Console.WriteLine(args[0] + "." + args[1] + ": " + data.Length + " bytes");
session.Variables["lastResource"] = data;

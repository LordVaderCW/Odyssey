// Calls the actual compiled SDK example library.
Console.WriteLine("UTI resource ID: " + FunctionLibrary.GetResourceTypeID("uti"));
Console.WriteLine("UTW resource ID: " + FunctionLibrary.GetResourceTypeID("utw"));
var maps = FunctionLibrary.CreateDefaultMapDatabase();
Console.WriteLine("Default maps: " + maps.Count);
session.Maps = maps;

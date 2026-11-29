using System;
using System.IO;
using System.Runtime.Loader;
var game = Environment.GetEnvironmentVariable("RIMWORLD_MANAGED_DIR") ?? @"D:\SteamLibrary\steamapps\common\RimWorld";
var harmonyPath = Environment.GetEnvironmentVariable("HARMONY_PATH") ?? Path.GetFullPath(Path.Combine(game,
    "../../workshop/content/294100/2009463077/1.7/Assemblies/0Harmony.dll"));
AssemblyLoadContext.Default.Resolving += (_, name) =>
{
    string path = name.Name == "HeadgearRules" ? Path.GetFullPath("1.7/Assemblies/HeadgearRules.dll") : Path.Combine(game, name.Name + ".dll");
    if (name.Name == "0Harmony") path = harmonyPath;
    return File.Exists(path) ? AssemblyLoadContext.Default.LoadFromAssemblyPath(path) : null;
};
try { IntegrationProbe.Run(args); }
catch (Exception error) { Console.Error.WriteLine(error); Environment.ExitCode = 1; }

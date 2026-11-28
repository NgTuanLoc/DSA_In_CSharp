using DSA;

// Runs one demo by name:  dotnet run --project src/DSA -- <name>   (no name runs the playground)
var name = args.Length > 0 ? args[0] : "playground";

if (!Demos.All.TryGetValue(name, out var run))
{
    Console.WriteLine($"Unknown demo '{name}'. Available: {string.Join(", ", Demos.All.Keys)}");
    return 1;
}

run();
return 0;

using EasyRegistry;

Console.Write("=== Select root key ===\n1 - HKCU\n2 - HKLM\n3 - HKU\n4 - HKCR\n5 - HKCC\n6 - custom\n> ");
string? inputKey = Console.ReadLine();

string keyPath = inputKey switch
{
    "1" => "HKCU",
    "2" => "HKLM",
    "3" => "HKU",
    "4" => "HKCR",
    "5" => "HKCC",
    "6" => Console.ReadLine()!,
    _ => throw new NotImplementedException()
};

RegistryKey key = RegistryKey.FromPath(keyPath);

Console.Write("=== Select command ===\n1 - get entities\n2 - get all entities\n3 - get subkeys\n4 - get values\n> ");

string? inputCommand = Console.ReadLine();

if (inputCommand == "1")
{
    foreach (var en in key.GetEntities()) Console.WriteLine(en);
}
else if (inputCommand == "2")
{
    foreach (var en in key.GetEntitiesRecursive()) Console.WriteLine(en);
}
else if (inputCommand == "3")
{
    foreach (var en in key.GetSubKeys()) Console.WriteLine(en);
}
else if (inputCommand == "4")
{
    foreach (var en in key.GetValues()) Console.WriteLine(en);
}
else throw new NotImplementedException();

Console.WriteLine("=== End ===");
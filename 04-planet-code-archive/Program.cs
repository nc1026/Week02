string[] planetCodes = { "ORION-4", "KAPPA-9", "LYRA-2", "NOVA-7", "VEGA-3" };
bool found = false;

Console.WriteLine($"Lengde: {planetCodes.Length}");
Console.WriteLine($"Første: {planetCodes.FirstOrDefault()}");
Console.WriteLine($"FørsteMedIndex: {planetCodes[0]}");
Console.WriteLine($"Siste: {planetCodes.LastOrDefault()}");
Console.WriteLine($"SisteMedIndex: {planetCodes[planetCodes.Length -1]}");

for (int i = 0; i < planetCodes.Length - 1; i++)
{
    if (planetCodes[i] == "KAPPA-9")
    {
        found = true;
    }
}

Console.WriteLine($"Found KAPPA-9: {found}");

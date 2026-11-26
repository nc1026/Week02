List<string> crew = new List<string> { "Bex", "Ivo", "Nia" };

crew.Add("Mira");
crew.Add("Sol");
if (crew.Contains("Bex"))
{
    crew.Remove("Bex");
}

Console.WriteLine($"Crew count: {crew.Count}");

foreach (var navn in crew)
{
    Console.WriteLine(navn);
}
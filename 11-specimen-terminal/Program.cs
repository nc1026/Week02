List<string> specimens = new List<string>();

while (true)
{
    Console.Write("Command (ADD/REMOVE/LIST/COUNT/QUIT): ");
    string? command = Console.ReadLine();

    if (command == "ADD")
    {
        Console.Write("Input specimen to add: ");
        string specimen = Console.ReadLine();
        if (!specimens.Contains(specimen))
        {
            specimens.Add(specimen);
        }
    }
    else if (command == "REMOVE")
    {
        Console.Write("Input specimen to remove: ");
        string specimen = Console.ReadLine();
        if (specimens.Contains(specimen))
        {
            specimens.Remove(specimen);
        }
    }
    else if (command == "LIST")
    {
        Console.WriteLine("List:");

        for (int i = 0; i < specimens.Count; i++)
        {
            Console.WriteLine(specimens[i]);
        }
    }
    else if (command == "COUNT")
    {
        Console.WriteLine($"Count: {specimens.Count()}");
    }
    else if (command == "QUIT")
    {
        break;
    }
    else
    {
        Console.WriteLine("Invalid input!");
    }
}

string? input = "start";

/*while (input != "EXIT")
{
    Console.Write("Command: ");
    input = Console.ReadLine();

    if (input != "EXIT" && !string.IsNullOrWhiteSpace(input))
    {
        Console.WriteLine();
        Console.WriteLine("Received:");
        Console.WriteLine(input);
    }
}*/

while (true)
{
    Console.Write("Command: ");
    input = Console.ReadLine();

    if (input == "EXIT")
    {
        break;
    }

    Console.WriteLine();
    Console.WriteLine("Received:");
    Console.WriteLine(input);
}


Console.WriteLine("Receiver stopped.");

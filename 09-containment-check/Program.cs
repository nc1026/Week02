Tester(10, 6, 4);
Tester(10, 6, 5);
Tester(10, 0, 10);

static void Tester(int capacity, int occupied, int incoming)
{
    Console.WriteLine($"Input: Capacity {capacity}, Occupied {occupied}, Incoming {incoming}");
    
    bool accepted = CanContain(capacity, occupied, incoming);

    if (accepted)
    {
        Console.WriteLine("ACCEPTED");
    }
    else
    {
        Console.WriteLine("REJECTED");
    }
}

static bool CanContain(int capacity, int occupied, int incoming)
{
    if (occupied + incoming <= capacity)
    {
        return true;
    }
    else
    {
        return false;
    }
}

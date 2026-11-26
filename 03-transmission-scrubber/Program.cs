string transmission = "AX?19??Q";
int markerCount = 0;
List<int> markers = new List<int>();

// TODO: Bruk for og transmission[i].

for (int i = 0; i < transmission.Length -1; i++)
{
    if (transmission[i] == '?')
    {
        markerCount++;
        markers.Add(i+1);
    }
}

string markerPositions = string.Join(", ", markers);

Console.WriteLine($"Marker count: {markerCount}");
Console.WriteLine($"Marker positions: {markerPositions}");

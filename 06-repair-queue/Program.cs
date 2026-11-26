List<string> repairs = new List<string>
{
    "Replace antenna",
    "CANCELLED: Paint corridor",
    "Seal cargo hatch",
    "Recalibrate sensor",
    "CANCELLED: Move storage crate"
};

int jobNumber = 1;

for (int i = 0; i < repairs.Count; i++)
{
    if (!repairs[i].StartsWith("CANCELLED"))
    {
        repairs[i] = $"Job {jobNumber}: {repairs[i]}";
        jobNumber++;

        Console.WriteLine(repairs[i]);
    }
}
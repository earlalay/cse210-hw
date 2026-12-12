using System;

class Program
{
    static void Main(string[] args)
    {
        Activity running = new Running("03 Nov 2022", 40, 5);
        Activity stationaryBicycle = new StationaryBicycle("22 May 2026", 20, 2.7);
        Activity swimming = new Swimming("16 Jan 2023", 48, 14);

        List<Activity> activities = new List<Activity>{running, stationaryBicycle, swimming};

        foreach (Activity activity in activities)
        {
            string summary = activity.GetSummary();
            Console.WriteLine(summary);
        }
    }
}
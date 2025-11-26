public class Motorcycle : Vehicle
{
    // Unique field for Motorcycle
    public bool HasCarrier { get; set; }

    // Override DisplayInfo to show Motorcycle-specific details
    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Has Carrier: {HasCarrier}");
    }
}

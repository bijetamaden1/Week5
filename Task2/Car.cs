public class Car : Vehicle
{
    // Unique field for Car
    public int Seats { get; set; }

    // Override DisplayInfo to show Car-specific details
    public override void DisplayInfo()
    {
        base.DisplayInfo();  // Reuse base class display
        Console.WriteLine($"Seats: {Seats}");
    }
}

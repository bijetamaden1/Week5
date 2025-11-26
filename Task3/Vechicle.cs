public class Vehicle
{
    // Common properties for all vehicles
    public string Brand { get; set; }
    public int Speed { get; set; }

    // Method to start the vehicle
    public void Start()
    {
        Console.WriteLine($"{Brand} is starting...");
    }

    // Method to stop the vehicle
    public void Stop()
    {
        Console.WriteLine($"{Brand} is stopping...");
    }

    // Virtual method so derived classes can override it
    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Brand: {Brand}");
        Console.WriteLine($"Speed: {Speed} km/h");
    }
}

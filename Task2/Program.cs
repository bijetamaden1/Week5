using System;

class Program
{
    static void Main(string[] args)
    {
        // Creating a Car object
        Car myCar = new Car()
        {
            Brand = "Toyota",
            Speed = 180,
            Seats = 5
        };

        // Creating a Motorcycle object
        Motorcycle myBike = new Motorcycle()
        {
            Brand = "Honda",
            Speed = 120,
            HasCarrier = true
        };

        // Demonstrating code reusability
        Console.WriteLine("=== Car Information ===");
        myCar.Start();
        myCar.DisplayInfo();
        myCar.Stop();

        Console.WriteLine("\n=== Motorcycle Information ===");
        myBike.Start();
        myBike.DisplayInfo();
        myBike.Stop();

        Console.ReadLine();
    }
}

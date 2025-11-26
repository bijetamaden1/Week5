using System;

class Program
{
    static void Main(string[] args)
    {
        // Creating Car object
        Vehicle car = new Car();
        car.Display();
        car.StartEngine();
        car.StopEngine();

        Console.WriteLine();

        // Creating Bike object
        Vehicle bike = new Bike();
        bike.Display();
        bike.StartEngine();
        bike.StopEngine();

        Console.ReadLine();
    }
}

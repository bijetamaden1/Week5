using System;

class Program
{
    static void Main(string[] args)
    {
        // Create store
        ElectronicsStore store = new ElectronicsStore();

        // Create devices
        Laptop myLaptop = new Laptop("Dell", 1200);
        Smartphone myPhone = new Smartphone("Samsung", 800);

        // Add devices to store
        store.AddDevice(myLaptop);
        store.AddDevice(myPhone);

        // Show all device details and child-specific behavior
        store.ShowAllDeviceDetails();

        Console.ReadLine();
    }
}

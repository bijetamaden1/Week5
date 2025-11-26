using System;

class Teacher
{
    public string Name { get; set; }

    public virtual void Teaching()
    {
        Console.WriteLine("Teacher teaches in English");
    }

    // Method that cannot be overridden
    public sealed void SalaryInfo()
    {
        Console.WriteLine("Teacher has a fixed salary.");
    }
}

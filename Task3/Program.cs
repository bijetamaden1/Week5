using System;

class Program
{
    static void Main(string[] args)
    {
        // -------- Printer Overloading Calls --------
        Printer printer = new Printer();
        printer.Print("Hello World");
        printer.Print(123);
        printer.Print("Repeated Message", 3);

        Console.WriteLine();

        // -------- Teacher Inheritance Demo --------
        Teacher nepaliTeacher = new NepaliTeacher();
        nepaliTeacher.Name = "Mr. Sharma";
        Console.WriteLine("Name: " + nepaliTeacher.Name);
        nepaliTeacher.Teaching();
        nepaliTeacher.SalaryInfo();

        Console.WriteLine();

        Teacher englishTeacher = new EnglishTeacher();
        englishTeacher.Name = "Mrs. Smith";
        Console.WriteLine("Name: " + englishTeacher.Name);
        englishTeacher.Teaching(); // uses base class implementation
        englishTeacher.SalaryInfo();

        Console.ReadLine();
    }
}

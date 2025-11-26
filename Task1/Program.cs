using System;

class Program
{
    static void Main(string[] args)
    {
        // Create a bank account object with an initial balance
        BankAccount myAccount = new BankAccount("ACC12345", 5000);

        // Show account number
        Console.WriteLine("Account Number: " + myAccount.AccountNumber);

        // Deposit some amount
        myAccount.Deposit(1500);

        // Withdraw some amount
        myAccount.Withdraw(1000);

        // Display the remaining balance
        Console.WriteLine("Remaining Balance: " + myAccount.GetBalance());

        Console.ReadLine();
    }
}

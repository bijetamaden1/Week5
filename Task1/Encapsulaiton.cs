public class BankAccount
{
    // Private fields to store account number and balance internally
    private string accountNumber;
    private double balance;

    // Public property to expose the account number (only readable)
    public string AccountNumber
    {
        get { return accountNumber; }
    }

    // Public property to read the balance.
    // The setter is private because no one should directly change balance from outside.
    private double Balance
    {
        get { return balance; }
        set
        {
            // Avoid assigning negative or zero balance
            if (value > 0)
            {
                balance = value;
            }
            else
            {
                Console.WriteLine("Balance cannot be zero or negative.");
            }
        }
    }

    // Constructor to initialize the account with an account number and initial balance
    public BankAccount(string accNumber, double initialBalance)
    {
        accountNumber = accNumber;
        Balance = initialBalance;  // this will go through validation
    }

    // Method to deposit money into the account
    public void Deposit(double amount)
    {
        if (amount > 0)
        {
            balance += amount;
            Console.WriteLine($"Successfully deposited: {amount}");
        }
        else
        {
            Console.WriteLine("Deposit amount must be greater than zero.");
        }
    }

    // Method to withdraw money from the account
    public void Withdraw(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Withdrawal amount must be greater than zero.");
        }
        else if (amount > balance)
        {
            Console.WriteLine("You don't have enough balance for this withdrawal.");
        }
        else
        {
            balance -= amount;
            Console.WriteLine($"Successfully withdrawn: {amount}");
        }
    }

    // Public method to get the current balance safely
    public double GetBalance()
    {
        return balance;
    }
}

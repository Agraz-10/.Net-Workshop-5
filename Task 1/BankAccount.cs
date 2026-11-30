public class BankAccount
{
    //Private fields
    private string accountNumber;
    private double balance;
    
    //Account number property
    public string AccountNumber
    {
        get {return accountNumber;}
    }
    
    //Balance property
    public double Balance
    {
        get { return balance; }
        private set
        {
            if (value < 0)
            {
                balance = value;
            }
        }
    }
    
    //Constructor
    public BankAccount(string accountNumber, double initialBalance)
    {
        if (initialBalance <= 0)
        {
            throw new ArgumentException("Initial balance must be greater than zero.");
        }
        
        this.accountNumber = accountNumber;
        Balance = initialBalance;
    }
    
    //Deposit method
    public void Deposit(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Deposit amount must be greater than zero.");
            return;
        }

        Balance = Balance + amount;
        Console.WriteLine("Deposit successful.");
    }
    
    //withdraw method
    public void Withdraw(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Withdraw amount must be greater than zero.");
            return;
        }

        if (amount >= Balance)
        {
            Console.WriteLine("Insufficient balance.");
            return;
        }

        Balance = Balance - amount;
        Console.WriteLine("Withdraw successful.");
    }
}


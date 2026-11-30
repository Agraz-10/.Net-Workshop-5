public class Program
{
    public static void Main(String[] args)
    {
        //Create bank account object
        BankAccount account = new BankAccount("101", 1000);
        
        //Display account details
        Console.WriteLine("Account Number: " + account.AccountNumber);
        Console.WriteLine("Balance: " + account.Balance);
        
        //Deposit money
        Console.WriteLine("\nDepositing 500....");
        account.Deposit(500);
        
        //Withdraw money
        Console.WriteLine("\nWithdrawing 300...");
        account.Withdraw(300);
        
        // Display remaining balance
        Console.WriteLine("\nRemaining Balance: " + account.Balance);
    }
}
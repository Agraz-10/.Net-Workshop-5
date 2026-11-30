public class Printer
{
    //print a message
    public void Print(string message)
    {
        Console.WriteLine(message);
    }
    
    //print a number
    public void Print(int number)
    {
        Console.WriteLine(number);
    }
    
    //print a message multiple times
    public void Print(string message, int count)
    {
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine(message);
        }
    }
}
public class Smartphone : ElectronicDevice
{
    // Constructor
    public Smartphone(string brand, double price) : base(brand, price)
    {
    }

    // Enable smartphone camera
    public void EnableCamera()
    {
        Console.WriteLine("Smartphone camera is enabled.");
    }

    // Display smartphone information
    public override void ShowInfo()
    {
        Console.WriteLine("Smartphone Details:");
        Console.WriteLine("Brand: " + Brand);
        Console.WriteLine("Price: " + Price);
    }
}
public class Laptop : ElectronicDevice
{
    // Constructor
    public Laptop(string brand, double price) : base(brand, price)
    {
    }

    // Turn on laptop battery
    public void TurnOnBattery()
    {
        Console.WriteLine("Laptop battery is turned on.");
    }

    // Display laptop information
    public override void ShowInfo()
    {
        Console.WriteLine("Laptop Details:");
        Console.WriteLine("Brand: " + Brand);
        Console.WriteLine("Price: " + Price);
    }
}
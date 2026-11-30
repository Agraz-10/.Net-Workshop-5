public class Bike : Vehicle
{
    // Start bike engine
    public override void StartEngine()
    {
        Console.WriteLine("Bike engine started.");
    }

    // Stop bike engine
    public override void StopEngine()
    {
        Console.WriteLine("Bike engine stopped.");
    }
}
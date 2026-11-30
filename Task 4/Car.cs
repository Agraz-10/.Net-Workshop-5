public class Car : Vehicle
{
    // Start car engine
    public override void StartEngine()
    {
        Console.WriteLine("Car engine started.");
    }

    // Stop car engine
    public override void StopEngine()
    {
        Console.WriteLine("Car engine stopped.");
    }
}
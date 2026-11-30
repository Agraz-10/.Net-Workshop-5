public class Motorcycle : Vehicle
{
    // Motorcycle property
    public int CC { get; set; }

    // Override display method
    public override void DisplayInfo()
    {
        Console.WriteLine("Motorcycle Details:");
        base.DisplayInfo();
        Console.WriteLine("CC: " + CC);
    }
}
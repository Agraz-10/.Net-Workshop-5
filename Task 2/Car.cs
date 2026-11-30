public class Car : Vehicle
{
    //Car property
    public int Seats {get; set;}
    
    //Override display method
    public override void DisplayInfo()
    {
        Console.WriteLine("Car Details");
        base.DisplayInfo();
        Console.WriteLine("Seats: " + Seats);
    }
}
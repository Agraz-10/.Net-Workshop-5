public class Program
{
    public static void Main(string[] args)
    {
        // Create car object
        Car car = new Car();

        Console.WriteLine("Car Details:");
        car.Display();
        car.StartEngine();
        car.StopEngine();

        Console.WriteLine();

        // Create bike object
        Bike bike = new Bike();

        Console.WriteLine("Bike Details:");
        bike.Display();
        bike.StartEngine();
        bike.StopEngine();
    }
}
public class Program
{
    public static void Main(String[] args)
    {
        //create car object
        Car car = new Car();

        car.Brand = "Tata";
        car.Speed = 180;
        car.Seats = 5;
        
        //create motercycle object
        Motorcycle motorcycle  = new Motorcycle();
        
        motorcycle.Brand = "Honda";
        motorcycle.Speed = 120;
        motorcycle.CC = 180;
        
        //car methods 
        car.Start();
        car.Stop();
        car.DisplayInfo();
        
        //Motorcycle methods
        motorcycle.Start();
        motorcycle.Stop();
        motorcycle.DisplayInfo();
    }
}
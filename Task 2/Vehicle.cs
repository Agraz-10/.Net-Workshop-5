public class Vehicle
{
    //properties
    public string Brand { get; set; }
    public int Speed { get; set; }
    
    //Start method
    public void Start()
    {
        Console.WriteLine(Brand + " is starting.");
    }
    
    //Stop method
    public void Stop()
    {
        Console.WriteLine(Brand + " is stopping.");
    }
    
    //Displaying vehicle information
    public virtual void DisplayInfo()
    {
        Console.WriteLine("Brand: " + Brand);
        Console.WriteLine("Speed: " + Speed + " km/h");
    }
}
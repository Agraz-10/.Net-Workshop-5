public class Program
{
    public static void Main(string[] args)
    {
        // Create store object
        ElectronicsStore store = new ElectronicsStore();

        // Create laptop and smartphone objects
        Laptop laptop = new Laptop("Dell", 85000);
        Smartphone smartphone = new Smartphone("Samsung", 45000);

        // Add devices to store
        store.AddDevice(laptop);
        store.AddDevice(smartphone);

        Console.WriteLine("\nAll Device Details:");
        Console.WriteLine("--------------------");

        // Display all devices
        store.ShowAllDeviceDetails();
    }
}
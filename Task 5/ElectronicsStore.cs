public class ElectronicsStore
{
    // List of electronic devices
    private List<ElectronicDevice> devices = new List<ElectronicDevice>();

    // Add device
    public void AddDevice(ElectronicDevice device)
    {
        devices.Add(device);
        Console.WriteLine("Device added successfully.");
    }

    // Remove device
    public void RemoveDevice(ElectronicDevice device)
    {
        devices.Remove(device);
        Console.WriteLine("Device removed successfully.");
    }

    // Display all device details
    public void ShowAllDeviceDetails()
    {
        foreach (ElectronicDevice device in devices)
        {
            device.ShowInfo();

            // Downcasting to Laptop
            if (device is Laptop laptop)
            {
                laptop.TurnOnBattery();
            }

            // Downcasting to Smartphone
            else if (device is Smartphone smartphone)
            {
                smartphone.EnableCamera();
            }

            Console.WriteLine();
        }
    }
}
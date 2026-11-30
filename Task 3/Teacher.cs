public class Teacher
{
    // Property
    public string Name { get; set; } = "";

    // Teaching method
    public virtual void Teaching()
    {
        Console.WriteLine("Teacher teaches in English");
    }

    // Salary method
    public void SalaryInfo()
    {
        Console.WriteLine("Teacher salary information");
    }
}
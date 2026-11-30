public class Program
{
    public static void Main(string[] args)
    {
        // Part 1: Method overloading
        Printer printer = new Printer();

        printer.Print("Hello World!");
        printer.Print(100);
        printer.Print("Welcome to C#", 3);

        Console.WriteLine("\n--------------------");

        // Part 2: Method overriding
        NepaliTeacher nepaliTeacher = new NepaliTeacher();
        nepaliTeacher.Name = "Agraz";

        EnglishTeacher englishTeacher = new EnglishTeacher();
        englishTeacher.Name = "Albert";

        Console.WriteLine("\nNepali Teacher:");
        Console.WriteLine("Name: " + nepaliTeacher.Name);
        nepaliTeacher.Teaching();
        nepaliTeacher.SalaryInfo();

        Console.WriteLine("\nEnglish Teacher:");
        Console.WriteLine("Name: " + englishTeacher.Name);
        englishTeacher.Teaching();
        englishTeacher.SalaryInfo();
    }
}
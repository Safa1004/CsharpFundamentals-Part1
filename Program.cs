namespace CsharpFundamentals_Part1;

class Program
{
    static void Main(string[] args)
    {
       /* //TASK 1
        // Declaring variables with 4 different data types
        string name = "Safa";
        int age = 21;
        double height = 1.59;
        bool Is_A_Student = true;
        // Printing them as a formatted info card
        Console.WriteLine($"Name:{name}");
        Console.WriteLine($"Age:{age}");
        Console.WriteLine($"Height:{height}cm");
        Console.WriteLine($"Student:{Is_A_Student}");
        */
       ////////////////////////////////////////////////////////
       
       //TASK 2
       // Ask user for length
       Console.Write("Enter the length of the regtangle: ");
       double length = double.Parse(Console.ReadLine());
       // Ask user for width
       Console.Write("Enter the width of the regtangle: ");
       double width = double.Parse(Console.ReadLine());
       //cal
       double area = length * width;
       double perimeter = (length + width) * 2;
       
       // printing the output
       Console.WriteLine($"Area: {area}");
       Console.WriteLine($"Perimeter: {perimeter}");
       
       


    }
}
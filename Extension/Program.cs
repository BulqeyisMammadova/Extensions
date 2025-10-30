using Extension.Models;

namespace Extension;

public class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Number Method");
        Console.Write("Enter number:");
        int number = int.Parse(Console.ReadLine());
        Console.WriteLine($"IsOdd -> {number.IsOdd()}");
        Console.WriteLine($"IsEven -> {number.IsEven()}");


        Console.WriteLine("\n String Method");
        Console.Write("Enter text:");
        string text = Console.ReadLine();
        Console.WriteLine($"HasDigit -> {text.HasDigit()}");



        Console.WriteLine("\nCheck PassWord");
        Console.Write("\nEnter password: ");
        string password = Console.ReadLine();
    restart1:

        if (!password.CheckPassword())
        {
            Console.WriteLine("Try again");
            password = Console.ReadLine();
            goto restart1;
        }
        Console.WriteLine(password.CheckPassword());



        Console.WriteLine("\nCapitalize Method");
        Console.Write("Enter sentence: ");
        string word = Console.ReadLine();
        Console.WriteLine($"Capitalize -> {word.Capitalize()}");



        Console.WriteLine("\nSUBSTRING");
        Console.Write("Enter sentence:");
        string text2 = Console.ReadLine();
        Console.Write("Enter index: ");
        int index = int.Parse(Console.ReadLine());
        Console.Write("Enter Length: ");
        int length = int.Parse(Console.ReadLine());
    restart2:
        if(length> text2.Length)
        {
            Console.WriteLine("Length is not greate text2.Length");
            length = int.Parse(Console.ReadLine());
            goto restart2;
        }
        Console.WriteLine($"Result -> {text2.Substring(index, length)}");






        Console.WriteLine("\nCONTAINS ");
        Console.Write("Enter sentence:");
        string mainText = Console.ReadLine();
        Console.Write("Enter character:");
        string value = Console.ReadLine();
        Console.WriteLine($"ContainsCustom -> {mainText.Contains(value)}");



        Console.WriteLine("\nEND");
    }
}

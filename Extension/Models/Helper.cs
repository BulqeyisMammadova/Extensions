using System.Runtime.CompilerServices;

namespace Extension.Models;

public static class Helper
{
   public static bool IsOdd(this int num)
    {
        if (num % 2 != 0) return true;
        return false;
    }

   public static bool IsEven(this int num)
    {
        if(num %2 ==0) return true;
        return false;
    }

   public static bool HasDigit(this string character)
    {
       return character.Any(char.IsDigit);
    }

    public static bool CheckPassword(this string password)
    {
        if (password.Length < 8) { Console.WriteLine("PassWord is greate eight"); return false; }
        if (!password.Any(char.IsDigit)) { Console.WriteLine("At least one digit"); return false; }
        if (!password.Any(char.IsLower)) {Console.WriteLine("At least one lower letter"); return false; }
        if (!password.Any(char.IsUpper)){ Console.WriteLine("At least one upper letter"); return false; }
        return true;
    }

    public static string Capitalize(this string letterCapitalize)
    {
        string newWord = "";
        newWord += char.ToUpper(letterCapitalize[0]);
        for (int i = 1; i < letterCapitalize.Length; i++)
        {
            newWord += char.ToLower(letterCapitalize[i]);
        }
        return newWord;
    }

    public static string Substring(this string text,int index)
    {
        return text.Substring(index);
    }
    public static string Substring(this string text, int index, int length)
    {
        return text.Substring(index, length);
    }

    public static bool Contains(this string text, string value)
    {
        return text.Contains(value);

    }

}

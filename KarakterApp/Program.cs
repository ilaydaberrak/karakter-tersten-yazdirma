using System;
using System.Runtime.InteropServices;
class Program
{
    static void Main()
    {
        Console.Write("Bir metin girin:");
        string? input = Console.ReadLine();

        if (string.IsNullOrEmpty(input))
        {
            Console.WriteLine("Metin boş olamaz.");
            return;
        }
        char[] chars = input.ToCharArray();

        //yan yana karakterleri yer değiştirme
        for (int i = 0; i < chars.Length - 1; i += 2)
        {
            char temp = chars[i];
            chars[i] = chars[i + 1];
            chars[i + 1] = temp;
        }

        string result = new string(chars);
        Console.WriteLine("Sonuç:" + result);
    }
}
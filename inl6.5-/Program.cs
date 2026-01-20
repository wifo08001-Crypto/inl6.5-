using System;
namespace inl6._5
{
    class Program
    {
        static string längst(string sträng1, string sträng2)
        {
            if (sträng1.Length >= sträng2.Length)
            {
                return sträng1;
            }
            else
            {
                return sträng2;
            }
        }
        static int längstast(int tal1, int tal2)
        {
            if (tal1 > tal2)
            {
                return tal1;
            }
            else
            {
                return tal2;
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Skriv två strängar som du vill jämföra");
            string jsträng1 = Console.ReadLine();
            string jsträng2 = Console.ReadLine();
            Console.WriteLine($"Den längsta är {längst(jsträng1, jsträng2)}");
            Console.WriteLine("Skriv två heltal som du vill jämföra");
            int num1 = int.Parse(Console.ReadLine());
            int num2 = int.Parse(Console.ReadLine());
            Console.WriteLine($"Det största heltalet är {längstast(num1, num2)}");
        }
    }
}
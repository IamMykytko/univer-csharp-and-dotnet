// Записати таблицю факторіалів перших n чисел у файл Factorial.txt

using System.Numerics;

namespace Task4
{
    internal class Program
    {
        const string FileName = @"D:\Factorial.txt";

        static void Main(string[] args)
        {
            Console.Write("n = ");
            var n = Convert.ToInt32(Console.ReadLine());
            var list = new List<string>();
            BigInteger val = 1;
            for (int i = 1; i <= n; i++)
            {
                val *= i;
                list.Add($"{i}! = {val}");
            }
            File.WriteAllLines(FileName, list);
        }
    }
}

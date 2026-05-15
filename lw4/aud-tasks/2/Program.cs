using System;
using System.IO;
namespace FileTest
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                StreamWriter f = new("text.txt");
                f.WriteLine("ABCDEF:");

                double a = 12.234;
                int b = 29;
                
                f.WriteLine(" a = {0,6:C} b = {1,2:X}", a, b);
                Console.WriteLine(" a={0,6:C} b={1,2:X}", a, b);
                f.Close();
            }

            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
                return;
            }
        }
    }
}
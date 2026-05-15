using System;

namespace Lab6_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var m1 = new Matrix(1, 2, 3, 2);
            Console.WriteLine("m1 = ");
            Console.WriteLine(m1);

            var m2 = new Matrix(1, 2, 3.00000001, 2);
            Console.WriteLine("m2 = ");
            Console.WriteLine(m2);

            Console.WriteLine(m1 == m2 ? "Equals" : "Diff");
        }
    }
}
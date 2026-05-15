using System;
using System.Collections.Generic;

namespace Collection
{
    class Program
    {
        static void Main(string[] args)
        {
            List<string> processors = new List<string>();
            
            // Мікропроцеси
            processors.Add("Intel 4004");
            processors.Add("Intel 8086");
            processors.Add("Intel Pentium");
            processors.Add("Intel Core i5");
            processors.Add("Intel Core i7");
            processors.Add("AMD Athlon");
            processors.Add("AMD Ryzen 5");
            processors.Add("AMD Ryzen 7");
            processors.Add("ARM Cortex-A53");
            processors.Add("Qualcomm Snapdragon 888");
            processors.Add("Apple M1");

            // processors.Remove("Apple M1");


            // Прямий порядок
            Console.WriteLine("Прямий порядок: ");
            foreach (string p in processors)
            {
                Console.Write("\t{0};\n", p);
            }
            Console.WriteLine();

            // Зворотний порядок
            Console.WriteLine("Зворотний порядок: ");
            for (int i = processors.Count - 1; i >= 0; i--)
            {
                Console.Write("\t{0};\n", processors[i]);
            }
            Console.WriteLine();

            Console.WriteLine("Кількість елементів у колекції: {0}", processors.Count);
            processors.Clear();
            Console.WriteLine("Колекцію очищено.");

            Console.ReadKey();
        }
    }
}
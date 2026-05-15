using System;
using System.Collections.Generic;

namespace Collection
{
    class Program
    {
        const int n = 50;

        static void Main(string[] args)
        {
            List<int> list = new List<int>();
            Random rnd = new Random();

            for (int i = 0; i < n; i++)
            {
                list.Add(rnd.Next(100));
            }

            int sum = 0;
            int count = 0;
            
            Console.Write("List: ");
            
            foreach (int a in list)
            {
                Console.Write("{0}; ", a);
                if (a % 10 == 0)
                {
                    count++;
                    sum += a;
                }
            }
            
            Console.WriteLine();
            
            if (count == 0)
            {
                Console.WriteLine("Чисел, що діляться без остачі на 10, у списку немає");
            }
            else
            {
                Console.WriteLine("Count: {0}\nSum: {1}", count, sum);
            }

            Console.ReadKey();
            
        }
    }
}
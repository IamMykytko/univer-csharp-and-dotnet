using System;
using System.Collections.Generic;

namespace Collection
{
    class Program
    {
        const int n = 8;   // кількість елементів у стеку

        static void Main(string[] args)
        {
            Stack<int> stack = new Stack<int>();
            Random rnd = new Random();

            // Заповнюємо стек випадковими числами (можуть бути від'ємні)
            for (int i = 0; i < n; i++)
            {
                stack.Push(rnd.Next(-50, 51));
            }

            // Виводимо стек (від вершини до дна)
            Console.Write("Стек (від вершини): ");
            foreach (int a in stack)
            {
                Console.Write("{0}; ", a);
            }
            Console.WriteLine();

            // Обчислення суми та добутку додатних чисел на парних позиціях
            var arr = stack.ToArray();
            long sum = 0;
            long product = 1;
            int countPositive = 0;

            for (int i = n - 1; i >= 0; i--)     // йдемо від дна до вершини
            {
                int position = n - i;             // позиція 1 = дно
                int value = arr[i];

                if (position % 2 == 0 && value > 0)
                {
                    sum += value;
                    product *= value;
                    countPositive++;
                }
            }

            Console.WriteLine("Сума додатних чисел на парних позиціях: {0}", sum);
            if (countPositive > 0)
                Console.WriteLine("Добуток: {0}", product);
            else
                Console.WriteLine("Добуток: не визначено (немає додатних чисел на парних позиціях)");

            Console.ReadKey();
        }
    }
}
using System;

namespace Lab5_Var10_Own1
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.Write("Введіть x = ");
                int x = Convert.ToInt32(Console.ReadLine());

                Console.Write("Введіть y = ");
                int y = Convert.ToInt32(Console.ReadLine());

                Console.Write("Введіть z = ");
                int z = Convert.ToInt32(Console.ReadLine());

                if (y < 1)
                {
                    Console.WriteLine("Результат: 0 (y має бути ≥ 1 для суми)");
                    Console.ReadKey();
                    return;
                }

                double sum = 0.0;
                double numerator = Math.Pow(x, y); 

                for (int i = 1; i <= y; i++)
                {
                    double denominator = Math.Pow(x, i) + y - z;

                    if (denominator == 0)
                        throw new DivideByZeroException($"Знаменник дорівнює нулю при i = {i}");

                    sum += numerator / denominator;
                }

                Console.WriteLine($"Результат: {sum}");
            }

            catch (FormatException)
            {
                Console.WriteLine("Помилка: потрібно вводити цілі числа!");
            }

            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }

            catch (OverflowException)
            {
                Console.WriteLine("Помилка: надто велике число (переповнення)!");
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Невідома помилка: {ex.Message}");
            }

            Console.ReadKey();
        }
    }
}
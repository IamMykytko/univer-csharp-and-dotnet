// Створити масив цілих чисел, заповнити масив випадковими занченнями
// у діапазоні від 0 до 100. Відсортувати за зростанням / спаданням масив,
// вивести на екран тільки непарні елементи

using System.Text;

namespace Task1
{
    internal class Program
    {
        const int Count = 20;

        // Print array to Console
        static void Print(int[] arr)
        {
            Console.WriteLine($"[{string.Join("; ", arr)}]");
        }

        static void Main(string[] args)
        {
            // For Unicode support
            Console.OutputEncoding = Encoding.UTF8;

            var rnd = new Random();
            var arr = new int[Count];
            for (int i = 0; i < Count; i++)
            {
                arr[i] = rnd.Next(0, 100);
            }
            Console.WriteLine("Random array");
            Print(arr);

            Array.Sort(arr);
            Console.WriteLine("Sorted array ↑");
            Print(arr);

            Array.Reverse(arr);
            Console.WriteLine("Sorted array ↓");
            Print(arr);

            Console.WriteLine("Only odd elements");
            foreach (var val in arr)
            {
                if (val % 2 == 1)
                {
                    Console.Write($"{val} ");
                }
            }
        }
    }
}

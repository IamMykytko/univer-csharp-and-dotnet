// Написати програму, яка генерує послідовність Фібоначчі із n елементів

namespace Task6
{
    internal class Program
    {
        // Fibonacci sequence: [0, 1, 1, 2, 3, 5, 8, 13, 21, 34, 55, 89, 144, ...]
        static List<int> Fibonacci(int count)
        {
            var list = new List<int>();
            if (count <= 0)
                return list;
            if (count >= 1)
                list.Add(0);
            if (count >= 2)
                list.Add(1);
            for (int i = 2; i < count; i++)
            {
                list.Add(list[i - 1] + list[i - 2]);
            }
            return list;
        }

        static void Main(string[] args)
        {
            Console.Write("Count = ");
            var count = int.Parse(Console.ReadLine());
            var list = Fibonacci(count);
            foreach (var val in list)
            {
                Console.WriteLine(val);
            }
        }
    }
}

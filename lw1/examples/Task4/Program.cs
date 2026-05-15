// Користувач вводить кількість елементів масиву, заповнити його випадковими
// числами у діапазоні від 0.0 до 10.0, знайти мінімальне значення, середнє арифметичне

namespace Task4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Count = ");
            var count = Convert.ToInt32(Console.ReadLine());
            var rnd = new Random();
            var arr = new float[count];
            for (int i = 0; i < count; i++)
            {
                arr[i] = 10 * rnd.NextSingle();
            }

            // Виведення на екран масиву
            Console.WriteLine($"[{string.Join("; ", arr)}]");

            // Знаходження мінімального значення
            var min = arr[0];
            foreach (var val in arr)
            {
                if (val < min)
                {
                    min = val;
                }
            }
            Console.WriteLine($"Min = {min}");

            // Вбудований метод
            // var res = arr.Min();

            Console.WriteLine($"Avg = {arr.Average()}");
            Console.ReadKey();
        }
    }
}

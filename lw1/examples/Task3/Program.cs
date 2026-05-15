// Ініціалізувати масив випадковими числами та відсортувати його

namespace Task3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const int count = 10;
            var m = new int[count];
            var rnd = new Random();

            // Ініціалізація масиву випадковими чсилами
            for (int i = 0; i < count; i++)
            {
                m[i] = rnd.Next(0, 100);
            }

            // Виведення масиву
            Console.WriteLine("m = [" + String.Join(", ", m) + "]");

            // Сортування. Алгоритм необхідно запам'ятати!
            for (int i = 0; i < count; i++)
            {
                for (int j = i + 1; j < count; j++)
                {
                    if (m[i] > m[j])
                    {
                        int temp = m[i];
                        m[i] = m[j];
                        m[j] = temp;
                    }
                }
            }

            // Сортування за допомогою вбудованого методу класу Array
            // Array.Sort(m);

            // Виведення результату (відсортованого масиву)
            Console.WriteLine("m = [" + String.Join(", ", m) + "]");
            Console.ReadKey();
        }
    }
}

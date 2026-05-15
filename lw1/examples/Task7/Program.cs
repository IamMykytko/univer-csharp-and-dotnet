// У текстовій змінній «2С35ІА4» представити цифри у порядку зростання

namespace Task7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Input text with digits: ");
            var str = Console.ReadLine();

            // Рахуємо кількість цифр у текстовому рядку
            var count = 0;
            foreach (var c in str)
            {
                if (char.IsDigit(c))
                {
                    count++;
                }
            }

            // Заповнюємо масив тільки цифрами
            var m = new int[count];
            var index = 0;
            foreach (var c in str)
            {
                if (char.IsDigit(c))
                {
                    m[index] = Convert.ToInt32(c.ToString());
                    index++;
                }
            }

            // Сортуємо цифри в масиві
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

            // Виводимо результат
            Console.Write("Sorted result: ");
            foreach (int item in m)
            {
                Console.Write(item);
            }
            Console.ReadKey();

        }
    }
}

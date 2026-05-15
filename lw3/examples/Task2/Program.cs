/* Дано список цілих чисел, який містить n елементів.
 * Обчислити кількість елементів списку, кратних 10, та їх суму.
 * За відсутності таких елементів, вивести повідомлення
 * «Чисел, що діляться без остачі на 10, у списку немає»  
 */

using System.Text;

namespace Task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Write("n = ");
            var n = Convert.ToInt32(Console.ReadLine());

            var list = new List<int>();
            var rnd = new Random();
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

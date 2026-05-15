// Знайдіть суму квадратів двох цілих чисел

namespace Task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Input X: ");
            var str = Console.ReadLine();
            var x = Convert.ToInt32(str);

            Console.Write("Input Y: ");
            str = Console.ReadLine();
            var y = Convert.ToInt32(str);

            Console.WriteLine("x^2 + y^2 = {0}", x * x + y * y);
            Console.ReadKey();
        }
    }
}

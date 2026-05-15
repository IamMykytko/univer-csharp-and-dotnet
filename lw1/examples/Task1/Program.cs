// Реалізувати програму обчислення добутку двох дійсних чисел.

namespace Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("x = ");
            var str = Console.ReadLine();
            var x = Convert.ToDouble(str);

            Console.Write("y = ");
            str = Console.ReadLine();
            var y = Convert.ToDouble(str);

            var res = x * y;
            Console.WriteLine("x * y = {0:f3}", res);
            Console.ReadKey();
        }
    }
}

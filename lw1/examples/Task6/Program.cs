// Вивести на консоль графік функції f(x) = A * sin(ω * x)
// зірочками у текстовому режимі

namespace Task6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Amplitude = ");
            var str = Console.ReadLine();
            var A = Convert.ToInt32(str);

            var width = Console.WindowWidth;
            var height = Console.WindowHeight;
            for (var i = 0; i < width; i++)
            {
                var j = (int)(height / 2.0 - A * Math.Sin(2 * Math.PI * i / width));
                Console.SetCursorPosition(i, j);
                Console.Write('*');
            }
            Console.ReadKey();
        }
    }
}

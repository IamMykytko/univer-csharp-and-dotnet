// Записати таблицю значень тригонометричних функцій
// sin(x), cos(x), tg(x), ctg(x) у файл Table.txt.
// Аргумент x змінюється від 0 до 2π з кроком 0.01

namespace Task5
{
    internal class Program
    {
        const string FileName = @"D:\Table.txt";

        static void Main(string[] args)
        {
            var writer = new StreamWriter(FileName);
            writer.WriteLine("x\t\tsin(x)\t\tcos(x)\t\ttg(x)\t\tcotg(x)");
            for (double x = 0; x <= 2 * Math.PI; x += 0.01)
            {
                var sin = Math.Sin(x);
                var cos = Math.Cos(x);
                var tan = Math.Tan(x);
                var cotan = 1 / tan;
                writer.WriteLine("{0,8:f4}\t{1,8:f4}\t{2,8:f4}\t{3,8:f4}\t{4,8:f4}",
                    x, sin, cos, tan, cotan);
            }
            writer.Close();
        }
    }
}

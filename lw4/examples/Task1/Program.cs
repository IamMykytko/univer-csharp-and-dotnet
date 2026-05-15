// Виведення інформації у текстовий файл

namespace Task1
{
    internal class Program
    {
        const string FileName = @"D:\Output.txt";

        static void Main(string[] args)
        {
            var writer = new StreamWriter(FileName);
            writer.WriteLine("Hello students!");
            writer.WriteLine("How are you today?");
            writer.WriteLine("PI = {0}", Math.PI);
            writer.WriteLine("Date: " + DateTime.Now.ToShortDateString());
            writer.WriteLine($"255 = 0x{255:X} = 0b{255:B}");
            writer.Close();
        }
    }
}

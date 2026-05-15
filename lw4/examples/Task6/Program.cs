// Згенерувати список випадкових дійсний чисел, записати їх у двійковий файл

namespace Task6
{
    internal class Program
    {
        const string FileName = @"D:\Numbers.bin";
        const int Count = 100;

        static void Main(string[] args)
        {
            var list = new List<double>();
            var rnd = new Random();
            for (int i = 0; i < Count; i++)
            {
                var val = rnd.NextDouble();
                list.Add(val);
                Console.WriteLine($"{val:0.0000}");
            }
            var stream = new FileStream(FileName, FileMode.Create);
            var writer = new BinaryWriter(stream);
            for (int i = 0; i < Count; i++)
            {
                writer.Write(list[i]);
            }
            writer.Close();
            stream.Close();
        }
    }
}

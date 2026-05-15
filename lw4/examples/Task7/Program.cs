// Прочитати з двійкового файлу останні 10 дійсних чисел та вивести їх на консоль

namespace Task7
{
    internal class Program
    {
        const string FileName = @"D:\Numbers.bin";

        static void Main(string[] args)
        {
            var stream = new FileStream(FileName, FileMode.Open);
            var count = stream.Length / sizeof(double);
            Console.WriteLine("File contains {0} double values", count);
            var reader = new BinaryReader(stream);
            
            // Set at position before the end of the stream
            reader.BaseStream.Seek(-10 * sizeof(double), SeekOrigin.End);
            while (reader.BaseStream.Position < reader.BaseStream.Length)
            {
                var val = reader.ReadDouble();
                Console.WriteLine($"{val:0.0000}");
            }
            reader.Close();
            stream.Close();
        }
    }
}

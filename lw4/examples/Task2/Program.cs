// Читання текстового файлу та виведення на консоль

namespace Task2
{
    internal class Program
    {
        const string FileName = @"D:\Output.txt";

        // Read all text in the file
        static void Main(string[] args)
        {
            var reader = new StreamReader(FileName);
            var text = reader.ReadToEnd();
            Console.WriteLine(text);
            reader.Close();
        }

        // Read line by line
        /*static void Main(string[] args)
        {
            var reader = new StreamReader(FileName);
            while (!reader.EndOfStream)
            {
                var line = reader.ReadLine();
                Console.WriteLine(line);
            }
            reader.Close();
        }*/
    }
}

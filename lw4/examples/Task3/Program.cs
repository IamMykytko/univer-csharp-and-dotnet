// Знайти суму чисел, які записані у файлі Input.txt.
// Файл Input.txt з проєкту треба скопіювати на диск D:\

namespace Task3
{
    internal class Program
    {
        const string FileName = @"D:\Numbers.txt";

        static void Main(string[] args)
        {
            var reader = new StreamReader(FileName);
            var text = reader.ReadToEnd();
            reader.Close();
            Console.WriteLine(text);
            var words = text.Split(',');
            var list = new List<int>();
            foreach (var word in words)
            {
                list.Add(int.Parse(word));
            }
            Console.WriteLine($"Sum = {list.Sum()}");
        }
    }
}

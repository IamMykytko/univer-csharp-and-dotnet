// Знайти множину всіх слів, які зустрічаються у кожному із двох заданих речень

namespace Task8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("The first sentence: ");
            var str1 = Console.ReadLine();
            Console.Write("The second sentence: ");
            var str2 = Console.ReadLine();

            string[] words1 = str1.Split(' ');
            string[] words2 = str2.Split(' ');
            foreach (var wordFirst in words1)
            {
                foreach (var wordSecond in words2)
                {
                    if (string.Compare(wordFirst, wordSecond, true) == 0)
                    {
                        Console.WriteLine(wordFirst);
                    }
                }
            }
            Console.ReadKey();
        }
    }
}

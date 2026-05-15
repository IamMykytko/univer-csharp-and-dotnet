// Користувач вводить рядок тексту. Вивести частоту, з якою кожен символ
// зустрічається у тексті. Розділові знаки, пробіли та регістр символів
// під час підрахунку можна ігнорувати

namespace Task5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Input text: ");
            var str = Console.ReadLine();
            str = str.Trim().ToLower();
            var dict = new Dictionary<char, int>();
            foreach (var c in str)
            {
                if (Char.IsPunctuation(c) || c == ' ')
                    continue;
                if (dict.ContainsKey(c))
                    dict[c]++;
                else
                    dict.Add(c, 1);
            }
            foreach (var item in dict)
            {
                Console.WriteLine("{0} : {1}", item.Key, item.Value);
            }            

            Console.WriteLine("Sort the dictionary by key");
            var keys = dict.Keys.ToList();
            keys.Sort();
            foreach (var key in keys)
            {
                Console.WriteLine("{0} : {1}", key, dict[key]);
            }
            Console.ReadKey();
        }
    }
}

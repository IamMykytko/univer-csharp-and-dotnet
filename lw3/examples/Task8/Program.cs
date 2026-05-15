// Користувач вводить речення. Вивести список всіх речень,
// які можна утворити шляхом перестановки слів

namespace Task8
{
    internal class Program
    {
        static int num = 0;
        static string[] words;

        // Recursive function
        static void Permutation(int k)
        {
            if (k == words.Length)
            {
                Console.WriteLine("#{0} {1}", ++num, string.Join(" ", words));
            }
            else
            {
                for (int j = k; j < words.Length; j++)
                {
                    string tmp = words[k];
                    words[k] = words[j];
                    words[j] = tmp;

                    Permutation(k + 1);

                    tmp = words[k];
                    words[k] = words[j];
                    words[j] = tmp;
                }
            }
        }

        static void Main(string[] args)
        {
            Console.Write("Input sentence: ");
            var str = Console.ReadLine().Trim().ToLower();
            words = str.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            Permutation(0);
            Console.ReadKey();
        }
    }
}

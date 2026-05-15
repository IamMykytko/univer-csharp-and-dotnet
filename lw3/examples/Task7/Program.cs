// Користувач вводить довжину пароля. Необхідно згенерувати випадковий пароль,
// який містить символи A-Z, a-z та цифри

using System.Text;

namespace Task7
{
    internal class Program
    {
        /// <summary>
        /// Returns random password
        /// </summary>
        /// <param name="length">Number of characters</param>
        static string GetPassword(int length = 8)
        {
            var alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var builder = new StringBuilder();
            var rnd = new Random();
            for (int i = 0; i < length; i++)
            {
                var index = rnd.Next(alphabet.Length);
                builder.Append(alphabet[index]);
            }
            return builder.ToString();
        }


        static void Main(string[] args)
        {
            Console.Write("Length: ");
            var len = int.Parse(Console.ReadLine());
            Console.WriteLine("Password: " + GetPassword(len));
        }
    }
}

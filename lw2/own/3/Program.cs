using System; 

namespace Lab2_Bonus
{ 
    class PasswordGenerator 
    { 
        private readonly string cyrillic = "абвгґдеєжзиіїйклмнопрстуфхцчшщьюяАБВГҐДЕЄЖЗИІЇЙКЛМНОПРСТУФХЦЧШЩЬЮЯ"; 
        private readonly string specials = "!@#$%^&*()_+-=[]{}|;:,.<>?"; 
        private readonly Random rnd = new Random(); 

        public string Generate(int length = 12) 
        { 
            if (length < 6) length = 6; // мінімум для безпеки 
            string allChars = cyrillic + specials; 
            char[] password = new char[length]; 

            for (int i = 0; i < length; i++) 
            { 
                password[i] = allChars[rnd.Next(allChars.Length)]; 
            } 

            return new string(password); 
        } 
    } 

    class Program 
    { 
        static void Main(string[] args) 
        { 
            PasswordGenerator gen = new PasswordGenerator(); 

            Console.WriteLine("Згенеровані паролі:"); 

            for (int i = 0; i < 5; i++) 
            { 
                Console.WriteLine(gen.Generate(12)); 
            } 

            Console.ReadKey(); 
        } 
    } 
} 
/*
    Написати командний інтерпретатор арифметичних операцій Add, Sub, Mul, Div.
    Додати команди Help - виведення довідки, Exit - вихід, Clear - очистка екрану.
    Формат ведення команд має такий вигляд
    Add 5, 25
    Mul 12, 2
    Після виконання операції виводиться результат і інтерпретатор очікує наступну команду
 */

namespace Task9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Write("> ");
                string str = Console.ReadLine();
                string[] words = str.Split(new char[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
                if ((words.Length) < 1)
                    continue;
                string command = words[0].ToLower();
                switch (command)
                {
                    case "exit":
                        return;
                    case "help":
                        Console.WriteLine("All commands: Add, Sub, Mul, Div, Clear, Help, Exit.");
                        continue;
                    case "clear":
                        Console.Clear();
                        continue;
                    case "add":
                    case "sub":
                    case "mul":
                    case "div":
                        if (words.Length != 3)
                        {
                            Console.WriteLine("Incorrect command format");
                            continue;
                        }
                        int arg1 = Convert.ToInt32(words[1]);
                        int arg2 = Convert.ToInt32(words[2]);
                        if (command == "add")
                            Console.WriteLine(arg1 + arg2);
                        if (command == "sub")
                            Console.WriteLine(arg1 - arg2);
                        if (command == "mul")
                            Console.WriteLine(arg1 * arg2);
                        if (command == "div")
                            Console.WriteLine(arg1 / arg2);
                        break;
                    default:
                        Console.WriteLine("Unknown command :(");
                        continue;
                }
            }

        }
    }
}

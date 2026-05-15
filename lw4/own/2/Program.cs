using System;
using System.IO;
using System.Text;

namespace FilesLab
{
    class TextProcessor
    {
        public void ProcessText(string inputPath, string outputPath)
        {
            if (!File.Exists(inputPath))
            {
                Console.WriteLine($"Файл {inputPath} не знайдено!");
                return;
            }

            StringBuilder result = new();

            using (StreamReader sr = new(inputPath))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    foreach (char c in line)
                    {
                        // Залишаємо тільки літери, цифри та пробіли
                        if (char.IsLetterOrDigit(c) || char.IsWhiteSpace(c))
                            result.Append(c);
                    }
                    result.AppendLine(); // зберігаємо перенесення рядків
                }
            }

            using (StreamWriter sw = new(outputPath, false))
            {
                sw.Write(result.ToString());
            }

            Console.WriteLine($"Текст оброблено. Результат записано у файл: {outputPath}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Для тестування коду
            TextProcessor processor = new();
            processor.ProcessText("Input.txt", "Output.txt");

            Console.ReadKey();
        }
    }
}
using System;
using System.Collections.Generic;

namespace Lab5_Var10_Own2
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] lines = {
                "Рядок 1: Привіт світ",
                "Рядок 2: C# та .NET",
                "Рядок 3: Обробка винятків",
                "Рядок 4: Лабораторна №5",
                "Рядок 5: Успіхів!"
            };

            Console.WriteLine("Початковий масив:");
            PrintArray(lines);

            try
            {
                Console.Write("\nВведіть номери рядків для видалення через кому (наприклад 1,3,5): ");
                string input = Console.ReadLine()?.Trim() ?? "";

                string[] indicesStr = input.Split(',');

                // Видаляємо від найбільшого індексу до найменшого (щоб індекси не зміщувалися)
                var indicesToRemove = new List<int>();
                foreach (string s in indicesStr)
                {
                    int idx = int.Parse(s.Trim()) - 1; // 1-based -> 0-based
                    if (idx < 0 || idx >= lines.Length)
                        throw new IndexOutOfRangeException($"Рядок {idx + 1} не існує!");
                    indicesToRemove.Add(idx);
                }

                // Видалення
                List<string> resultList = new List<string>(lines);
                indicesToRemove.Sort((a, b) => b.CompareTo(a)); // від найбільшого
                foreach (int idx in indicesToRemove)
                {
                    resultList.RemoveAt(idx);
                }

                Console.WriteLine("\nМасив після видалення:");
                PrintArray(resultList.ToArray());
            }

            
            catch (FormatException)
            {
                Console.WriteLine("Помилка: номери рядків повинні бути цілими числами!");
            }

            catch (IndexOutOfRangeException ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }
            
            catch (ArgumentOutOfRangeException)
            {
                Console.WriteLine("Помилка: один з номерів поза межами масиву!");
            }

            Console.ReadKey();
        }

        static void PrintArray(string[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
                Console.WriteLine($"{i + 1}: {arr[i]}");
        }
    }
}
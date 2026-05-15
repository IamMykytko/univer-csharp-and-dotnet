using System;
using System.Collections.Generic;
using System.IO;

namespace FilesLab
{
    class Patient
    {
        public string Surname { get; set; }
        public string Gender { get; set; }
        public int Age { get; set; }
        public string City { get; set; }
        public string Diagnosis { get; set; }

        public override string ToString() =>
            $"{Surname} | {Gender} | {Age} | {City} | {Diagnosis}";
    }

    class Program
    {
        static void Main(string[] args)
        {
            string filePath = "Patients.txt";

            // Перевіряємо, чи існує файл
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"Помилка: Файл {filePath} не знайдено!");
                Console.WriteLine("Створіть файл Patients.txt у форматі:");
                Console.WriteLine("Прізвище|Стать|Вік|Місто|Діагноз");
                Console.ReadKey();
                return;
            }

            ProcessPatients(filePath);

            Console.ReadKey();
        }

        static void ProcessPatients(string filePath)
        {
            List<Patient> patients = new List<Patient>();

            Console.WriteLine("Зчитування даних з файлу Patients.txt...\n");

            // Зчитуємо файл порядково
            using (StreamReader sr = new StreamReader(filePath))
            {
                string line;
                int lineNumber = 0;

                while ((line = sr.ReadLine()) != null)
                {
                    lineNumber++;
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    string[] parts = line.Split('|');

                    // Перевіряємо чи дотриманий формат записку клієнтів (повинно бути 5 стовпчиків)
                    if (parts.Length != 5)
                    {
                        Console.WriteLine($"Попередження: Рядок {lineNumber} має неправильний формат і пропущений.");
                        continue;
                    }

                    try
                    {
                        Patient p = new Patient
                        {
                            Surname = parts[0].Trim(),
                            Gender = parts[1].Trim(),
                            Age = int.Parse(parts[2].Trim()),
                            City = parts[3].Trim(),
                            Diagnosis = parts[4].Trim()
                        };

                        patients.Add(p);
                    }
                    catch
                    {
                        Console.WriteLine($"Помилка: Рядок {lineNumber} містить некоректні дані.");
                    }
                }
            }

            if (patients.Count == 0)
            {
                Console.WriteLine("У файлі немає коректних записів про пацієнтів.");
                return;
            }

            Console.WriteLine($"Успішно зчитано {patients.Count} записів про пацієнтів.\n");

            // Кількість пацієнтів, які прибули з іншого міста (не з Кривого Рогу)
            int fromOtherCity = patients.Count(p => !p.City.Equals("Кривий Ріг", StringComparison.OrdinalIgnoreCase));
            Console.WriteLine($"Кількість пацієнтів, які прибули до клініки з іншого міста: {fromOtherCity}");

            // Список пацієнтів старших за X років з діагнозом Y
            Console.Write("\nВведіть мінімальний вік X: ");
            if (!int.TryParse(Console.ReadLine(), out int X))
            {
                Console.WriteLine("Некоректне значення віку!");
                return;
            }

            Console.Write("Введіть діагноз Y: ");
            string Y = Console.ReadLine()?.Trim() ?? "";

            var filteredPatients = patients.Where(p => 
                p.Age > X && 
                p.Diagnosis.Equals(Y, StringComparison.OrdinalIgnoreCase));

            Console.WriteLine($"\nПацієнти старші {X} років з діагнозом \"{Y}\":");
            if (!filteredPatients.Any())
            {
                Console.WriteLine("Таких пацієнтів не знайдено.");
            }
            else
            {
                foreach (var p in filteredPatients)
                    Console.WriteLine(p);
            }
        }
    }
}
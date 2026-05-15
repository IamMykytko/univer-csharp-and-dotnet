using System;
using System.IO;
namespace FileTest
{
    class Class1
    {
        static void Main(string[] args)
        {
            FileStream f = new("test.bin", FileMode.Create, FileAccess.ReadWrite);

            // у початок файлу записується число 100
            f.WriteByte(100);
            byte[] х = new byte[10];

            // записується 10 чисел від 0 до 9
            for (byte i = 0; i < 10; ++i)
            {
                х[i] = (byte)(10 - i);
                f.WriteByte(i);
            }

            // записується 5 елементів масиву
            f.Write(х, 0, 5);
            byte[] у = new byte[20];
            f.Seek(0, SeekOrigin.Begin); // поточний покажчик - на початок
            f.Read(у, 0, 20); // читання з файлу в масив

            foreach (byte elem in у)
            {
                Console.Write(" " + elem);
            }

            Console.WriteLine();
            
            f.Seek(5, SeekOrigin.Begin); // поточний покажчик - на 5-й елемент
            int а = f.ReadByte(); // читання 5-го елементу

            Console.WriteLine(а);

            а = f.ReadByte(); // читання 6-го елементу
            Console.WriteLine(а);

            Console.WriteLine(" Поточна позиція в потоці " + f.Position);

            f.Close();
        }
    }
}
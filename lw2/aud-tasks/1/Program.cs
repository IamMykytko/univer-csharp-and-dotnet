using System;
namespace Lab2_1
    {
        class Pen // клас містить властивості олівця, зокрема колір
    {
        public ConsoleColor Color;
        public char Symbol;
        public Pen() // конструктор
        {
            Color = ConsoleColor.White; // білий колір
            Symbol = '*'; // за умовчанням малює зірочками
        }
    }
    abstract class Figure // об’єкт цього класу створити не можна
    {
        public int x;
        public int y;
        public Pen pen = new Pen();
        public abstract void Draw();
    }
    class Point : Figure // клас точки
    {
        public override void Draw() // перевантаження методу
        {
            Console.ForegroundColor = pen.Color;
            Console.SetCursorPosition(x, y);
            Console.Write(pen.Symbol);
        }
    }
    class Square : Figure // клас квадрата
    {
        public int size = 10; // розмір у символах
        public override void Draw() // перевантаження методу
        {
            int left = x - size / 2;
            int top = y - size / 2;
            for (int i = 0; i <= size; i++)
            {
                Console.ForegroundColor = pen.Color;
                Console.SetCursorPosition(left + i, top);
                Console.Write(pen.Symbol);
                Console.SetCursorPosition(left + i, top + size);
                Console.Write(pen.Symbol);
                Console.SetCursorPosition(left, top + i);
                Console.Write(pen.Symbol);
                Console.SetCursorPosition(left + size, top + i);
                Console.Write(pen.Symbol);
            }
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Figure fig = new Point();
            fig.x = 10;
            fig.y = 10;
            fig.Draw();
            Figure fig2 = new Square();
            fig2.x = 20;
            fig2.y = 10;
            fig2.Draw(); // приклад поліморфізму
            Console.ReadKey();
        }
    }
}
namespace Task2
{
    // Поганий дизайн - всі класи в одному файлі

    class Pen
    {
        public ConsoleColor Color;
        public char Symbol;
        public Pen()
        {
            Color = ConsoleColor.White;
            Symbol = '*';
        }
    }

    abstract class Figure
    {
        public int X;
        public int Y;
        public Pen pen = new Pen();
        public abstract void Draw();
    }

    class Point : Figure
    {
        public override void Draw()
        {
            Console.ForegroundColor = pen.Color;
            Console.SetCursorPosition(X, Y);
            Console.Write(pen.Symbol);
        }
    }

    class Square : Figure
    {
        public const int Size = 10;

        public override void Draw()
        {
            int left = X - Size / 2;
            int top = Y - Size / 2;
            for (int i = 0; i <= Size; i++)
            {
                Console.ForegroundColor = pen.Color;
                Console.SetCursorPosition(left + i, top);
                Console.Write(pen.Symbol);
                Console.SetCursorPosition(left + i, top + Size);
                Console.Write(pen.Symbol);
                Console.SetCursorPosition(left, top + i);
                Console.Write(pen.Symbol);
                Console.SetCursorPosition(left + Size, top + i);
                Console.Write(pen.Symbol);
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Figure fig = new Point();
            fig.X = 10;
            fig.Y = 10;
            fig.Draw();

            Figure fig2 = new Square();
            fig2.X = 20;
            fig2.Y = 10;
            fig2.Draw();

            Console.ReadKey();
        }
    }
}

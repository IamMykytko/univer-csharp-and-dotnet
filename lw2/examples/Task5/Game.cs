namespace Task5
{
    internal class Game
    {
        public Board Board { get; set; }

        public Ball Ball { get; set; }

        public Game()
        {
            Ball = new Ball();
            Board = new Board();
            Random rnd = new Random();
            Ball.X = rnd.NextDouble() * Board.Width;
            Ball.Y = rnd.NextDouble() * Board.Height;
            Ball.Vx = rnd.NextDouble();
            Ball.Vy = rnd.NextDouble();
            Console.CursorVisible = false;
            Console.ForegroundColor = ConsoleColor.Yellow;
        }

        public void CalcFrame()
        {
            double x = Ball.X + Ball.Vx;
            double y = Ball.Y + Ball.Vy;
            if (x < 0 || x > Board.Width)
            {
                Ball.Vx *= -1;
                x = Ball.X + Ball.Vx;
            }
            if (y < 0 || y > Board.Height)
            {
                Ball.Vy *= -1;
                y = Ball.Y + Ball.Vy;
            }
            Ball.X = x;
            Ball.Y = y;
        }

        public void Render()
        {
            Console.SetCursorPosition((int)Ball.X, (int)Ball.Y);
            Console.Write(' ');
            CalcFrame();
            Console.SetCursorPosition((int)Ball.X, (int)Ball.Y);
            Console.Write('o');
        }

    }
}

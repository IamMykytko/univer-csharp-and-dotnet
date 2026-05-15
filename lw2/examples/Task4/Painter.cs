namespace Task4
{
    internal class Painter
    {
        private int Cols;
        private int Rows;
        private char[,] VideoBuffer;
        private Random rnd = new Random();

        private char GetRndChar()
        {
            switch (rnd.Next(0, 100))
            {
                case 0:
                    return '0';
                case 1:
                    return '1';
                default:
                    return ' ';
            }
        }

        private void Step()
        {
            for (int j = 0; j < Cols; j++)
            {
                for (int i = Rows - 1; i > 0; i--)
                    VideoBuffer[i, j] = VideoBuffer[i - 1, j];
                VideoBuffer[0, j] = GetRndChar();
            }
        }

        public void Draw()
        {
            Step();
            for (int i = 0; i < Rows; i++)
                for (int j = 0; j < Cols; j++)
                {
                    Console.SetCursorPosition(j, i);
                    Console.Write(VideoBuffer[i, j]);
                }
        }

        public Painter()
        {
            Cols = Console.WindowWidth;
            Rows = Console.WindowHeight;
            VideoBuffer = new char[Rows, Cols];
            Console.ForegroundColor = ConsoleColor.Green;
            Console.CursorVisible = false;
        }

    }
}

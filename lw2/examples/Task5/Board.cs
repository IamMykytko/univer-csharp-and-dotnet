namespace Task5
{
    /// <summary>
    /// Ігрове поле
    /// </summary>
    internal class Board
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Board()
        {
            Width = Console.WindowWidth;
            Height = Console.WindowHeight;
        }
    }
}

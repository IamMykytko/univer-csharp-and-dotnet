namespace Task5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Game game = new Game();
            while (true)
            {
                game.Render();
                Thread.Sleep(10);
            }
        }
    }
}

static class IntEx
{
    public static int Sqr(this int val) => val * val;

    public static int Cube(this int val) => val * val * val;
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine(25.Sqr());
        Console.WriteLine((5 + 3).Cube());
        
        Console.ReadKey();
    }
}
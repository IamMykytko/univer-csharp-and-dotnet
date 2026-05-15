class Program
{
    static void Main(string[] args)
    {
        List<int> list = new List<int>();

        list.Add(10);
        list.Add(20);

        Console.WriteLine(list[1]); // error in this line

        Console.ReadKey();
    }
}
namespace Task3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Matrix3iEx m = new Matrix3iEx();
            m.Print();
            m.Random(-10, 10);
            m.Print();
            m.Transpose();
            m.Print();
            Console.WriteLine();
            Console.WriteLine("Max = {0}", m.MaxValue);
            Console.WriteLine("Min = {0}", m.MinValue);
            Console.ReadKey();

        }
    }
}

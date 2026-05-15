namespace Lab6_Var10_Own3
{
    static class Shosi
    {
        public static string StringCleaning(this string value) => value.Replace(" ", "");
    }


    class Program()
    {
        static void Main()
        {
            Console.WriteLine("    Hello world!   ".StringCleaning());
        }
    }

}
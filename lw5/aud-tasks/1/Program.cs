
class LabAud1
{
    static void Main(string[] args)
    {
        int x, y, z;

        try
        {
            Console.Write("X = ");
            x = Convert.ToInt32(Console.ReadLine());
            
            Console.Write("Y = ");
            y = Convert.ToInt32(Console.ReadLine());
            
            Console.Write("Z = ");
            z = Convert.ToInt32(Console.ReadLine());

            double Sum = 0;
            
            for (int i = 1; i <= x; i++)
            {
                Sum += z / (i - y);
            }

            Console.WriteLine("Result: {0}", Sum);
        }

        catch (FormatException)
        {
            Console.WriteLine("Error. You must input integer value");
        }

        catch (DivideByZeroException)
        {
            Console.WriteLine("Divide by zero error");
        }

        Console.ReadKey();
    }
}


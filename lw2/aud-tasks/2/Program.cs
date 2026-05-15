using System;
namespace Lab2_2
{
    class Matrix3i // базовий клас матриці
    {
        public int[,] m = new int[3, 3];
        // формування випадкової матриці, кожний елемент якої
        // знаходиться умежах від min до max
        public void Random(int min, int max)
        {
            Random rnd = new Random();
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    m[i, j] = rnd.Next(min, max);
        }
        public void Print() // друк на консоль
        {
            Console.WriteLine("\nm = ");
            Console.WriteLine("{0}\t{1}\t{2}", m[0, 0], m[0, 1],
            m[0, 2]);
            Console.WriteLine("{0}\t{1}\t{2}", m[1, 0], m[1, 1],
            m[1, 2]);
            Console.WriteLine("{0}\t{1}\t{2}", m[2, 0], m[2, 1],
            m[2, 2]);
        }
        public void Transpose() // транспонування матриці
        {
            int tmp;
            tmp = m[0, 1]; m[0, 1] = m[1, 0]; m[1, 0] = tmp;
            tmp = m[0, 2]; m[0, 2] = m[2, 0]; m[2, 0] = tmp;
            tmp = m[1, 2]; m[1, 2] = m[2, 1]; m[2, 1] = tmp;
        }
        public void SetZero() // заповнення нулями
        {
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    m[i, j] = 0;
        }
        public Matrix3i() // конструктор
        {
            Console.WriteLine("Create Matrix3i");
        }
    }
    class Matrix3iEx : Matrix3i // похідний клас
    {
        public int MaxValue // властивість тільки для читання
        {
            get
            {
                int max = m[0, 0];
                for (int i = 0; i < 3; i++)
                    for (int j = 0; j < 3; j++)
                        if (m[i, j] > max)
                            max = m[i, j];
                            return max;
            }
        }
        public int MinValue // властивість тільки для читання
        {
            get
            {
                int min = m[0, 0];
                for (int i = 0; i < 3; i++)
                    for (int j = 0; j < 3; j++)
                        if (m[i, j] < min)
                            min = m[i, j];
                            return min;
            }
        }
        public Matrix3iEx() // контсруктор
        {
            Console.WriteLine("Create Matrix3iEx");
        }
    }
    class Program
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
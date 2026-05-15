namespace Task3
{
    // Матриця 3х3 цілих чисел
    internal class Matrix3i
    {
        // Захищене поле
        protected int[,] m = new int[3, 3];
        
        // Заповнює матрицю випадковими цілими числами у діапазоні
        public void Random(int min, int max)
        {
            Random rnd = new Random();
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    m[i, j] = rnd.Next(min, max);
        }

        // Друкує матрицю на консоль
        public void Print()
        {
            Console.WriteLine("\nm = ");
            Console.WriteLine("{0}\t{1}\t{2}", m[0, 0], m[0, 1], m[0, 2]);
            Console.WriteLine("{0}\t{1}\t{2}", m[1, 0], m[1, 1], m[1, 2]);
            Console.WriteLine("{0}\t{1}\t{2}", m[2, 0], m[2, 1], m[2, 2]);
        }

        // Траспонує матрицю (замінює стовпчики рядками)
        public void Transpose()
        {
            int tmp;
            tmp = m[0, 1]; m[0, 1] = m[1, 0]; m[1, 0] = tmp;
            tmp = m[0, 2]; m[0, 2] = m[2, 0]; m[2, 0] = tmp;
            tmp = m[1, 2]; m[1, 2] = m[2, 1]; m[2, 1] = tmp;
        }

        // Обнуляє всі елементи матриці
        public void SetZero()
        {
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    m[i, j] = 0;
        }

        // Конструктор класу
        public Matrix3i()
        {
            Console.WriteLine("Create Matrix3i");
        }
    }
}

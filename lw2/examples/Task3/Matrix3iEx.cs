namespace Task3
{
    // Розширена версія матриці 3х3 цілих чисел
    internal class Matrix3iEx: Matrix3i
    {
        // Повертає максимальне значення серед всіх елементів
        public int MaxValue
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

        // Повертає мінімальне значення серед всіх елементів
        public int MinValue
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

        // Конструктор
        public Matrix3iEx()
        {
            Console.WriteLine("Create Matrix3iEx");
        }
    }
}

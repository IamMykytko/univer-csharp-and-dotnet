// Дано матрицю розміру N×N, що заповнена цілими числами у проміжку (-10, 10).
// Необхідно відсортувати за зростанням головну діагональ матриці

namespace Task5
{
    internal class Program
    {
        // Друкує матрицю на екран
        static void Print(int[,] matrix)
        {
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    Console.Write($"{matrix[i, j]}\t");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }


        static void Main(string[] args)
        {
            Console.Write("N = ");
            var N = int.Parse(Console.ReadLine());
            var M = new int[N, N];
            var rnd = new Random();

            // Заповнення матриці випадковими числами
            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < N; j++)
                {
                    M[i, j] = rnd.Next(-10, 10);
                }
            }

            // Друк матриці
            Print(M);

            // Сортування головної діагоналі
            for (int i = 0; i < N; i++)
            {
                for (int j = i + 1; j < N; j++)
                {
                    if (M[i, i] > M[j, j])
                    {
                        var tmp = M[i, i];
                        M[i, i] = M[j, j];
                        M[j, j] = tmp;
                    }
                }
            }

            // Друк матриці
            Print(M);
            Console.ReadKey();
        }
    }
}

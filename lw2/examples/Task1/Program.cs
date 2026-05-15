namespace Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Створюємо особу
            var p = new Person("John", "Doe", 01, 03, 2000);
            Console.WriteLine(p);

            // Створюємо студента
            var s = new Student("Alex", "Pupkin", 27, 02, 2006, 95, 65, 75);
            Console.WriteLine(s);

            if (!s.IsAdult)
            {
                Console.WriteLine("Not adult!");
            }
            
            // Змінюємо значення властивості
            s.Mathematics = 50;
            Console.WriteLine(s);
        }
    }
}

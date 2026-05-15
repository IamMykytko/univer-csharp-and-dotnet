namespace Task1
{
    // Успадкований клас студента
    internal class Student: Person
    {
        // Оцінка з математики
        public int Mathematics { get; set; }

        // Оцінка з фізики
        public int Physics { get; set; }

        // оцінка з програмування
        public int Programming { get; set; }

        // Конструктор без параметрів
        public Student() { }

        // Конструктор, який викликає конструктор базового класу
        public Student(string firstName, string lastName,
            int day, int month, int year,
            int math, int phys, int prog) : base(firstName, lastName, day, month, year)
        {
            Mathematics = math;
            Physics = phys;
            Programming = prog;
        }

        // Перевантажений метод класу Object
        public override string ToString()
        {
            var strName = base.ToString();
            var strMarks = $"Math: {Mathematics} | Phys: {Physics} | Prog: {Programming}";
            return $"{strName}\n{strMarks}";
        }
    }
}

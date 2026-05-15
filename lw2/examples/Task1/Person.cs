namespace Task1
{
    // Базовий клас особи
    internal class Person
    {
        // Ім'я
        public string FirstName { get; set; }
        
        // Прізвище
        public string LastName { get; set; }

        // Дата народження
        public DateTime Birthday { get; set; }

        // Конструктор без параметрів
        public Person() { }

        // Конструктор
        public Person(string firstName, string lastName, int day, int month, int year)
        {
            FirstName = firstName;
            LastName = lastName;
            Birthday = new DateTime(year, month, day);
        }

        // Повертає true, якщо особі вже є 18 років
        public bool IsAdult
        {
            get
            {
                var adult = new DateTime(Birthday.Year + 18, Birthday.Month, Birthday.Day);
                return DateTime.Now >= adult;
            }
        }

        // Перевантажений метод класу Object
        public override string ToString()
        {
            var date = Birthday.ToString("d");
            return $"{FirstName} {LastName} : {date}";
        }
    }
}

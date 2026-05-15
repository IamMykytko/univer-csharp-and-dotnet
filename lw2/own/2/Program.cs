using System; 

namespace Lab2_Ver10_Task2 
{ 
    class Fraction 
    { 
        public int Numerator { get; private set; } 
        public int Denominator { get; private set; } 
        public Fraction(int numerator, int denominator) 
        { 
            if (denominator == 0) throw new ArgumentException("Знаменник не може бути 0!"); 
            Numerator = numerator; 
            Denominator = denominator; 
            Reduce(); 
        } 
        private void Reduce() 
        { 
            int gcd = Gcd(Math.Abs(Numerator), Math.Abs(Denominator)); 
            Numerator /= gcd; 
            Denominator /= gcd; 
            if (Denominator < 0) 
            { 
                Numerator = -Numerator; 
                Denominator = -Denominator; 
            } 
        } 
        private int Gcd(int a, int b) 
        { 
            while (b != 0) 
            { 
                int temp = b; 
                b = a % b; 
                a = temp; 
            } 
            return a; 
        } 
        // Методи операцій 
        public Fraction Add(Fraction other) 
        { 
            int newNum = Numerator * other.Denominator + other.Numerator * Denominator; 
            int newDen = Denominator * other.Denominator; 
            return new Fraction(newNum, newDen); 
        } 

 

        public Fraction Subtract(Fraction other) 

        { 

            int newNum = Numerator * other.Denominator - other.Numerator * Denominator; 

            int newDen = Denominator * other.Denominator; 

            return new Fraction(newNum, newDen); 

        } 

 

        public Fraction Multiply(Fraction other) 

        { 

            int newNum = Numerator * other.Numerator; 

            int newDen = Denominator * other.Denominator; 

            return new Fraction(newNum, newDen); 

        } 

 

        public Fraction Divide(Fraction other) 

        { 

            if (other.Numerator == 0) throw new DivideByZeroException("Ділення на нульовий дріб!"); 

            int newNum = Numerator * other.Denominator; 

            int newDen = Denominator * other.Numerator; 

            return new Fraction(newNum, newDen); 

        } 

 

        public override string ToString() => $"{Numerator}/{Denominator}"; 

    } 

 

    class Program 

    { 

        static void Main(string[] args) 

        { 

            Fraction a = new Fraction(1, 2); 

            Fraction b = new Fraction(3, 4); 

 

            Console.WriteLine($"a = {a}"); 

            Console.WriteLine($"b = {b}"); 

            Console.WriteLine($"a + b = {a.Add(b)}"); 

            Console.WriteLine($"a - b = {a.Subtract(b)}"); 

            Console.WriteLine($"a * b = {a.Multiply(b)}"); 

            Console.WriteLine($"a / b = {a.Divide(b)}"); 

 

            Console.ReadKey(); 

        } 

    } 

} 
using System;

namespace Lab6
{
    class Complex
    {
        public double Re;   // real part
        public double Im;   // imagine part
        public Complex() { }
        public Complex(double re, double im)
        {
            Re = re;
            Im = im;
        }
        public static Complex operator +(Complex a, Complex b)
        {
            return new Complex(a.Re + b.Re, a.Im + b.Im);
        }
        public static Complex operator -(Complex a, Complex b)
        {
            return new Complex(a.Re - b.Re, a.Im - b.Im);
        }
        public static Complex operator *(Complex a, Complex b)
        {
            return new Complex(a.Re * b.Re - a.Im * b.Im, a.Re * b.Im + a.Im * b.Re);
        }
        public static Complex operator /(Complex a, Complex b)
        {
            double val = 1 / (b.Re * b.Re - b.Im * b.Im);
            return new Complex(val * (a.Re * b.Re + a.Im * b.Im), val * (a.Re * b.Im - a.Im * b.Re));
        }
        public override string ToString()
        {
            return String.Format("{0} + {1}*j", Re, Im);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Complex class testing");
            Complex a = new Complex(3, 4);
            Complex b = new Complex(2, -3);
            Complex c;
            Console.WriteLine("a = {0}", a);
            Console.WriteLine("b = {0}", b);
            c = a + b;
            Console.WriteLine("c = a + b = {0}", c);
            c = a - b;
            Console.WriteLine("c = a - b = {0}", c);
            c = a * b;
            Console.WriteLine("c = a * b = {0}", c);
            c = a / b;
            Console.WriteLine("c = a / b = {0}", c);
            Console.ReadKey();
        }
    }
}

/*namespace Lab6
{
    static class IntEx
    {
        public static int Sqr(this int val)
        {
            return val * val;
        }
        public static int Cube(this int val)
        {
            return val * val * val;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine(25.Sqr());
            Console.WriteLine((5 + 3).Cube());
            Console.ReadKey();
        }
    }
}*/
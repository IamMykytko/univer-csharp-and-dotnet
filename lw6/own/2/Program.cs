using System;

namespace Lab6_Var10_Own2
{
    public static class SByteExtensions
    {
        /// <summary>
        /// Інвертує всі біти числа sbyte (операція ~)
        /// </summary>
        public static sbyte InvertBits(this sbyte value)
        {
            return (sbyte)~value;   // ~ працює коректно після приведення
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            sbyte number = 0b00101101;   // 45 у десятковій
            Console.WriteLine($"Початкове число: {number} (0b{Convert.ToString(number, 2).PadLeft(8, '0')})");

            sbyte inverted = number.InvertBits();
            Console.WriteLine($"Після інвертування: {inverted} (0b{Convert.ToString(inverted, 2).PadLeft(8, '0')})");

            Console.ReadKey();
        }
    }
}
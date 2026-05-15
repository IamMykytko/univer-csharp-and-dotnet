using System;

namespace Lab6_Var10_Own1
{
    public readonly struct BitSet8
    {
        private readonly byte bits;   // 8 бітів зберігаємо в byte

        public BitSet8(byte value) => bits = value;
        public BitSet8(int value)  => bits = (byte)value;

        // Зміщення вліво
        public static BitSet8 operator <<(BitSet8 a, int shift) => new((byte)(a.bits << shift));

        // Зміщення вправо
        public static BitSet8 operator >>(BitSet8 a, int shift) => new((byte)(a.bits >> shift));

        // Порівняння ==
        public static bool operator ==(BitSet8 a, BitSet8 b) => a.bits == b.bits;

        // Порівняння !=
        public static bool operator !=(BitSet8 a, BitSet8 b) => a.bits != b.bits;

        // Для коректної роботи в колекціях
        public override readonly bool Equals(object? obj) => obj is BitSet8 other && this == other;

        public override readonly int GetHashCode() => bits.GetHashCode();

        // Зручне виведення у двійковому вигляді
        public override readonly string ToString() => Convert.ToString(bits, 2).PadLeft(8, '0');
    }

    class Program
    {
        static void Main(string[] args)
        {
            BitSet8 a = new(0b00101101);   // 00101101
            BitSet8 b = new(0b00001111);   // 00001111

            Console.WriteLine($"a = {a}");
            Console.WriteLine($"b = {b}");

            Console.WriteLine($"a << 2 = {(a << 2)}");
            Console.WriteLine($"a >> 1 = {(a >> 1)}");

            Console.WriteLine($"a == b ? {(a == b)}");
            Console.WriteLine($"a != b ? {(a != b)}");

            Console.ReadKey();
        }
    }
}
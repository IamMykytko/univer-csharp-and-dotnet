using System;

namespace Lab6_1
{
    internal class Matrix
    {
        const double Eps = 1e-6;

        private double[,] m = new double[2, 2];

        public Matrix() { }

        public Matrix(double m00, double m01, double m10, double m11)
        {
            m[0, 0] = m00;
            m[0, 1] = m01;
            m[1, 0] = m10;
            m[1, 1] = m11;
        }

        public override string ToString()
        {
            return $"{m[0, 0]}\t{m[0, 1]}\n{m[1, 0]}\t{m[1, 1]}";
        }

        public double this[int col, int row]
        {
            get => m[col, row];
            set => m[col, row] = value;
        }

        public static Matrix operator *(Matrix mx, Matrix my)
        {
            return new Matrix(
                mx[0, 0] * my[0, 0] + mx[0, 1] * my[1, 0],
                mx[0, 0] * my[0, 1] + mx[0, 1] * my[1, 1],
                mx[1, 0] * my[0, 0] + mx[1, 1] * my[1, 0],
                mx[1, 0] * my[0, 1] + mx[1, 1] * my[1, 1]);
        }

        public static Matrix operator +(Matrix mx, Matrix my)
        {
            return new Matrix(
                mx[0, 0] + my[0, 0],
                mx[0, 1] + my[0, 1],
                mx[1, 0] + my[1, 0],
                mx[1, 1] + my[1, 1]);
        }

        public static Matrix operator %(Matrix m, int val)
        {
            return new Matrix(
                (int)m[0, 0] % val,
                (int)m[0, 1] % val,
                (int)m[1, 0] % val,
                (int)m[1, 1] % val);
        }

        public static bool operator ==(Matrix mx, Matrix my)
        {            
            return Math.Abs(mx[0, 0] - my[0, 0]) < Eps &&
                Math.Abs(mx[0, 1] - my[0, 1]) < Eps &&
                Math.Abs(mx[1, 0] - my[1, 0]) < Eps &&
                Math.Abs(mx[1, 1] - my[1, 1]) < Eps;
        }

        public static bool operator !=(Matrix mx, Matrix my)
        {
            return !(mx == my);
        }
    }
}
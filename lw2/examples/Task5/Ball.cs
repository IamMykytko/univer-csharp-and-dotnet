namespace Task5
{
    /// <summary>
    /// М'яч на ігровому полі
    /// </summary>
    internal class Ball
    {
        /// <summary>
        /// Координата X (по горизонталі)
        /// </summary>
        public double X { get; set; }

        /// <summary>
        /// Координата Y (по вертикалі)
        /// </summary>
        public double Y { get; set; }

        /// <summary>
        /// Вектор швидкості
        /// </summary>
        public double Vx { get; set; }

        /// <summary>
        /// Вектор швидкості
        /// </summary>
        public double Vy { get; set; }
    }
}

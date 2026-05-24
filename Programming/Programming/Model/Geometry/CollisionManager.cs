namespace Programming.Model
{
    /// <summary>
    /// Содержит методы проверки пересечений фигур.
    /// </summary>
    public static class CollisionManager
    {
        /// <summary>
        /// Проверяет пересечение двух прямоугольников.
        /// </summary>
        /// <param name="rectangle1">Первый прямоугольник.</param>
        /// <param name="rectangle2">Второй прямоугольник.</param>
        /// <returns>true, если прямоугольники пересекаются.</returns>
        public static bool IsCollision(Rectangle rectangle1, Rectangle rectangle2)
        {
            if (rectangle1 == null || rectangle2 == null)
                return false;

            Point2D c1 = rectangle1.Center;
            Point2D c2 = rectangle2.Center;

            double dx = Math.Abs(c1.X - c2.X);
            double dy = Math.Abs(c1.Y - c2.Y);

            double halfWidth1 = rectangle1.Width / 2;
            double halfWidth2 = rectangle2.Width / 2;
            double halfLength1 = rectangle1.Length / 2;
            double halfLength2 = rectangle2.Length / 2;

            bool xIntersection = dx < (halfWidth1 + halfWidth2);
            bool yIntersection = dy < (halfLength1 + halfLength2);

            return xIntersection && yIntersection;
        }

        /// <summary>
        /// Проверяет пересечение двух колец.
        /// </summary>
        /// <param name="ring1">Первое кольцо.</param>
        /// <param name="ring2">Второе кольцо.</param>
        /// <returns>true, если кольца пересекаются.</returns>
        public static bool IsCollision(Ring ring1, Ring ring2)
        {
            if (ring1 == null || ring2 == null)
                return false;

            Point2D c1 = ring1.Center;
            Point2D c2 = ring2.Center;

            double dx = c1.X - c2.X;
            double dy = c1.Y - c2.Y;
            double distance = Math.Sqrt(dx * dx + dy * dy);

            double sumRadii = ring1.OuterRadius + ring2.OuterRadius;

            return distance < sumRadii;
        }
    }
}
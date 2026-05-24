namespace Programming.Model
{
    /// <summary>
    /// Точка в двумерном пространстве.
    /// </summary>
    public class Point2D
    {
        private double _x, _y;

        /// <summary>
        /// Возвращает координату X точки.
        /// </summary>
        public double X
        {
            get {  return _x; }
            private set
            {
                Validator.AssertOnPositiveValue(value , "X");
                _x = value;
            }
        }

        /// <summary>
        /// Возвращает координату Y точки.
        /// </summary>
        public double Y
        {
            get { return _y; }
            private set
            {
                Validator.AssertOnPositiveValue(value, "Y");
                _y = value;
            }
        }

        /// <summary>
        /// Создает экземпляр класса <see cref="Point2D"/>.
        /// </summary>
        /// <param name="x">Координата X. Должна быть положительной.</param>
        /// <param name="y">Координата Y. Должна быть положительной.</param>
        public Point2D(double x, double y)
        {
            X = x;
            Y = y;
        }
    }
}
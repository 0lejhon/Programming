namespace Programming.Model
{
    /// <summary>
    /// Класс кольца.
    /// </summary>
    public class Ring
    {
        private Point2D _center;
        private double _innerRadius;
        private double _outerRadius;

        /// <summary>
        /// Возвращает и задает центр кольца.
        /// </summary>
        public Point2D Center
        {
            get { return _center; }
            set
            {
                if (value == null)
                    throw new ArgumentNullException("Center не может быть null");
                _center = value;
            }
        }

        /// <summary>
        /// Возвращает и задает внутренний радиус кольца. Должен быть положительным и меньше внешнего.
        /// </summary>
        public double InnerRadius
        {
            get { return _innerRadius; }
            set
            {
                ValidateRadius(value, _outerRadius);
                _innerRadius = value;
            }
        }

        /// <summary>
        /// Возвращает и задает внешний радиус кольца. Должен быть положительным и больше внутреннего.
        /// </summary>
        public double OuterRadius
        {
            get { return _outerRadius; }
            set
            {
                ValidateRadius(_innerRadius, value);
                _outerRadius = value;
            }
        }

        /// <summary>
        /// Возвращает площадь кольца.
        /// </summary>
        public double Area
        {
            get
            {
                return Math.PI * (OuterRadius * OuterRadius - InnerRadius * InnerRadius);
            }
        }

        private void ValidateRadius(double inner, double outer)
        {
            if (inner <= 0)
                throw new ArgumentException("InnerRadius должен быть положительным");
            if (outer <= 0)
                throw new ArgumentException("OuterRadius должен быть положительным");
            if (inner >= outer)
                throw new ArgumentException("InnerRadius не может быть больше или равен OuterRadius");
        }

        /// <summary>
        /// Создает экземпляр класса <see cref="Ring"/>.
        /// </summary>
        /// <param name="center">Центр кольца. Не может быть null.</param>
        /// <param name="outerRadius">Внешний радиус. Должен быть положительным.</param>
        /// <param name="innerRadius">Внутренний радиус. Должен быть положительным и меньше внешнего.</param>
        public Ring(Point2D center, double outerRadius, double innerRadius)
        {
            Center = center;
            InnerRadius = innerRadius;
            OuterRadius = outerRadius;
        }
    }
}
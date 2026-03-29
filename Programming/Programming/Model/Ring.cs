namespace Programming.Model
{
    public class Ring
    {
        private Point2D _center;
        private double _innerRadius;
        private double _outerRadius;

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

        public double InnerRadius
        {
            get { return _innerRadius; }
            set
            {
                ValidateRadius(value, _outerRadius);
                _innerRadius = value;
            }
        }

        public double OuterRadius
        {
            get { return _outerRadius; }
            set
            {
                ValidateRadius(_innerRadius, value);
                _outerRadius = value;
            }
        }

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

        public Ring(Point2D center, double outerRadius, double innerRadius)
        {
            Center = center;
            InnerRadius = innerRadius;
            OuterRadius = outerRadius;
        }
    }
}
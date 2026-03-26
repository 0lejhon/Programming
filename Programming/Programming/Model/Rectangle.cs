namespace Programming.Model
{
    public class Rectangle
    {
        private double _length;
        private double _width;
        private string _color;


        public double Length
        {
            get { return _length; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Длина > 0");
                _length = value;
            }
        }
        public double Width
        {
            get { return _width; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Ширина > 0");
                _width = value;
            }
        }
        public string Color
        {
            get; set;
        }

        public Rectangle() { }

        public Rectangle(double length, double width, string color)
        {
            Length = length;
            Width = width;
            Color = color;
        }
    }
}
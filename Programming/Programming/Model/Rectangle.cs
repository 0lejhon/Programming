using System.Net.NetworkInformation;

namespace Programming.Model
{
    public class Rectangle
    {
        private double _length;
        private double _width;
        private string _color;
        private int _id;

        private static int _allRectanglesCount = 0;
        public double Length
        {
            get { return _length; }
            set
            {
                Validator.AssertOnPositiveValue(value, "Length");
                _length = value;
            }
        }
        public double Width
        {
            get { return _width; }
            set
            {
                Validator.AssertOnPositiveValue(value, "Width");
                _width = value;
            }
        }
        public string Color
        {
            get; set;
        }

        public Point2D Center { get; private set; }

        public int Id
        {
            get { return _id; }
        }

        public static int AllRectanglesCount
        {
            get { return _allRectanglesCount; }
        }

        public Rectangle(double length, double width, string color)
        {
            _allRectanglesCount++;
            _id = _allRectanglesCount;

            Length = length;
            Width = width;
            Color = color;

            Center = new Point2D(Length / 2, Width / 2);
        }
    }
}
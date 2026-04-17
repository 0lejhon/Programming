using System.Net.NetworkInformation;

namespace Programming.Model
{
    public class Rectangle
    {
        private double _length;
        private double _width;
        private string _color;
        private int _id;
        private double _x;
        private double _y;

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

        public double X
        {
            get { return _x; }
            set { _x = value; }
        }

        public double Y
        {
            get { return _y; }
            set { _y = value; }
        }

        public static int AllRectanglesCount
        {
            get { return _allRectanglesCount; }
        }

        public Rectangle(double length, double width, string color, double x, double y)
        {
            _allRectanglesCount++;
            _id = _allRectanglesCount;

            Length = length;
            Width = width;
            Color = color;
            X = x;
            Y = y;

            Center = new Point2D(X + Width / 2, Y + Length / 2);
        }

        public override string ToString()
        {
            return $"Id: {Id}, X: {Center.X}, Y: {Center.Y}, W: {Width}, H: {Length}";
        }
    }
}
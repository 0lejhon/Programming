using System.Net.NetworkInformation;

namespace Programming.Model
{
    /// <summary>
    /// Класс прямоугольника.
    /// </summary>
    public class Rectangle
    {
        private double _length;
        private double _width;
        private string _color;
        private int _id;
        private double _x;
        private double _y;

        private static int _allRectanglesCount = 0;

        /// <summary>
        /// Возвращает и задает длину прямоугольника. Должна быть положительной.
        /// </summary>
        public double Length
        {
            get { return _length; }
            set
            {
                Validator.AssertOnPositiveValue(value, "Length");
                _length = value;
            }
        }

        /// <summary>
        /// Возвращает и задает ширину прямоугольника. Должна быть положительной.
        /// </summary>
        public double Width
        {
            get { return _width; }
            set
            {
                Validator.AssertOnPositiveValue(value, "Width");
                _width = value;
            }
        }

        /// <summary>
        /// Возвращает и задает цвет прямоугольника.
        /// </summary>
        public string Color
        {
            get; set;
        }

        /// <summary>
        /// Возвращает центр прямоугольника.
        /// </summary>
        public Point2D Center { get; private set; }

        /// <summary>
        /// Возвращает уникальный идентификатор прямоугольника.
        /// </summary>
        public int Id
        {
            get { return _id; }
        }

        /// <summary>
        /// Возвращает и задает координату X прямоугольника.
        /// </summary>
        public double X
        {
            get { return _x; }
            set { _x = value; }
        }

        /// <summary>
        /// Возвращает и задает координату Y прямоугольника.
        /// </summary>
        public double Y
        {
            get { return _y; }
            set { _y = value; }
        }

        /// <summary>
        /// Возвращает общее количество созданных пряямоугольников.
        /// </summary>
        public static int AllRectanglesCount
        {
            get { return _allRectanglesCount; }
        }

        /// <summary>
        /// Создает экземпляр класса <see cref="Rectangle"/>.
        /// </summary>
        /// <param name="length">Длина. Должна быть положительной.</param>
        /// <param name="width">Ширина. Должна быть положительной.</param>
        /// <param name="color">Цвет прямоугольника.</param>
        /// <param name="x">Координата X.</param>
        /// <param name="y">Координата Y.</param>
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

        /// <summary>
        /// Возвращает строковое представление прямоугольника.
        /// </summary>
        /// <returns>Строка с Id, координатами центра, шириной и длиной.</returns>
        public override string ToString()
        {
            return $"Id: {Id}, X: {Center.X}, Y: {Center.Y}, W: {Width}, H: {Length}";
        }
    }
}
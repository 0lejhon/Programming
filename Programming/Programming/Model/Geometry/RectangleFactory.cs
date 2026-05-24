using System;
using Programming.Model;

namespace Programming
{
    /// <summary>
    /// Фабрика для создания случайных прямоугольников.
    /// </summary>
    public static class RectangleFactory
    {
        private static readonly Random _random = new Random();

        /// <summary>
        /// Создает случайный прямоугольник на холсте заданного размера.
        /// </summary>
        /// <param name="canvasWidth">Ширина холста.</param>
        /// <param name="canvasHeight">Высота холста.</param>
        /// <returns>Новый прямоугольник со случайными размерами, цветом и позицией.</returns>
        public static Model.Rectangle Randomize(int canvasWidth, int canvasHeight)
        {
            string[] colors = { "Red", "Orange", "Yellow", "Green", "LightBlue", "Blue", "Purple" };

            double length = _random.Next(20, 150);
            double width = _random.Next(20, 150);
            string color = colors[_random.Next(colors.Length)];

            int x = _random.Next(0, Math.Max(1, canvasWidth - (int)width));
            int y = _random.Next(0, Math.Max(1, canvasHeight - (int)length));

            return new Model.Rectangle(length, width, color, x, y);
        }
    }
}
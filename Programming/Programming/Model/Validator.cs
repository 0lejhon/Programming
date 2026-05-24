namespace Programming.Model
{
    /// <summary>
    /// Класс для проверки входных значений.
    /// </summary>
    public static class Validator
    {
        /// <summary>
        /// Проверяет, что целое число положительное.
        /// </summary>
        /// <param name="value">Проверяемое значение.</param>
        /// <param name="propertyName">Имя свойства.</param>
        /// <exception cref="ArgumentException">Выбрасывается, если значение меньше или равно 0.</exception>
        public static void AssertOnPositiveValue(int value, string propertyName)
        {
            if (value <= 0)
                throw new ArgumentException($"Значение свойства {propertyName} должно быть больше 0");
        }

        /// <summary>
        /// Проверяет, что число с плявающей точкой положительное.
        /// </summary>
        /// <param name="value">Проверяемое значение.</param>
        /// <param name="propertyName">Имя свойства.</param>
        /// <exception cref="ArgumentException">Выбрасывается, если значение меньше или равно 0.</exception>
        public static void AssertOnPositiveValue(double value, string propertyName)
        {
            if (value <= 0.0)
                throw new ArgumentException($"Значение свойства {propertyName} должно быть больше 0");
        }

        /// <summary>
        /// Проверяет, что целое число в заданном диапазоне.
        /// </summary>
        /// <param name="value">Проверяемое значение.</param>
        /// <param name="min">Минимальное значение.</param>
        /// <param name="max">Максимальное значение.</param>
        /// <param name="propertyName">Имя свойства.</param>
        /// <exception cref="ArgumentException">Выбрасывается, если значение не в заданном диапазоне.</exception>
        public static void AssertValueInRange(int value, int min, int max, string propertyName)
        {
            if ((value < min) || (value > max))
                throw new ArgumentException($"Значение свойства {propertyName} должно находиться в диапазоне от {min} до {max}");
        }

        /// <summary>
        /// Проверяет, что число с плавающей точкой в заданном диапазоне.
        /// </summary>
        /// <param name="value">Проверяемое значение.</param>
        /// <param name="min">Минимальное значение.</param>
        /// <param name="max">Максимальное значение.</param>
        /// <param name="propertyName">Имя свойства.</param>
        /// <exception cref="ArgumentException">Выбрасывается, если значение не в заданном диапазоне.</exception>
        public static void AssertValueInRange(double value, int min, int max, string propertyName)
        {
            if ((value < min) || (value > max))
                throw new ArgumentException($"Значение свойства {propertyName} должно находиться в диапазоне от {min} до {max}");
        }
    }
}
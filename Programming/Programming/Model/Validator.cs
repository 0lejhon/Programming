namespace Programming.Model
{
    public static class Validator
    {
        public static void AssertOnPositiveValue(int value, string propertyName)
        {
            if (value <= 0)
                throw new ArgumentException($"Значение свойства {propertyName} должно быть больше 0");
        }

        public static void AssertOnPositiveValue(double value, string propertyName)
        {
            if (value <= 0.0)
                throw new ArgumentException($"Значение свойства {propertyName} должно быть больше 0");
        }

        public static void AssertValueInRange(int value, int min, int max, string propertyName)
        {
            if ((value < min) || (value > max))
                throw new ArgumentException($"Значение свойства {propertyName} должно находиться в диапазоне от {min} до {max}");
        }

        public static void AssertValueInRange(double value, int min, int max, string propertyName)
        {
            if ((value < min) || (value > max))
                throw new ArgumentException($"Значение свойства {propertyName} должно находиться в диапазоне от {min} до {max}");
        }
    }
}
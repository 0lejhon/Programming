namespace Programming.Model
{
    /// <summary>
    /// Класс песни.
    /// </summary>
    public class Song
    {
        private string _title;
        private string _artist;
        private int _durationSeconds;
        private int _year;

        /// <summary>
        /// Возвращает и задает название песни. Не пустое.
        /// </summary>
        public string Title
        {
            get { return _title; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Название не может быть пустым");
                _title = value.Trim();
            }
        }

        /// <summary>
        /// Возвращает и задает исполнителя. Не пустое.
        /// </summary>
        public string Artist
        {
            get { return _artist; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Исполнитель не может быть пустым");
                _artist = value.Trim();
            }
        }

        /// <summary>
        /// Возвращает и задает длительность в секундах. Должна быть положительной.
        /// </summary>
        public int DurationSeconds
        {
            get { return _durationSeconds; }
            set
            {
                Validator.AssertOnPositiveValue(value, "DurationSeconds");
                _durationSeconds = value;
            }
        }

        /// <summary>
        /// Возвращает и задает год выпуска. От 1900 до 2026.
        /// </summary>
        public int Year
        {
            get { return _year; }
            set
            {
                Validator.AssertValueInRange(value, 1900, 2026, "Year");
                _year = value;
            }
        }

        /// <summary>
        /// Создает пустой экземпляр класса <see cref="Song"/>.
        /// </summary>
        public Song() { }

        /// <summary>
        /// Создает экземпляр класса <see cref="Song"/>.
        /// </summary>
        /// <param name="title">Название. Не пустое.</param>
        /// <param name="artist">Исполнитель. Не пустое.</param>
        /// <param name="durationSeconds">Длительность в секундах. Должна быть положительной.</param>
        /// <param name="year">Год выпуска. От 1900 до 2026.</param>
        public Song(string title, string artist, int durationSeconds, int year)
        {
            Title = title;
            Artist = artist;
            DurationSeconds = durationSeconds;
            Year = year;
        }
    }
}
using System.ComponentModel.DataAnnotations;

namespace Programming.Model
{
    /// <summary>
    /// Класс фильма.
    /// </summary>
    public class Movie
    {
        private string _title;
        private int _duration;
        private int _releaseYear;
        private string _genre;
        private double _rating;

        /// <summary>
        /// Возвращает и задает название фильма.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Возвращает и задает длительность в минутах. Должна быть положительной.
        /// </summary>
        public int DurationMinutes
        {
            get { return _duration; }
            set
            {
                Validator.AssertOnPositiveValue(value, "DurationMinutes");
                _duration = value;
            }
        }

        /// <summary>
        /// Возвращает и задает год выпуска. От 1900 до 2026.
        /// </summary>
        public int ReleaseYear
        {
            get { return _releaseYear; }
            set
            {
                Validator.AssertValueInRange(value, 1900, 2026, "ReleaseYear");
                _releaseYear = value;
            }
        }

        /// <summary>
        /// Возвращает и задает жанр фильма.
        /// </summary>
        public string Genre { get; set; }

        /// <summary>
        /// Возвращает и задает рейтинг. ОТ 1 до 10.
        /// </summary>
        public double Rating
        {
            get { return _rating; }
            set
            {
                Validator.AssertValueInRange(value, 1, 10, "Rating");
                _rating = value;
            }
        }

        /// <summary>
        /// Создает пустой экземпляр класса <see cref="Movie"/>.
        /// </summary>
        public Movie() { }

        /// <summary>
        /// Создает экземпляр класса <see cref="Movie"/>.
        /// </summary>
        /// <param name="title">Название фильма.</param>
        /// <param name="duration">Длительность в минутах. Должна быть положительной.</param>
        /// <param name="releaseYear">Год выпуска. От 1900 до 2026.</param>
        /// <param name="genre">Жанр фильма.</param>
        /// <param name="rating">Рейтинг. От 1 до 10.</param>
        public Movie(string title, int duration, int releaseYear, string genre, double rating)
        {
            Title = title;
            DurationMinutes = duration;
            ReleaseYear = releaseYear;
            Genre = genre;
            Rating = rating;
        }
    }
}
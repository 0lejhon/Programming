namespace Programming.Model
{
    public class Movie
    {
        private string _title;
        private int _duration;
        private int _releaseYear;
        private string _genre;
        private double _rating;


        public string Title { get; set; }
        public int DurationMinutes
        {
           get { return _duration; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Длительность > 0");
                _duration = value;
            }
        }
        public int ReleaseYear
        {
            get { return _releaseYear; }
            set
            {
                if (value < 1900 && value > 2026)
                    throw new ArgumentException("Год выпуска 1900-2026");
                _releaseYear = value;
            }
        }
        public string Genre { get; set; }
        public double Rating
        {
            get { return _rating; }
            set
            {
                if (value < 0 && value > 10)
                    throw new ArgumentException("Рейтинг 0-10");
                _rating = value;
            }
        }

        public Movie() { }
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
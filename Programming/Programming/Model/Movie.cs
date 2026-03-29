using System.ComponentModel.DataAnnotations;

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
                Validator.AssertOnPositiveValue(value, "DurationMinutes");
                _duration = value;
            }
        }
        public int ReleaseYear
        {
            get { return _releaseYear; }
            set
            {
                Validator.AssertValueInRange(value, 1900, 2026, "ReleaseYear");
                _releaseYear = value;
            }
        }
        public string Genre { get; set; }
        public double Rating
        {
            get { return _rating; }
            set
            {
                Validator.AssertValueInRange(value, 1, 10, "Rating");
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
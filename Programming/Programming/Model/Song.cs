namespace Programming.Model
{
    public class Song
    {
        private string _title;
        private string _artist;
        private int _durationSeconds;
        private int _year;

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

        public int DurationSeconds
        {
            get { return _durationSeconds; }
            set
            {
                Validator.AssertOnPositiveValue(value, "DurationSeconds");
                _durationSeconds = value;
            }
        }

        public int Year
        {
            get { return _year; }
            set
            {
                Validator.AssertValueInRange(value, 1900, 2026, "Year");
                _year = value;
            }
        }

        public Song() { }

        public Song(string title, string artist, int durationSeconds, int year)
        {
            Title = title;
            Artist = artist;
            DurationSeconds = durationSeconds;
            Year = year;
        }
    }
}
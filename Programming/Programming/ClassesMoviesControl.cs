using Programming.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Programming
{
    /// <summary>
    /// Элемент управления демонстрацией работы с фильмами.
    /// </summary>
    public partial class ClassesMoviesControl : UserControl
    {
        /// <summary>
        /// Создает экземпляр класса <see cref="ClassesMoviesControl"/>.
        /// </summary>
        public ClassesMoviesControl()
        {
            InitializeComponent();

            _movies = new Movie[5];
            _movies[0] = new Movie { Title = "Dune: Part Two", DurationMinutes = 166, ReleaseYear = 2024, Genre = "Sci-Fi", Rating = 8.6 };
            _movies[1] = new Movie { Title = "Poor Things", DurationMinutes = 141, ReleaseYear = 2023, Genre = "Fantasy", Rating = 8.9 };
            _movies[2] = new Movie { Title = "Furiose: Mad Max Saga", DurationMinutes = 148, ReleaseYear = 2024, Genre = "Action", Rating = 8.0 };
            _movies[3] = new Movie { Title = "Wonka", DurationMinutes = 116, ReleaseYear = 2023, Genre = "Musical", Rating = 7.8 };
            _movies[4] = new Movie { Title = "The Holdovers", DurationMinutes = 133, ReleaseYear = 2023, Genre = "Drama", Rating = 8.5 };

            MoviesListBox.Items.AddRange(new object[] { "Movie 1", "Movie 2", "Movie 3", "Movie 4", "Movie 5" });
        }
        private Movie[] _movies;
        private Movie _currentMovie;


        private void MoviesListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (MoviesListBox.SelectedIndex >= 0)
            {
                _currentMovie = _movies[MoviesListBox.SelectedIndex];
                UpdateMovieFields();
            }
        }

        private void UpdateMovieFields()
        {
            TitleTextBox.Text = _currentMovie.Title;
            DurationTextBox.Text = _currentMovie.DurationMinutes.ToString();
            YearTextBox.Text = _currentMovie.ReleaseYear.ToString();
            GenreTextBox.Text = _currentMovie.Genre;
            RatingTextBox.Text = _currentMovie.Rating.ToString();
        }

        private void TitleTextBox_TextChanged(object sender, EventArgs e)
        {
            _currentMovie.Title = TitleTextBox.Text;
        }

        private void DurationTextBox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                int duration = int.Parse(DurationTextBox.Text);
                if (duration > 0)
                {
                    _currentMovie.DurationMinutes = duration;
                    DurationTextBox.BackColor = AppColors.Valid;
                }
                else
                {
                    throw new Exception();
                }
            }
            catch
            {
                DurationTextBox.BackColor = AppColors.Invalid;
            }
        }

        private void YearTextBox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                int year = int.Parse(YearTextBox.Text);
                if (year >= 1900 && year <= 2026)
                {
                    _currentMovie.ReleaseYear = year;
                    YearTextBox.BackColor = AppColors.Valid;
                }
                else
                {
                    throw new Exception();
                }
            }
            catch
            {
                YearTextBox.BackColor = AppColors.Invalid;
            }
        }

        private void GenreTextBox_TextChanged(object sender, EventArgs e)
        {

            _currentMovie.Genre = GenreTextBox.Text;
        }

        private void RatingTextBox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                double rating = double.Parse(RatingTextBox.Text);
                if (rating >= 0 && rating <= 10)
                {
                    _currentMovie.Rating = rating;
                    RatingTextBox.BackColor = AppColors.Valid;
                }
                else
                {
                    throw new ArgumentException("Рейтинг 0-10");
                }
            }
            catch
            {
                RatingTextBox.BackColor = AppColors.Invalid;
            }
        }

        private int FindMovieWithMaxRating()
        {
            int maxIndex = 0;
            for (int i = 1; i < _movies.Length; i++)
            {
                if (_movies[i].Rating > _movies[maxIndex].Rating)
                {
                    maxIndex = i;
                }
            }
            return maxIndex;
        }
        private void FindMovieBtn_Click(object sender, EventArgs e)
        {
            int maxRatingIndex = FindMovieWithMaxRating();
            MoviesListBox.SelectedIndex = maxRatingIndex;
        }
    }
}

using Microsoft.Maui.Controls;
using Movies.Help;
using Movies.Models;
using Movies.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Movies.ViewModels
{
    public class MovieViewModel : INotifyPropertyChanged
    {
        private readonly Data data = new Data();

        private Movie movie;
        public Movie Movie
        {
            get => movie;
            set { movie = value; OnPropertyChanged(); }
        }

        private string pageTitle;
        public string PageTitle
        {
            get => pageTitle;
            set { pageTitle = value; OnPropertyChanged(); }
        }
        private bool isFilm;
        public bool IsFilm
        {
            get => isFilm;
            set { isFilm = value; OnPropertyChanged(); }
        }

        private bool isDirector;
        public bool IsDirector
        {
            get => isDirector;
            set { isDirector = value; OnPropertyChanged(); }
        }

        public ObservableCollection<string> Genres { get; private set; }
        public ObservableCollection<Director> Directors { get; private set; } = new ObservableCollection<Director>();
        private Movie originalMovie;
        public ICommand SaveCommand { get; private set; }
        public ICommand ResetCommand { get; }

        public MovieViewModel()
        {
            Movie = new Movie();
            Genres = new ObservableCollection<string>();
            Directors = new ObservableCollection<Director>();
            SaveCommand = new Command(async () => await SaveAsync());
            ResetCommand = new Command(() => ResetFields());
        }
        

        public async Task LoadDataAsync(Movie movieToEdit)
        {
            Genres.Clear();
            foreach (var genre in Genre.Genres)
                Genres.Add(genre);

            var directorsList = await data.GetDirectorsAsync();
            Directors.Clear();
            foreach (var d in directorsList)
                Directors.Add(d);

            if (movieToEdit != null)
            {
                originalMovie = CloneMovie(movieToEdit);
                Movie = movieToEdit;

                SelectedGenreIndex = Genres.IndexOf(Movie.Genre);
                SelectedDirectorIndex = Directors.IndexOf(Directors.FirstOrDefault(d => d.Id == Movie.Director?.Id));
            }
            else
            {
                Movie = new Movie();
                originalMovie = CloneMovie(Movie);
            }
            OnPropertyChanged(nameof(Movie));
        }

        private Movie CloneMovie(Movie source)
        {
            return new Movie
            {
                Id = source.Id,
                Title = source.Title,
                Year = source.Year,
                Rating = source.Rating,
                IsReleased = source.IsReleased,
                Duration = source.Duration,
                Genre = source.Genre,
                Director = source.Director,
                DirectorId = source.DirectorId
            };
        }

        private int selectedGenreIndex = -1;
        public int SelectedGenreIndex
        {
            get => selectedGenreIndex;
            set
            {
                if (selectedGenreIndex != value)
                {
                    selectedGenreIndex = value;
                    OnPropertyChanged();
                    if (Genres != null && selectedGenreIndex >= 0 && selectedGenreIndex < Genres.Count)
                    {
                        Movie.Genre = Genres[selectedGenreIndex];
                    }
                }
            }
        }
        private int selectedDirectorIndex = -1;
        public int SelectedDirectorIndex
        {
            get => selectedDirectorIndex;
            set
            {
                if (selectedDirectorIndex != value)
                {
                    selectedDirectorIndex = value;
                    OnPropertyChanged();
                    if (Directors != null && selectedDirectorIndex >= 0 && selectedDirectorIndex < Directors.Count)
                    {
                        Movie.Director = Directors[selectedDirectorIndex];
                    }
                }
            }
        }


        private async Task SaveAsync()
        {
            if (Movie == null) return;

            if (Movie.Id == 0)
                await data.AddMovieAsync(Movie);
            else
                await data.EditMovieAsync(Movie);

           
        }
        private void ResetFields()
        {
            if (originalMovie != null)
            {
                Movie = CloneMovie(originalMovie);

                SelectedGenreIndex = Genres.IndexOf(Movie.Genre);
                SelectedDirectorIndex = Directors.IndexOf(Directors.FirstOrDefault(d => d.Id == Movie.Director?.Id));

                OnPropertyChanged(nameof(Movie));
            }
            else
            {
                Movie = new Movie();
                SelectedGenreIndex = -1;
                SelectedDirectorIndex = -1;

                OnPropertyChanged(nameof(Movie));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            var handler = PropertyChanged;
            if (handler != null)
                handler(this, new PropertyChangedEventArgs(propertyName));
        }

    }
}
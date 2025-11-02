using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using Movies.Models;
using Movies.Services;
using Movies.Views;

namespace Movies.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly Data data;

        public ObservableCollection<Movie> Movies { get; private set; } = new();
        public ObservableCollection<Movie> FeaturedMovies5Years { get; } = new();
        public ObservableCollection<Movie> FeaturedMovies10Years { get; } = new();
        public ObservableCollection<Movie> FeaturedMovies15Years { get; } = new();

        public ObservableCollection<Movie> SelectedFeaturedMovies { get; private set; } = new();

        private int selectedPeriod = 5;

        public ObservableCollection<Director> Directors { get; private set; } = new();

        private Movie selectedMovie;
        public Movie SelectedMovie
        {
            get => selectedMovie;
            set
            {
                if (selectedMovie != value)
                {
                    selectedMovie = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsMovieSelected));
                }
            }
        }

        private Director selectedDirector;
        public Director SelectedDirector
        {
            get => selectedDirector;
            set
            {
                if (selectedDirector != value)
                {
                    selectedDirector = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsDirectorSelected));
                }
            }
        }

        public bool IsMovieSelected => SelectedMovie != null;
        public bool IsDirectorSelected => SelectedDirector != null;

        public ICommand AddMovieCommand { get; }
        public ICommand EditMovieCommand { get; }
        public ICommand DeleteMovieCommand { get; }

        public ICommand AddDirectorCommand { get; }
        public ICommand EditDirectorCommand { get; }
        public ICommand DeleteDirectorCommand { get; }

        public ICommand Show5YearsCommand { get; }
        public ICommand Show10YearsCommand { get; }
        public ICommand Show15YearsCommand { get; }

        public MainViewModel()
        {
            data = new Data();

            AddMovieCommand = new Command(async () => await AddMovie());
            EditMovieCommand = new Command(async () => await EditMovie(), () => IsMovieSelected);
            DeleteMovieCommand = new Command(async () => await DeleteMovie(), () => IsMovieSelected);

            AddDirectorCommand = new Command(async () => await AddDirector());
            EditDirectorCommand = new Command(async () => await EditDirector(), () => IsDirectorSelected);
            DeleteDirectorCommand = new Command(async () => await DeleteDirector(), () => IsDirectorSelected);

            Show5YearsCommand = new Command(() => SetFeaturedPeriod(5));
            Show10YearsCommand = new Command(() => SetFeaturedPeriod(10));
            Show15YearsCommand = new Command(() => SetFeaturedPeriod(15));
        }

        public async Task LoadDataAsync()
        {
            await data.InitializeAsync();

            var directors = await data.GetDirectorsAsync();
            Directors.Clear();
            foreach (var director in directors)
            {
                Directors.Add(director);
            }

            var movies = await data.GetMoviesAsync();
            Movies.Clear();

            foreach (var movie in movies)
            {
                movie.Director = directors.FirstOrDefault(d => d.Id == movie.DirectorId);
                Movies.Add(movie);
            }

            UpdateFeaturedMovies();
            SetFeaturedPeriod(5);
        }

        private void UpdateFeaturedMovies()
        {
            DateTime now = DateTime.Now;

            var fiveYearsAgo = now.AddYears(-5).Year;
            FeaturedMovies5Years.Clear();
            foreach (var m in Movies.Where(m => m.Rating > 8 && m.Year >= fiveYearsAgo)
                                   .OrderByDescending(m => m.Rating)
                                   .Take(5))
                FeaturedMovies5Years.Add(m);

            var tenYearsAgo = now.AddYears(-10).Year;
            FeaturedMovies10Years.Clear();
            foreach (var m in Movies.Where(m => m.Rating > 8 && m.Year >= tenYearsAgo)
                                   .OrderByDescending(m => m.Rating)
                                   .Take(5))
                FeaturedMovies10Years.Add(m);

            var fifteenYearsAgo = now.AddYears(-15).Year;
            FeaturedMovies15Years.Clear();
            foreach (var m in Movies.Where(m => m.Rating > 8 && m.Year >= fifteenYearsAgo)
                                   .OrderByDescending(m => m.Rating)
                                   .Take(5))
                FeaturedMovies15Years.Add(m);
        }

        private void SetFeaturedPeriod(int years)
        {
            selectedPeriod = years;
            SelectedFeaturedMovies.Clear();

            var source = years switch
            {
                5 => FeaturedMovies5Years,
                10 => FeaturedMovies10Years,
                15 => FeaturedMovies15Years,
                _ => FeaturedMovies5Years
            };

            foreach (var m in source)
                SelectedFeaturedMovies.Add(m);

            OnPropertyChanged(nameof(SelectedFeaturedMovies));
        }

        private async Task AddMovie()
        {
            await Application.Current.MainPage.Navigation.PushAsync(new EditPage(null, "Film", "Add"));
        }

        private async Task EditMovie()
        {
            if (SelectedMovie == null) return;
            await Application.Current.MainPage.Navigation.PushAsync(new EditPage(selectedMovie, "Film", "Edit"));
        }

        private async Task DeleteMovie()
        {
            if (!IsMovieSelected)
                return;

            bool confirm = await Application.Current.MainPage.DisplayAlert(
                "Подтверждение удаления",
                $"Вы действительно хотите удалить фильм \"{SelectedMovie.Title}\"?",
                "Да",
                "Нет");

            if (!confirm)
                return;

            await data.DeleteMovieAsync(SelectedMovie.Id);
            Movies.Remove(SelectedMovie);
            SelectedMovie = null;
        }

        private async Task AddDirector()
        {
            await Application.Current.MainPage.Navigation.PushAsync(new EditPage(null, "Director", "Add"));
        }

        private async Task EditDirector()
        {
            if (SelectedDirector == null) return;
            await Application.Current.MainPage.Navigation.PushAsync(new EditPage(selectedDirector, "Director", "Edit"));
        }

        private async Task DeleteDirector()
        {
            if (!IsDirectorSelected)
                return;

            bool confirm = await Application.Current.MainPage.DisplayAlert(
                "Подтверждение удаления",
                $"Вы действительно хотите удалить режиссера \"{SelectedDirector.Name}\"?",
                "Да",
                "Нет");

            if (!confirm)
                return;

            var (success, errorMessage) = await data.DeleteDirectorAsync(SelectedDirector.Id);
            if (!success)
            {
                await Application.Current.MainPage.DisplayAlert("Ошибка", errorMessage, "OK");
                return;
            }

            Directors.Remove(SelectedDirector);
            SelectedDirector = null;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

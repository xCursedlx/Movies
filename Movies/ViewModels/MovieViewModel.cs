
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


        public ICommand SaveCommand { get; private set; }

        public MovieViewModel()
        {
            Movie = new Movie();
            Genres = new ObservableCollection<string>();
            Directors = new ObservableCollection<Director>();
            SaveCommand = new Command(async () => await SaveAsync());
        }

        public async Task LoadDataAsync()
        {
            Genres.Clear();
            foreach (var genre in Genre.Genres)
                Genres.Add(genre);

            Directors.Clear();
            var loadedDirectors = await data.GetDirectorsAsync();
            foreach (var director in loadedDirectors)
                Directors.Add(director);
           
            Debug.WriteLine($"Loaded directors count: {Directors.Count}");
        }


        private async Task SaveAsync()
        {
            if (Movie == null) return;

            if (Movie.Id == 0)
                await data.AddMovieAsync(Movie);
            else
                await data.EditMovieAsync(Movie);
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

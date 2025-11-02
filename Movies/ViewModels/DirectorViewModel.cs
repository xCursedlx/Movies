using Microsoft.Maui.Controls;
using Movies.Help;
using Movies.Models;
using Movies.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;


namespace Movies.ViewModels
{

    public class DirectorViewModel : INotifyPropertyChanged
    {
        private readonly Data data = new Data();

        private Director director;
        public Director Director
        {
            get => director;
            set { director = value; OnPropertyChanged(); }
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

        public ObservableCollection<Director> Directors { get; private set; } = new ObservableCollection<Director>();

        public ObservableCollection<string> Genres { get; set; } = new ObservableCollection<string>();

        public ICommand SaveCommand { get; }

        public DirectorViewModel()
        {
            Director = new Director();
            SaveCommand = new Command(async () => await SaveAsync());
        }

        public async Task LoadDirectorsAsync()
        {
            Genres.Clear();
            foreach (var genre in Genre.Genres)
                Genres.Add(genre);

            var directorsList = await data.GetDirectorsAsync();
            Directors.Clear();
            foreach (var d in directorsList)
                Directors.Add(d);
        }

        private async Task SaveAsync()
        {
            if (Director == null) return;

            if (Director.Id == 0)
                await data.AddDirectorAsync(Director);
            else
                await data.EditDirectorAsync(Director);

            await LoadDirectorsAsync();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = "") =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

}

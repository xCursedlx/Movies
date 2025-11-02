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
        private Director originalDirector;

        public ObservableCollection<Director> Directors { get; private set; } = new ObservableCollection<Director>();

        public ObservableCollection<string> Genres { get; set; } = new ObservableCollection<string>();

        public ICommand SaveCommand { get; }
        public ICommand ResetCommand { get; }

        public DirectorViewModel()
        {
            Director = new Director();
            SaveCommand = new Command(async () => await SaveAsync());
            ResetCommand = new Command(ResetFields);
        }

        public async Task LoadDirectorsAsync(Director directorToEdit)
        {
            Genres.Clear();
            foreach (var genre in Genre.Genres)
                Genres.Add(genre);

            var directorsList = await data.GetDirectorsAsync();
            Directors.Clear();
            foreach (var d in directorsList)
                Directors.Add(d);

            if (directorToEdit != null)
            {
                originalDirector = CloneDirector(directorToEdit);
                Director = directorToEdit;

                SelectedMainGenreIndex = Genres.IndexOf(Director.MainGenre);
            }
            else
            {
                Director = new Director();
                originalDirector = CloneDirector(Director);
            }
            OnPropertyChanged(nameof(Director));
        }

        private async Task SaveAsync()
        {
            if (Director == null) return;

            if (Director.Id == 0)
                await data.AddDirectorAsync(Director);
            else
                await data.EditDirectorAsync(Director);

        }
        private int selectedMainGenreIndex = -1;
        public int SelectedMainGenreIndex
        {
            get => selectedMainGenreIndex;
            set
            {
                if (selectedMainGenreIndex != value)
                {
                    selectedMainGenreIndex = value;
                    OnPropertyChanged();
                    if (Genres != null && selectedMainGenreIndex >= 0 && selectedMainGenreIndex < Genres.Count)
                    {
                        Director.MainGenre = Genres[selectedMainGenreIndex];
                    }
                }
            }
        }

        private void ResetFields()
        {
            if (originalDirector != null)
            {
                Director = CloneDirector(originalDirector);
                SelectedMainGenreIndex = Genres.IndexOf(Director.MainGenre);
                OnPropertyChanged(nameof(Director));
            }
            else
            {
                Director = new Director();
                SelectedMainGenreIndex = -1;
                OnPropertyChanged(nameof(Director));
            }
        }

        private Director CloneDirector(Director source)
        {
            return new Director
            {
                Id = source.Id,
                Name = source.Name,
                BirthYear = source.BirthYear,
                IsActive = source.IsActive,
                NumberOfAwards = source.NumberOfAwards,
                MainGenre = source.MainGenre
            };
        }


        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = "") =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

}
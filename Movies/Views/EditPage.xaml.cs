
using Movies.Models;
using Movies.Services;
using Movies.ViewModels;

namespace Movies.Views
{
    public partial class EditPage : ContentPage
    {
        public EditPage(object item, string itemType, string mode)
        {
            InitializeComponent();

            if (itemType == "Film")
            {
                var vm = new MovieViewModel();
                vm.IsFilm = true;
                vm.IsDirector = false;
                vm.PageTitle = mode == "Add" ? "Добавить фильм" : "Редактировать фильм";
                
                if (item != null)
                    vm.Movie = (Movie)item;
                BindingContext = vm;
            }
            else if (itemType == "Director")
            {
                var vm = new DirectorViewModel();
                vm.IsFilm = false;
                vm.IsDirector = true;
                vm.PageTitle = mode == "Add" ? "Добавить режиссера" : "Редактировать режиссера";
                if (item != null)
                    vm.Director = (Director)item;
                BindingContext = vm;
            }
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            if (BindingContext is MovieViewModel movieVm)
            {
                await movieVm.LoadDataAsync(movieVm.Movie);
            }
            else if (BindingContext is DirectorViewModel directorVm)
            {
                await directorVm.LoadDirectorsAsync(directorVm.Director);
            }
        }
    }
}


using Movies.ViewModels;
using System;
using Microsoft.Maui.Controls;

namespace Movies.Views
{
    public partial class MainPage : ContentPage
    {
        private MainViewModel viewModel;

        public MainPage()
        {
            InitializeComponent();
            viewModel = new MainViewModel();
            BindingContext = viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await viewModel.LoadDataAsync();
        }
    }
}

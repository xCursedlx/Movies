
using Movies.Help;
using Movies.Models;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;


namespace Movies.Services
{
    public class Data
    {
        private readonly string moviesFilePath;
        private readonly string directorsFilePath;

        private List<Movie> movies = new List<Movie>();
        private List<Director> directors = new List<Director>();

        public Data()
        {
            var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            moviesFilePath = Path.Combine(appDataPath, "movies.json");
            directorsFilePath = Path.Combine(appDataPath, "directors.json");
        }



        public async Task InitializeAsync()
        {
            directors = await LoadAsync<Director>(directorsFilePath) ?? new List<Director>();
            movies = await LoadAsync<Movie>(moviesFilePath) ?? new List<Movie>();


            if (movies.Count == 0 && directors.Count == 0)
            {
                directors.AddRange(new[]
                {
                new Director { Id = 1, Name = "Ivan Ivanov", BirthYear = 1992, IsActive = true, NumberOfAwards = 24, MainGenre = "Action" },
                new Director { Id = 2, Name = "Fedor Fedorov", BirthYear = 1982, IsActive = true, NumberOfAwards = 50, MainGenre = "Drama" },
                new Director { Id = 3, Name = "Petr Petrov", BirthYear = 1999, IsActive = true, NumberOfAwards = 32, MainGenre = "Thriller" }
            });

                movies.AddRange(new[]
                {
                new Movie { Id = 1, Title = "Кубырь", Year = 2020, DirectorId = 1, Rating = 8.8, IsReleased = true, Duration = 148, Genre = "Action" },
                new Movie { Id = 2, Title = "Лотосы", Year = 2023, DirectorId = 2, Rating = 8.1, IsReleased = true, Duration = 127, Genre = "Drama" },
                new Movie { Id = 3, Title = "Три медведя", Year = 2018, DirectorId = 3, Rating = 8.9, IsReleased = true, Duration = 154, Genre = "Thriller" }
            });

                await SaveDirectorsAsync();
                await SaveMoviesAsync();
            }
        }
        public Task<List<string>> GetGenresAsync()
        {
            return Task.FromResult(new List<string>(Genre.Genres));
        }

        public async Task<List<Movie>> GetMoviesAsync() => await LoadAsync<Movie>(moviesFilePath);

        public Task<Movie> GetMovieByIdAsync(int id) =>
            Task.FromResult(movies.FirstOrDefault(m => m.Id == id));


        public async Task AddMovieAsync(Movie movie)
        {
            if (movie.Title == "" || movie.Year < 1500 || movie.Duration == null || movie.Genre == null || movie.Director == null)
            {
                Application.Current.MainPage.DisplayAlert("Ошибка", " Не все данные введены корректно", "OK");
                return;
            }
            if (movie.IsReleased == true && movie.Year > 2025)
            {
                Application.Current.MainPage.DisplayAlert("Ошибка", "Фильм из будущего выпущен?", "OK");
                return;
            }
            movies = await GetMoviesAsync();
            movie.DirectorId = movie.Director.Id;
            movie.Id = movies.Any() ? movies.Max(m => m.Id) + 1 : 1;
            movies.Add(movie);
            await SaveMoviesAsync();
            await Application.Current.MainPage.DisplayAlert("Сохранено", "Фильм успешно сохранён", "OK");
        }


        public async Task EditMovieAsync(Movie movie)
        {
            if (movie.Title == "" || movie.Year < 1500 || movie.Duration == null || movie.Genre == null || movie.Director == null)
            {
                Application.Current.MainPage.DisplayAlert("Ошибка", " Не все данные введены корректно", "OK");
                return;
            }
            if (movie.IsReleased == true && movie.Year > 2025)
            {
                Application.Current.MainPage.DisplayAlert("Ошибка", "Фильм из будущего выпущен?", "OK");
                return;
            }
            movies = await GetMoviesAsync();
            if (movie.Director == null || movie.Genre == null) return;
            movie.DirectorId = movie.Director.Id;
            var existing = movies.FirstOrDefault(m => m.Id == movie.Id);
            if (existing != null)
            {
                int index = movies.IndexOf(existing);
                movies[index] = movie;
                await SaveMoviesAsync();
                await Application.Current.MainPage.DisplayAlert("Сохранено", "Фильм успешно сохранён", "OK");
            }
        }


        public async Task DeleteMovieAsync(int id)
        {
            movies.RemoveAll(m => m.Id == id);
            await SaveMoviesAsync();
        }


        public async Task<List<Director>> GetDirectorsAsync() => await LoadAsync<Director>(directorsFilePath);


        public Task<Director> GetDirectorByIdAsync(int id) =>
            Task.FromResult(directors.FirstOrDefault(d => d.Id == id));


        public async Task AddDirectorAsync(Director director)
        {
            
            if (director.Name == "" || director.BirthYear <= 1500 || director.BirthYear >= 2018 || director.MainGenre == null)
            {
                Application.Current.MainPage.DisplayAlert("Ошибка", " Не все данные введены корректно", "OK");
                return;
            }
            directors = await GetDirectorsAsync();
            director.Id = directors.Any() ? directors.Max(d => d.Id) + 1 : 1;
            directors.Add(director);
            await SaveDirectorsAsync();
            await Application.Current.MainPage.DisplayAlert("Сохранено", "Режиссер успешно сохранён", "OK");
        }


        public async Task EditDirectorAsync(Director director)
        {
            if (director.Name == "" || director.BirthYear <= 1500 || director.BirthYear >= 2018 || director.MainGenre == null)
            {
                Application.Current.MainPage.DisplayAlert("Ошибка", " Не все данные введены корректно", "OK");
                return;
            }
            directors = await GetDirectorsAsync();
            if (director.MainGenre == null) return;
            var existing = directors.FirstOrDefault(d => d.Id == director.Id);
            if (existing != null)
            {
                int index = directors.IndexOf(existing);
                directors[index] = director;
                await SaveDirectorsAsync();
                await Application.Current.MainPage.DisplayAlert("Сохранено", "Режиссер успешно сохранён", "OK");
            }
        }


        public async Task<(bool success, string errorMessage)> DeleteDirectorAsync(int id)
        {
            var linkMovies = movies.Where(m => m.DirectorId == id).ToList();
            if (linkMovies.Any())
            {
                string movieTitles = string.Join(", ", linkMovies.Select(m => m.Title));
                return (false, $"Нельзя удалить режиссера, у которого есть фильмы: {movieTitles}");
            }

            directors.RemoveAll(d => d.Id == id);
            await SaveDirectorsAsync();
            return (true, null);
        }


        private async Task<List<T>> LoadAsync<T>(string path)
        {
            if (!File.Exists(path))
                return null;
            using var stream = File.OpenRead(path);
            return await JsonSerializer.DeserializeAsync<List<T>>(stream);
        }

        private async Task SaveMoviesAsync()
        {
            using var stream = File.Create(moviesFilePath);
            await JsonSerializer.SerializeAsync(stream, movies, new JsonSerializerOptions { WriteIndented = true });

        }

        private async Task SaveDirectorsAsync()
        {
            using var stream = File.Create(directorsFilePath);
            await JsonSerializer.SerializeAsync(stream, directors, new JsonSerializerOptions { WriteIndented = true });
        }
    }
}

using LibraryApp.Data;
using LibraryApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Windows;

namespace LibraryApp;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        LoadData();

        SearchBox.TextChanged += (s, e) => ApplyFilter();
        GenreFilter.SelectionChanged += GenreFilter_SelectionChanged;
        AuthorFilter.SelectionChanged += AuthorFilter_SelectionChanged;
    }

    private void LoadData()
    {
        using var db = new LibraryContext();
        db.Database.EnsureCreated();

        if (!db.Authors.Any())
        {
            var author = new Author
            {
                FirstName = "Лев",
                LastName = "Толстой",
                BirthDate = new DateTime(1828, 9, 9),
                Country = "Россия"
            };
            var genre = new Genre
            {
                Name = "Роман",
                Description = "Художественная литература"
            };
            db.Authors.Add(author);
            db.Genres.Add(genre);
            db.SaveChanges();

            db.Books.Add(new Book
            {
                Title = "Война и мир",
                AuthorId = author.Id,
                GenreId = genre.Id,
                PublishYear = 1869,
                ISBN = "978-5-17-123456-7",
                QuantityInStock = 5
            });
            db.SaveChanges();
        }

        BooksGrid.ItemsSource = db.Books
            .Include(b => b.Author)
            .Include(b => b.Genre)
            .ToList();
    }

    private void ApplyFilter()
    {
        using var db = new LibraryContext();
        var query = db.Books
            .Include(b => b.Author)
            .Include(b => b.Genre)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(SearchBox.Text))
        {
            query = query.Where(b => b.Title.Contains(SearchBox.Text));
        }

        if (GenreFilter.SelectedItem is Genre selectedGenre)
        {
            query = query.Where(b => b.GenreId == selectedGenre.Id);
        }

        if (AuthorFilter.SelectedItem is Author selectedAuthor)
        {
            query = query.Where(b => b.AuthorId == selectedAuthor.Id);
        }

        BooksGrid.ItemsSource = query.ToList();
    }

    private void GenreFilter_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        ApplyFilter();
    }

    private void AuthorFilter_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        ApplyFilter();
    }
}
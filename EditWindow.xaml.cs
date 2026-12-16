using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace BookStore;

public partial class EditWindow : Window
{
    public EditWindow()
    {
        InitializeComponent();
        BooksGrid.ItemsSource = BookCatalog.Books;
    }

    // проверяем поля перед добавлением или изменением
    private Book? ReadBook()
    {
        string title = TitleBox.Text.Trim();
        string author = AuthorBox.Text.Trim();
        if (title == "" || author == "" ||
            !decimal.TryParse(PriceBox.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal price) || price < 0)
        {
            MessageBox.Show("Укажите название, автора и корректную цену не меньше нуля.");
            return null;
        }
        return new Book(title, author, price);
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        Book? book = ReadBook();
        if (book != null) BookCatalog.Books.Add(book);
    }

    private void Update_Click(object sender, RoutedEventArgs e)
    {
        if (BooksGrid.SelectedItem is not Book selected)
        {
            MessageBox.Show("Выберите книгу в таблице.");
            return;
        }
        Book? book = ReadBook();
        if (book != null) BookCatalog.Books[BookCatalog.Books.IndexOf(selected)] = book;
    }

    private void BooksGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (BooksGrid.SelectedItem is Book book)
        {
            TitleBox.Text = book.Title;
            AuthorBox.Text = book.Author;
            PriceBox.Text = book.Price.ToString(CultureInfo.CurrentCulture);
        }
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            // сохраняем общий список книг в файл
            BookFileService.Save(BookCatalog.Books);
            MessageBox.Show("Книги сохранены.");
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось сохранить книги: " + ex.Message);
        }
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}

using System.Collections.ObjectModel;

namespace BookStore;

// общий список книг для обеих ролей
public static class BookCatalog
{
    public static ObservableCollection<Book> Books { get; } = new()
    {
        new Book("Капитанская дочка", "А. С. Пушкин", 350m),
        new Book("Ревизор", "Н. В. Гоголь", 290m),
        new Book("Мастер и Маргарита", "М. А. Булгаков", 590m)
    };
}

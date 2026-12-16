using System;
using System.Windows;

namespace BookStore;

public partial class MainWindow : Window
{
    // эти аккаунты нужны для проверки обеих ролей
    private readonly User[] _users =
    {
        new Client("Иван", new Account("client", "1234")),
        new Employee("Анна", new Account("employee", "1234"),
                     new Department("Отдел продаж"))
    };

    public MainWindow()
    {
        InitializeComponent();
        try
        {
            // загружаем сохранённые книги при запуске
            var savedBooks = BookFileService.Load();
            if (savedBooks != null)
            {
                BookCatalog.Books.Clear();
                foreach (Book book in savedBooks) BookCatalog.Books.Add(book);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось загрузить каталог: " + ex.Message +
                "\nПроверьте файл перед сохранением изменений.");
            EditButton.IsEnabled = false;
        }
        LoginBox.Focus();
    }

    private void Login_Click(object sender, RoutedEventArgs e)
    {
        string login = LoginBox.Text.Trim();
        string password = PasswordInput.Password;

        // ищем аккаунт по логину и паролю
        User? currentUser = Array.Find(_users, user =>
            user.Account.Matches(login, password));

        if (currentUser == null)
        {
            LoginError.Text = "Неверный логин или пароль.";
            return;
        }

        PasswordInput.Clear();
        LoginError.Text = "";
        LoginPanel.Visibility = Visibility.Collapsed;
        CatalogPanel.Visibility = Visibility.Visible;

        // сотрудник видит таблицу, а клиент видит список
        if (currentUser is Employee employee)
        {
            UserInfo.Text =
                $"Сотрудник: {employee.Name} ({employee.Department.Name})";
            EmployeeBooks.ItemsSource = BookCatalog.Books;
            EditButton.Visibility = Visibility.Visible;
            RefreshButton.Visibility = Visibility.Collapsed;
            EmployeeBooks.Visibility = Visibility.Visible;
            ClientBooks.Visibility = Visibility.Collapsed;
        }
        else
        {
            UserInfo.Text = $"Клиент: {currentUser.Name}";
            ClientBooks.ItemsSource = BookCatalog.Books;
            EditButton.Visibility = Visibility.Collapsed;
            RefreshButton.Visibility = Visibility.Visible;
            ClientBooks.Visibility = Visibility.Visible;
            EmployeeBooks.Visibility = Visibility.Collapsed;
        }
    }

    private void Refresh_Click(object sender, RoutedEventArgs e)
    {
        // обновляем список книг клиента
        ClientBooks.Items.Refresh();
    }

    private void Edit_Click(object sender, RoutedEventArgs e)
    {
        // страницу изменений открывает только сотрудник
        if (EmployeeBooks.Visibility != Visibility.Visible) return;
        var editor = new EditWindow { Owner = this };
        editor.ShowDialog();
        EmployeeBooks.Items.Refresh();
    }

    private void Logout_Click(object sender, RoutedEventArgs e)
    {
        // очищаем форму и возвращаемся ко входу
        ClientBooks.ItemsSource = null;
        EmployeeBooks.ItemsSource = null;
        CatalogPanel.Visibility = Visibility.Collapsed;
        LoginPanel.Visibility = Visibility.Visible;
        LoginBox.Clear();
        PasswordInput.Clear();
        LoginBox.Focus();
    }
}

using System;

namespace BookStore;

// здесь хранятся логин и пароль
public class Account
{
    public string Login { get; }
    private string Password { get; }

    public Account(string login, string password)
    {
        Login = login;
        Password = password;
    }

    public bool Matches(string login, string password)
    {
        return string.Equals(Login, login, StringComparison.OrdinalIgnoreCase)
            && Password == password;
    }
}

// это общий класс для клиента и сотрудника
public abstract class User
{
    public string Name { get; }
    public Account Account { get; }

    protected User(string name, Account account)
    {
        Name = name;
        Account = account;
    }
}

public class Client : User
{
    public Client(string name, Account account) : base(name, account)
    {
    }
}

public class Department
{
    public string Name { get; }

    public Department(string name)
    {
        Name = name;
    }
}

public class Employee : User
{
    public Department Department { get; }

    public Employee(string name, Account account, Department department)
        : base(name, account)
    {
        Department = department;
    }
}

public class Book
{
    public string Title { get; }
    public string Author { get; }
    public decimal Price { get; }

    public Book(string title, string author, decimal price)
    {
        Title = title;
        Author = author;
        Price = price;
    }

    // этот текст виден в списке клиента
    public string DisplayText => $"{Title} — {Author} • {Price:N2} ₽";
}

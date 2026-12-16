using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace BookStore;

// работа с файлом каталога
public static class BookFileService
{
    private static readonly string Folder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "BookStorePractice26");
    public static string FilePath => Path.Combine(Folder, "books.json");

    public static List<Book>? Load()
    {
        if (!File.Exists(FilePath)) return null;
        using FileStream stream = File.OpenRead(FilePath);
        return JsonSerializer.Deserialize<List<Book>>(stream)
            ?? throw new InvalidDataException("Файл каталога пуст или повреждён.");
    }

    public static void Save(IEnumerable<Book> books)
    {
        Directory.CreateDirectory(Folder);
        string temporaryPath = FilePath + ".tmp";
        try
        {
            using (FileStream stream = File.Create(temporaryPath))
                JsonSerializer.Serialize(stream, books, new JsonSerializerOptions { WriteIndented = true });
            File.Move(temporaryPath, FilePath, true);
        }
        finally
        {
            if (File.Exists(temporaryPath)) File.Delete(temporaryPath);
        }
    }
}

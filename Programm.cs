class Program
{
    static void Main()
    {
        Library library = Library.Instance;

        library.AddBook(new Book(1, "Мастер и Маргарита", "Булгаков", 1966));
        library.AddBook(new Book(2, "Преступление и наказание", "Достоевский", 1866));

        Console.WriteLine("Список книг:");
        foreach (var b in library.GetAllBooks())
            Console.WriteLine(b);

        Console.WriteLine("\nПоиск книги:");
        var found = library.FindBookByTitle("Мастер и Маргарита");
        Console.WriteLine(found != null ? found.ToString() : "Не найдено");
    }
}

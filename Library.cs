using System;
using System.Collections.Generic;
using System.Linq;

public sealed class Library
{
    private static Library instance = null;
    private static readonly object lockObj = new object();

    private List<Book> books;

    private Library()
    {
        books = new List<Book>();
    }

    public static Library Instance
    {
        get
        {
            lock (lockObj)
            {
                if (instance == null)
                    instance = new Library();
                return instance;
            }
        }
    }

    public void AddBook(Book book)
    {
        books.Add(book);
    }

    public bool RemoveBook(int id)
    {
        var book = books.FirstOrDefault(b => b.Id == id);
        if (book != null)
        {
            books.Remove(book);
            return true;
        }
        return false;
    }

    public Book FindBookByTitle(string title)
    {
        return books.FirstOrDefault(b => b.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
    }

    public IEnumerable<Book> GetAllBooks()
    {
        return books;
    }
}

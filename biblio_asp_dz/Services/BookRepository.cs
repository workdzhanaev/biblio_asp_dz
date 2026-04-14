using System.Collections.Generic;
using System.Linq;


public class BookRepository
{
    private static List<Book> books = new List<Book>();
    private static int nextId = 1;

    static BookRepository()
    {
        books.Add(new Book
        {
            Id = nextId++,
            Title = "Война и Мир",
            Author = "Лев Николаевич Толстой",
            LastIssueDate = new DateTime(2025, 01, 15),
            ReaderName = "Иванов Иван Иванович",
            IsTaken = true
        });
        books.Add(new Book
        {
            Id = nextId++,
            Title = "Преступление и Наказание",
            Author = "Фёдор Михайлович Достоевский",
            LastIssueDate = new DateTime(2025, 02, 01),
            ReaderName = "",
            IsTaken = false
        });
    }

    public List<Book> GetAll() => books;
    public Book Get(int id) => books.FirstOrDefault(x => x.Id == id);

    public void Add(Book b)
    {
        b.Id = nextId++;
        books.Add(b);
    }

    public void Update(Book b)
    {
        var old = Get(b.Id);
        if (old == null) return;
        old.Title = b.Title;
        old.Author = b.Author;
        old.LastIssueDate = b.LastIssueDate;
        old.ReaderName = b.ReaderName;
    }

    public void Toggle(int id)
    {
        var b = Get(id);
        if (b != null)
        {
            b.IsTaken = !b.IsTaken;
            if (!b.IsTaken) b.ReaderName = "";
        }
    }

    public void Delete(int id)
    {
        var b = Get(id);
        if (b != null) books.Remove(b);
    }
}
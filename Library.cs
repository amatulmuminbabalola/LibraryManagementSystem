
public class Library : ILibrary
{
    private List<Book> books;
    private int nextId;

    public Library()
    {
        books = new List<Book>();
        nextId = 1;
    }

    public void AddBook()
    {
        Console.Write("Enter Book Title: ");
        string title = Console.ReadLine();

        Console.Write("Enter Author Name: ");
        string author = Console.ReadLine();

        Console.Write("Enter Year of Publication: ");
        int year = int.Parse(Console.ReadLine());

        Book book = new Book
        {
            Id = nextId,
            Title = title,
            AuthorName = author,
            YearOfPublication = year,
            IsAvailable = true
        };

        books.Add(book);
        nextId++;

        Console.WriteLine("Book added successfully.");
    }

    public void ViewAllBooks()
    {
        if (books.Count == 0)
        {
            Console.WriteLine("No books available.");
            return;
        }

        foreach (Book book in books)
        {
            Console.WriteLine($"ID: {book.Id}");
            Console.WriteLine($"Title: {book.Title}");
            Console.WriteLine($"Author: {book.AuthorName}");
            Console.WriteLine($"Year: {book.YearOfPublication}");
            Console.WriteLine($"Status: {(book.IsAvailable ? "Available" : "Borrowed")}");
            Console.WriteLine("--------------------");
        }
    }

    public void BorrowBook()
    {
        Console.Write("Enter Book ID: ");
        int id = int.Parse(Console.ReadLine());

        Book book = books.Find(b => b.Id == id);

        if (book == null)
        {
            Console.WriteLine("Book not found.");
            return;
        }

        if (!book.IsAvailable)
        {
            Console.WriteLine("Book already borrowed.");
            return;
        }

        book.IsAvailable = false;
        Console.WriteLine("Book borrowed successfully.");
    }

    public void ReturnBook()
    {
        Console.Write("Enter Book ID: ");
        int id = int.Parse(Console.ReadLine());

        Book book = books.Find(b => b.Id == id);

        if (book == null)
        {
            Console.WriteLine("Book not found.");
            return;
        }

        book.IsAvailable = true;
        Console.WriteLine("Book returned successfully.");
    }

    public void Id()
    {
        throw new NotImplementedException();
    }

    public void Title()
    {
        throw new NotImplementedException();
    }

    public void AuthorName()
    {
        throw new NotImplementedException();
    }

    public void YearOfPublication()
    {
        throw new NotImplementedException();
    }

    public void IsAvailable()
    {
        throw new NotImplementedException();
    }
}




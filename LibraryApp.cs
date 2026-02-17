using System;

public class LibraryApp
{
    private ILibrary library;

    public LibraryApp()
    {
        library = new Library();
    }

    public void Run()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n1. Add Book");
            Console.WriteLine("2. View All Books");
            Console.WriteLine("3. Borrow Book");
            Console.WriteLine("4. Return Book");
            Console.WriteLine("5. Exit");
            Console.Write("Choose an option: ");

            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    library.AddBook();
                    break;

                case 2:
                    library.ViewAllBooks();
                    break;

                case 3:
                    library.BorrowBook();
                    break;

                case 4:
                    library.ReturnBook();
                    break;

                case 5:
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }
}

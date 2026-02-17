public interface ILibrary
{
    void Id();
    void Title();
    void AuthorName();
    void YearOfPublication();
    void IsAvailable();

    void AddBook();
    void ViewAllBooks();
    void BorrowBook();
    void ReturnBook();


}
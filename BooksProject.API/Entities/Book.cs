namespace BooksProject.API.Entity;

public class Book
{
    // prop + tab
    public int Id { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }
    public int Year { get; set; }

    // ctor + tab
    public Book(int  id, string title, string author, int year)
    {
        Id = id;
        Title = title;
        Author = author;
        Year = year;
    }
}
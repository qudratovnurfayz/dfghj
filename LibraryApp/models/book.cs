namespace LibraryApp.Models;

public class Book
{
    public int Id { get; set; }

    // Kitob nomi
    public string Title { get; set; }

    // Narxi
    public decimal Price { get; set; }

    
    public int PublishedYear { get; set; }


    public string Isbn { get; set; }

    
    public int AuthorId { get; set; }
    public Author Author { get; set; }

    
    public List<Category> Categories { get; set; }
}
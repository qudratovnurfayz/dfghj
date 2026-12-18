namespace LibraryApp.Models;

public class Author
{
    public int Id { get; set; }

    
    public string FullName { get; set; }

    
    public int BirthYear { get; set; }


    public List<Book> Books { get; set; }
}
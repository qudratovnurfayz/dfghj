using LibraryApp;


LibraryContext db = new LibraryContext();


var books = db.Books.ToList();


foreach (var book in books)
{
    Console.WriteLine("id" + book.Id);
    Console.WriteLine("nomi" + book.Title);
    Console.WriteLine("narxi" + book.Price);
   
}


int authorCount = db.Authors.Count();
int categoryCount = db.Categories.Count();
int bookCount = db.Books.Count();

Console.WriteLine("mualiflar" + authorCount);
Console.WriteLine("kategoriya" + categoryCount);
Console.WriteLine("Kitob" + bookCount);
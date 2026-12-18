using LibraryApp.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp;

public class LibraryContext : DbContext
{
    
    public DbSet<Author> Authors { get; set; }
    public DbSet<Book> Books { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Member> Members { get; set; }
    public DbSet<Loan> Loans { get; set; }

    
    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseNpgsql("Host=localhost;Port=5432;Database=librarydb;Username=postgres;Password=12345678");
    }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Author>().HasData(
            new Author { Id = 1, FullName = "abdulla qodiriy", BirthYear = 2000 },
            new Author { Id = 2, FullName = "colpon", BirthYear = 1900 },
            new Author { Id = 3, FullName = "oybek", BirthYear = 1834 }
        );

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "raman" },
            new Category { Id = 2, Name = "tarix" },
            new Category { Id = 3, Name = "weriyat" },
            new Category { Id = 4, Name = "klasika" }
        );

        modelBuilder.Entity<Book>().HasData(
            new Book { Id = 1, Title = "otkan kunlar", Price = 45000, PublishedYear = 1925, AuthorId = 1, Isbn = "ISBN-0001" },
            new Book { Id = 2, Title = "mehrobdan chayon", Price = 38000, PublishedYear = 1929, AuthorId = 1, Isbn = "ISBN-0002" },
            new Book { Id = 3, Title = "kecha kunduz", Price = 42000, PublishedYear = 1936, AuthorId = 2, Isbn = "ISBN-0003" },
            new Book { Id = 4, Title = "uloq", Price = 30000, PublishedYear = 1935, AuthorId = 2, Isbn = "ISBN-0004" },
            new Book { Id = 5, Title = "navoiy", Price = 50000, PublishedYear = 1944, AuthorId = 3, Isbn = "ISBN-0005" },
            new Book { Id = 6, Title = "quqtlug qon", Price = 47000, PublishedYear = 1940, AuthorId = 3, Isbn = "ISBN-0006" }
        );

        // Kitob va kategoriya bog'lanishi (ko'p-ko'p)
        modelBuilder.Entity<Book>()
            .HasMany(b => b.Categories)
            .WithMany(c => c.Books)
            .UsingEntity(j => j.HasData(
                new { BooksId = 1, CategoriesId = 1 },
                new { BooksId = 1, CategoriesId = 4 },
                new { BooksId = 2, CategoriesId = 1 },
                new { BooksId = 2, CategoriesId = 2 },
                new { BooksId = 3, CategoriesId = 1 },
                new { BooksId = 3, CategoriesId = 4 },
                new { BooksId = 4, CategoriesId = 3 },
                new { BooksId = 5, CategoriesId = 1 },
                new { BooksId = 5, CategoriesId = 2 },
                new { BooksId = 6, CategoriesId = 1 },
                new { BooksId = 6, CategoriesId = 2 }
            ));
    }
}
var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();


// Temporary list to store books
var books = new List<Book>
{
    new Book
    {
        Id = 1,
        Title = "C# Programming",
        Author = "John Smith",
        Price = 500
    },

    new Book
    {
        Id = 2,
        Title = "ASP.NET Core",
        Author = "David Brown",
        Price = 700
    }
};


// GET - Get all books
app.MapGet("/api/books", () =>
{
    return Results.Ok(books);
});


// GET - Get book by Id
app.MapGet("/api/books/{id}", (int id) =>
{
    var book = books.FirstOrDefault(b => b.Id == id);

    if (book == null)
    {
        return Results.NotFound();
    }

    return Results.Ok(book);
});


// POST - Add new book
app.MapPost("/api/books", (Book book) =>
{
    book.Id = books.Count == 0
        ? 1
        : books.Max(b => b.Id) + 1;

    books.Add(book);

    return Results.Created(
        $"/api/books/{book.Id}",
        book
    );
});


// PUT - Update book
app.MapPut("/api/books/{id}", (int id, Book updatedBook) =>
{
    var book = books.FirstOrDefault(b => b.Id == id);

    if (book == null)
    {
        return Results.NotFound();
    }

    book.Title = updatedBook.Title;
    book.Author = updatedBook.Author;
    book.Price = updatedBook.Price;

    return Results.Ok(book);
});


// DELETE - Delete book
app.MapDelete("/api/books/{id}", (int id) =>
{
    var book = books.FirstOrDefault(b => b.Id == id);

    if (book == null)
    {
        return Results.NotFound();
    }

    books.Remove(book);

    return Results.Ok();
});


app.Run();


// Book Model
public class Book
{
    public int Id { get; set; }

    public string Title { get; set; } = "";

    public string Author { get; set; } = "";

    public double Price { get; set; }
}

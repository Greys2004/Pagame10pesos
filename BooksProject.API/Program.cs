using BooksProject.API.Entity;
using BooksProject.Models.Ling;
using BooksProject.Models.MockData;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build(); 
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();

// Minimal Api

//Agrupar endpoints
var books = app.MapGroup("/books").WithTags("Books");


// Quiero una lista de 20 libros y que me filtre el nombre del libro
// nombre del autor
// y un intervalo de año

books.MapGet("/", (int minYear, int maxYear, string title, string author) =>
{
    // VALIDACIONES
    // 1. Que title y author no vengan con espacio en blanco
    if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(author) )
    {
        //400 BAD REQUEST
        return Results.BadRequest();
    }
    
    //LINQ
    var books = new List<Book>()
    {
        new Book(id: 1, title: "The Rising Dawn", author: "John Doe", year: 2025),
        new Book(id: 2, title: "Shadows of Time", author: "Daniel Doe", year: 1990),
        new Book(id: 3, title: "Echoes of Silence", author: "Rodrigo Does", year: 1998),
        new Book(id: 4, title: "Whispering Winds", author: "Camila Does", year: 1997),
        new Book(id: 5, title: "Beyond the Horizon", author: "Roberto Does", year: 2004),
        new Book(id: 6, title: "Fragments of Memory", author: "Laura Smith", year: 2010),
        new Book(id: 7, title: "Paths Unknown", author: "Carlos Pérez", year: 1985),
        new Book(id: 8, title: "The Silent Forest", author: "Ana Martínez", year: 1992),
        new Book(id: 9, title: "Starlight Journey", author: "Javier López", year: 2001),
        new Book(id: 10, title: "Waves of Destiny", author: "Sofía García", year: 1995),
        new Book(id: 11, title: "The Hidden Truth", author: "Miguel Torres", year: 2008),
        new Book(id: 12, title: "Golden Reflections", author: "Lucía Hernández", year: 1999),
        new Book(id: 13, title: "Crimson Skies", author: "Fernando Ruiz", year: 1994),
        new Book(id: 14, title: "Silent Echo", author: "Isabel Díaz", year: 1989),
        new Book(id: 15, title: "Fading Light", author: "Andrés Castillo", year: 2005),
        new Book(id: 16, title: "Hidden Paths", author: "María Fernández", year: 1996),
        new Book(id: 17, title: "Celestial Dreams", author: "Ricardo Moreno", year: 2015),
        new Book(id: 18, title: "Threads of Fate", author: "Patricia Jiménez", year: 1991),
        new Book(id: 19, title: "Mirage of Time", author: "Daniela Vargas", year: 2000),
        new Book(id: 20, title: "Shattered Horizons", author: "Gustavo Rojas", year: 1993),
    };
    
    // SELECT * FROM books WHERE year >= 1990 AND year <= 1999
    
    var filteredBooks = books
        .Where(book => book.Year >= minYear && book.Year <= maxYear)
        .Where(book => book.Title.Contains(title))
        .Where(book => book.Author.Contains(author))
        .ToList();
    
    return Results.Ok(filteredBooks);
    
})
.WithName("GetBooks")
.WithSummary("Este endpoint trae los libros por año");



// Filtrado por nombre
books.MapGet("/booksByName", (string name) =>
{
    var books = new List<Book>()
    {
        new Book(id: 1, title: "Book 1", author: "Julio Doe", year: 2025),
        new Book(id: 2, title: "Book 2", author: "Daniel Doe", year: 1990),
        new Book(id: 3, title: "Book 3", author: "Rodrigo Does ", year: 1998),
        new Book(id: 4, title: "Book 4", author: "Julio Alberto Does ", year: 1997),
        new Book(id: 5, title: "Book 5", author: "Oscar Daniel Does ", year: 2004),

    };

    var filteredBooks = books
        .Where(book => book.Author.Contains(name))
        .ToList();
    return Results.Ok(filteredBooks);
})
.WithName("BooksByName")
.WithSummary("Este endpoint trae los libros por nombre de autor");



// Obtener libro por id
books.MapGet("/{id}", (int id) =>
{
    var books = new List<Book>()
    {
        new Book(id: 1, title: "Book 1", author: "Julio Doe", year: 2025),
        new Book(id: 2, title: "Book 2", author: "Daniel Doe", year: 1990),
        new Book(id: 3, title: "Book 3", author: "Rodrigo Does ", year: 1998),
        new Book(id: 4, title: "Book 4", author: "Julio Alberto Does ", year: 1997),
        new Book(id: 5, title: "Book 5", author: "Oscar Daniel Does ", year: 2004),

    };
    
    //SELECT * FROM book WHERE id = 1
    // var book =  books
    //     .Where(book => book.Id == id)
    //     .FirstOrDefault();
    //
    // if (book is null)
    // {
    //     return Results.NotFound();
    // }
    // return Results.Ok(book);
    
    var book = books
        .FirstOrDefault(book => book.Id == id);
    
    if (book is null)
    {
        return Results.NotFound();
    }
    return Results.Ok(book);
})
.WithName("BooksById")
.WithSummary("Este endpoint trae los libros por id");




var pets = app.MapGroup("/pets").WithTags("Pets");

pets.MapGet("/", () =>
{
    var petData = PetData.GetPets();
    var areBigCatsInList = Any.gatoMayorA2(petData);
    return Results.Ok(areBigCatsInList);
});



app.Run();


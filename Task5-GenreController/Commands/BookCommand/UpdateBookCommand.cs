
using BookStore.DbOperations;

namespace BookStore.Commands.BookCommand;

public class UpdateBookCommand
{
    public int Id { get; set; }
    public string Title { get; set; }
    public int AuthorId { get; set; }
    public int GenreId { get; set; }

    public UpdateBookCommand(int id, string title, int authorId, int genreId)
    {
        Id = id;
        Title = title;
        AuthorId = authorId;
        GenreId = genreId;
    }
}

public class UpdateBookCommandHandler
{
    private readonly BookStoreDbContext _dbContext;

    public UpdateBookCommandHandler(BookStoreDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public void Handle(UpdateBookCommand command)
    {
        var book = _dbContext.Books.Find(command.Id);
        if (book == null) throw new InvalidOperationException("Book not found.");

        book.Title = command.Title;
        book.AuthorId = command.AuthorId;
        book.GenreId = command.GenreId;
        _dbContext.SaveChanges();
    }
}

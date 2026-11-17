using BookStore.Commands.BookCommand;
using BookStore.DbOperations;
using BookStore.Entity;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

public class UpdateBookCommandTest
{
    private readonly Mock<BookStoreDbContext> _mockContext;
    private readonly UpdateBookCommandHandler _handler;
    private readonly Mock<DbSet<Book>> _books = new();

    public UpdateBookCommandTest()
    {
        _mockContext = new Mock<BookStoreDbContext>(new DbContextOptions<BookStoreDbContext>());
        _mockContext.SetupGet(c => c.Books).Returns(_books.Object);
        _handler = new UpdateBookCommandHandler(_mockContext.Object);
    }

    [Fact]
    public void Handle_ShouldUpdateBook_WhenBookExists()
    {
        // Arrange
        var book = new Book { Id = 1 };
        _books.Setup(books => books.Find(1)).Returns(book);

        // Act
        _handler.Handle(new UpdateBookCommand(1, "New Title", 2, 3));

        // Assert
        Assert.Equal("New Title", book.Title);
        Assert.Equal(2, book.AuthorId);
        Assert.Equal(3, book.GenreId);
        _mockContext.Verify(c => c.SaveChanges(), Times.Once);
    }

    [Fact]
    public void Handle_ShouldThrowException_WhenBookDoesNotExist()
    {
        // Arrange
        _books.Setup(books => books.Find(1)).Returns((Book?)null);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => _handler.Handle(new UpdateBookCommand(1, "Title", 2, 3)));
    }
}

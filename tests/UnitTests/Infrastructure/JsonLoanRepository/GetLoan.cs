using NSubstitute;
using Library.ApplicationCore;
using Library.ApplicationCore.Entities;
using Library.Infrastructure.Data;
using Microsoft.Extensions.Configuration;

namespace Library.UnitTests.Infrastructure.JsonLoanRepositoryTests;

public class GetLoan
{
    private readonly ILoanRepository _mockLoanRepository;
    private readonly JsonLoanRepository _jsonLoanRepository;
    private readonly IConfiguration _configuration;
    private readonly JsonData _jsonData;
    private readonly JsonData _mockJsonData;

    public GetLoan()
    {
        _mockLoanRepository = Substitute.For<ILoanRepository>();
        _configuration = new ConfigurationBuilder().Build();
        _jsonData = new JsonData(_configuration);
        _mockJsonData = Substitute.ForPartsOf<JsonData>(_configuration);
        _jsonLoanRepository = new JsonLoanRepository(_mockJsonData);
    }

    [Fact(DisplayName = "JsonLoanRepository.GetLoan: Returns loan when found")]
    public async Task GetLoan_ReturnsLoanWhenFound()
    {
        // Arrange
        var loanId = 1; // This ID exists in Loans.json
        var patron = PatronFactory.CreateCurrentPatron();
        var expectedLoan = LoanFactory.CreateCurrentLoanForPatron(patron);
        expectedLoan.Id = loanId;
        
        // Create related entities for the loan
        var author = new Author { Id = 1, Name = "Test Author" };
        var book = new Book { Id = 1, Title = "Test Book", AuthorId = author.Id, Genre = "Fiction", ISBN = "123-456", ImageName = "test.jpg" };
        var bookItem = new BookItem { Id = expectedLoan.BookItemId, BookId = book.Id, AcquisitionDate = DateTime.Now, Condition = "Good" };
        
        // Setup mock data for _jsonLoanRepository - need to mock all collections that GetPopulatedLoan uses
        _mockJsonData.Loans.Returns(new List<Loan> { expectedLoan });
        _mockJsonData.BookItems.Returns(new List<BookItem> { bookItem });
        _mockJsonData.Patrons.Returns(new List<Patron> { patron });
        _mockJsonData.Books.Returns(new List<Book> { book });
        _mockJsonData.Authors.Returns(new List<Author> { author });

        // Act
        var result = await _jsonLoanRepository.GetLoan(loanId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(loanId, result.Id);
        Assert.Equal(expectedLoan.PatronId, result.PatronId);
    }

    [Fact(DisplayName = "JsonLoanRepository.GetLoan: Returns loan when loan ID is found")]
    public async Task GetLoan_ReturnsLoanWhenLoanIdIsFound()
    {
        // Arrange
        var loanId = 1; // Use a loan ID that exists in the Loans.json file
        var expectedLoan = new Loan
        {
            Id = loanId,
            BookItemId = 17,
            PatronId = 22,
            LoanDate = DateTime.Parse("2023-12-08T00:40:43.1808862"),
            DueDate = DateTime.Parse("2023-12-22T00:40:43.1808862"),
            ReturnDate = null
        };

        _mockLoanRepository.GetLoan(loanId).Returns(expectedLoan);

        // Act
        var actualLoan = await _jsonLoanRepository.GetLoan(loanId);

        // Assert
        Assert.NotNull(actualLoan);
        Assert.Equal(expectedLoan.Id, actualLoan?.Id);
    }

    [Fact(DisplayName = "JsonLoanRepository.GetLoan: Returns null when ID is not found")]
    public async Task GetLoan_ReturnsNullWhenIdIsNotFound()
    {
        // Arrange
        var loanId = 999; // Loan ID that does not exist in Loans.json

        _mockLoanRepository.GetLoan(loanId).Returns((Loan?)null);

        // Act
        var actualLoan = await _jsonLoanRepository.GetLoan(loanId);

        // Assert
        Assert.Null(actualLoan);
    }
}

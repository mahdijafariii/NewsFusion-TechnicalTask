using Moq;
using NewsFusion.Application.Features.Article.Write.AddBulkArticle;
using NewsFusion.Infrastructure.Repository.ArticleRepository;

namespace NewsFusion.UnitTests.Application.Features.Article.Write;

public class AddBulkArticlesServiceTests
{
    private readonly Mock<IArticleRepository> _repoMock;
    private readonly AddBulkArticlesService _sut;

    public AddBulkArticlesServiceTests()
    {
        _repoMock = new Mock<IArticleRepository>();
        _sut = new AddBulkArticlesService(_repoMock.Object);
    }

    [Fact]
    public async Task AddArticlesAsync_ShouldCallRepositoryAddRangeAsync()
    {
        // Arrange
        var articles = new List<Domain.Article>
        {
            new() { ArticleId = 1, Title = "Title1" },
            new() { ArticleId = 2, Title = "Title2" }
        };

        // Act
        await _sut.AddArticlesAsync(articles);

        // Assert
        _repoMock.Verify(r => r.AddRangeAsync(articles), Times.Once);
    }

    [Fact]
    public async Task AddArticlesAsync_ShouldHandleEmptyListGracefully()
    {
        // Arrange
        var articles = new List<Domain.Article>();

        // Act
        var ex = await Record.ExceptionAsync(() => _sut.AddArticlesAsync(articles));

        // Assert
        Assert.Null(ex); // نباید exception بده
        _repoMock.Verify(r => r.AddRangeAsync(articles), Times.Once);
    }
}

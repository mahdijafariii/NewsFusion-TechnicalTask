using Moq;
using NewsFusion.Infrastructure.Repository.ArticleRepository;

namespace NewsFusion.UnitTests.Application.Features.Article.Write;

public class AddArticleServiceTests
{
    private readonly Mock<IArticleRepository> _repoMock;
    private readonly AddArticleService _sut;

    public AddArticleServiceTests()
    {
        _repoMock = new Mock<IArticleRepository>();
        _sut = new AddArticleService(_repoMock.Object);
    }

    [Fact]
    public async Task AddArticleAsync_ShouldCallRepositoryAddAsync()
    {
        // Arrange
        var article = new Domain.Article { ArticleId = 1, Title = "Test" };

        // Act
        await _sut.AddArticleAsync(article);

        // Assert
        _repoMock.Verify(r => r.AddAsync(article), Times.Once);
    }
}

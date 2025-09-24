using Moq;
using AutoMapper;
using Xunit;
using NewsFusion.Application.DTOs;
using NewsFusion.Application.Features.Article.Read;
using NewsFusion.Application.Interfaces.Cache;
using NewsFusion.Infrastructure.Repository.ArticleRepository;

public class GetArticlesByCountryAndDateTests
{
    private readonly Mock<IArticleRepository> _repoMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<ICacheService> _cacheMock;
    private readonly GetArticlesByCountryAndDate _sut;

    public GetArticlesByCountryAndDateTests()
    {
        _repoMock = new Mock<IArticleRepository>();
        _mapperMock = new Mock<IMapper>();
        _cacheMock = new Mock<ICacheService>();
        _sut = new GetArticlesByCountryAndDate(_repoMock.Object, _mapperMock.Object, _cacheMock.Object);
    }

    [Fact]
    public async Task GetArticlesByCountryAndDateAsync_ShouldReturnCachedResult_WhenCacheIsNotEmpty()
    {
        // Arrange
        var cacheKey = "ArticlesByCountry_USA_Date_20230924_Page1_Size10";
        var cachedResult = new PaginatedResult<ArticleDto>(1, new List<ArticleDto> { new() { ArticleId = 1, Title = "Cached" } });

        _cacheMock.Setup(c => c.GetAsync<PaginatedResult<ArticleDto>>(cacheKey))
                  .ReturnsAsync(cachedResult);

        // Act
        var result = await _sut.GetArticlesByCountryAndDateAsync("USA", new DateTime(2023, 9, 24), 1, 10);

        // Assert
        Assert.Equal(cachedResult, result);
        _repoMock.Verify(r => r.GetByCountryAndDateAsync(It.IsAny<string>(), It.IsAny<DateTime?>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetArticlesByCountryAndDateAsync_ShouldReturnMappedResultAndSetCache_WhenCacheIsEmpty()
    {
        // Arrange
        var cacheKey = "ArticlesByCountry_USA_Date_20230924_Page1_Size10";
        _cacheMock.Setup(c => c.GetAsync<PaginatedResult<ArticleDto>>(cacheKey))
                  .ReturnsAsync((PaginatedResult<ArticleDto>?)null);

        var articles = new List<NewsFusion.Domain.Article>
        {
            new() { ArticleId = 1, Title = "Title1", Content = "Content1" }
        };
        _repoMock.Setup(r => r.GetByCountryAndDateAsync("USA", new DateTime(2023, 9, 24), 1, 10, It.IsAny<CancellationToken>()))
                 .ReturnsAsync((articles, articles.Count));

        var mappedArticles = new List<ArticleDto>
        {
            new() { ArticleId = 1, Title = "Title1", Content = "Content1" }
        };
        _mapperMock.Setup(m => m.Map<List<ArticleDto>>(articles)).Returns(mappedArticles);

        // Act
        var result = await _sut.GetArticlesByCountryAndDateAsync("USA", new DateTime(2023, 9, 24), 1, 10);

        // Assert
        Assert.Equal(mappedArticles.Count, result.Results.Count);
        Assert.Equal(mappedArticles, result.Results);
        _cacheMock.Verify(c => c.SetAsync(cacheKey, It.IsAny<PaginatedResult<ArticleDto>>(), TimeSpan.FromDays(1)), Times.Once);
    }

    [Fact]
    public async Task GetArticlesByCountryAndDateAsync_ShouldReturnEmptyResult_WhenRepositoryReturnsEmpty()
    {
        // Arrange
        var cacheKey = "ArticlesByCountry_USA_Date_20230924_Page1_Size10";
        _cacheMock.Setup(c => c.GetAsync<PaginatedResult<ArticleDto>>(cacheKey))
                  .ReturnsAsync((PaginatedResult<ArticleDto>?)null);

        _repoMock.Setup(r => r.GetByCountryAndDateAsync("USA", new DateTime(2023, 9, 24), 1, 10, It.IsAny<CancellationToken>()))
                 .ReturnsAsync((new List<NewsFusion.Domain.Article>(), 0));

        _mapperMock.Setup(m => m.Map<List<ArticleDto>>(It.IsAny<List<NewsFusion.Domain.Article>>()))
                   .Returns(new List<ArticleDto>());

        // Act
        var result = await _sut.GetArticlesByCountryAndDateAsync("USA", new DateTime(2023, 9, 24), 1, 10);

        // Assert
        Assert.Empty(result.Results);
        _cacheMock.Verify(c => c.SetAsync(cacheKey, It.IsAny<PaginatedResult<ArticleDto>>(), TimeSpan.FromDays(1)), Times.Once);
    }
}

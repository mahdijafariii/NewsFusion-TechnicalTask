using AutoMapper;
using Moq;
using NewsFusion.Application.DTOs;
using NewsFusion.Application.Features.Article.Read.GetRecentArticles;
using NewsFusion.Application.Interfaces.Cache;
using NewsFusion.Infrastructure.Repository.ArticleRepository;

namespace NewsFusion.UnitTests.Application.Features.Article.Read;

public class GetRecentArticlesTests
{
    private readonly Mock<IArticleRepository> _repoMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<ICacheService> _cacheMock;
    private readonly GetRecentArticles _sut;

    public GetRecentArticlesTests()
    {
        _repoMock = new Mock<IArticleRepository>();
        _mapperMock = new Mock<IMapper>();
        _cacheMock = new Mock<ICacheService>();
        _sut = new GetRecentArticles(_repoMock.Object, _mapperMock.Object, _cacheMock.Object);
    }

    [Fact]
    public async Task GetRecentArticlesAsync_ShouldReturnMappedResult_WhenCacheIsEmpty()
    {
        // Arrange
        var cacheKey = "RecentArticles_1_Page1_Size10";
        _cacheMock.Setup(c => c.GetAsync<PaginatedResult<ArticleDto>>(cacheKey))
            .ReturnsAsync((PaginatedResult<ArticleDto>?)null);

        var articles = new List<NewsFusion.Domain.Article>
        {
            new() { ArticleId = 1, Title = "Title1", Content = "Content1" }
        };

        _repoMock.Setup(r => r.GetRecentArticlesAsync(1, 1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync((articles, articles.Count));

        var mappedArticles = new List<ArticleDto>
        {
            new ArticleDto
            {
                ArticleId = 1,
                Title = "Title1",
                Content = "Content1",
                PublishDate = null,
                ReporterId = null
            }
        };
        _mapperMock.Setup(m => m.Map<List<ArticleDto>>(articles)).Returns(mappedArticles);

        // Act
        var result = await _sut.GetRecentArticlesAsync(1, 1, 10);

        // Assert
        Assert.Equal(articles.Count, result.Count);
        Assert.Equal(mappedArticles, result.Results);
        _cacheMock.Verify(c => c.SetAsync(cacheKey, It.IsAny<PaginatedResult<ArticleDto>>(), It.IsAny<TimeSpan>()), Times.Once);
    }

    [Fact]
    public async Task GetRecentArticlesAsync_ShouldReturnCachedResult_WhenCacheIsNotEmpty()
    {
        // Arrange
        var cacheKey = "RecentArticles_1_Page1_Size10";
        var cachedResult = new PaginatedResult<ArticleDto>(1, new List<ArticleDto>());
        _cacheMock.Setup(c => c.GetAsync<PaginatedResult<ArticleDto>>(cacheKey))
            .ReturnsAsync(cachedResult);

        // Act
        var result = await _sut.GetRecentArticlesAsync(1, 1, 10);

        // Assert
        Assert.Equal(cachedResult, result);
        _repoMock.Verify(r => r.GetRecentArticlesAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }
    
    [Fact]
    public async Task GetRecentArticlesAsync_ShouldHandlePageNumberZeroGracefully_WhenPageNumberIsZero()
    {
        // Arrange
        int pageNumber = 0;
        int pageSize = 10;
        var cacheKey = $"RecentArticles_1_Page{pageNumber}_Size{pageSize}";

        _cacheMock.Setup(c => c.GetAsync<PaginatedResult<ArticleDto>>(cacheKey))
            .ReturnsAsync((PaginatedResult<ArticleDto>?)null);

        // Act & Assert
        var ex = await Record.ExceptionAsync(() => _sut.GetRecentArticlesAsync(1, pageNumber, pageSize));
        Assert.Null(ex);
    }
    
    [Fact]
    public async Task GetRecentArticlesAsync_ShouldReturnEmptyResult_WhenNoArticlesExist()
    {
        // Arrange
        var cacheKey = "RecentArticles_1_Page1_Size10";
        _cacheMock.Setup(c => c.GetAsync<PaginatedResult<ArticleDto>>(cacheKey))
            .ReturnsAsync((PaginatedResult<ArticleDto>?)null);

        _repoMock.Setup(r => r.GetRecentArticlesAsync(1, 1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync((new List<NewsFusion.Domain.Article>(), 0));

        _mapperMock.Setup(m => m.Map<List<ArticleDto>>(It.IsAny<List<NewsFusion.Domain.Article>>()))
            .Returns(new List<ArticleDto>());

        // Act
        var result = await _sut.GetRecentArticlesAsync(1, 1, 10);

        // Assert
        Assert.Empty(result.Results);
        Assert.Equal(0, result.Count);
        _cacheMock.Verify(c => c.SetAsync(cacheKey, It.IsAny<PaginatedResult<ArticleDto>>(), It.IsAny<TimeSpan>()), Times.Once);
    }
    
    [Theory]
    [InlineData(-1)]
    [InlineData(1000)]
    public async Task GetRecentArticlesAsync_ShouldHandleInvalidDaysParameter_WhenDayIsInvalid(int days)
    {
        // Arrange
        var cacheKey = $"RecentArticles_{days}_Page1_Size10";
        _cacheMock.Setup(c => c.GetAsync<PaginatedResult<ArticleDto>>(cacheKey))
            .ReturnsAsync((PaginatedResult<ArticleDto>?)null);

        _repoMock.Setup(r => r.GetRecentArticlesAsync(days, 1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync((new List<NewsFusion.Domain.Article>(), 0));

        _mapperMock.Setup(m => m.Map<List<ArticleDto>>(It.IsAny<List<NewsFusion.Domain.Article>>()))
            .Returns(new List<ArticleDto>());

        // Act
        var result = await _sut.GetRecentArticlesAsync(days, 1, 10);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result.Results);
    }



}
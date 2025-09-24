using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using Moq;
using NewsFusion.Application.DTOs;
using NewsFusion.Application.Features.Article.Read;
using NewsFusion.Application.Interfaces.Cache;
using NewsFusion.Infrastructure.Repository.ArticleRepository;
using Xunit;

public class GetArticlesOrderedByDateTests
{
    private readonly Mock<IArticleRepository> _repoMock = new();
    private readonly Mock<IMapper> _mapperMock = new();
    private readonly Mock<ICacheService> _cacheMock = new();
    private readonly GetArticlesOrderedByDate _sut;

    public GetArticlesOrderedByDateTests()
    {
        _sut = new GetArticlesOrderedByDate(_repoMock.Object, _mapperMock.Object, _cacheMock.Object);
    }

    [Fact]
    public async Task GetArticlesOrderedByDateAsync_ShouldReturnCachedResult_WhenCacheHasValue()
    {
        // Arrange
        var cacheKey = "ArticlesOrderedByDate_Page1_Size10";
        var cached = new PaginatedResult<ArticleDto>(1, new List<ArticleDto>());
        _cacheMock.Setup(c => c.GetAsync<PaginatedResult<ArticleDto>>(cacheKey))
                  .ReturnsAsync(cached);

        // Act
        var result = await _sut.GetArticlesOrderedByDateAsync(1, 10);

        // Assert
        Assert.Equal(cached, result);
        _repoMock.Verify(r => r.GetAllOrderedByDateAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetArticlesOrderedByDateAsync_ShouldReturnMappedResult_WhenCacheIsEmpty()
    {
        // Arrange
        var cacheKey = "ArticlesOrderedByDate_Page1_Size10";
        _cacheMock.Setup(c => c.GetAsync<PaginatedResult<ArticleDto>>(cacheKey))
                  .ReturnsAsync((PaginatedResult<ArticleDto>?)null);

        var articles = new List<NewsFusion.Domain.Article>
        {
            new() { ArticleId = 1, Title = "Title1", Content = "Content1" }
        };
        _repoMock.Setup(r => r.GetAllOrderedByDateAsync(1, 10, It.IsAny<CancellationToken>()))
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
        var result = await _sut.GetArticlesOrderedByDateAsync(1, 10);

        // Assert
        Assert.Equal(articles.Count, result.Count);
        Assert.Equal(mappedArticles, result.Results);
        _cacheMock.Verify(c => c.SetAsync(cacheKey, It.IsAny<PaginatedResult<ArticleDto>>(), It.IsAny<TimeSpan>()), Times.Once);
    }

    [Fact]
    public async Task GetArticlesOrderedByDateAsync_ShouldUseCorrectPageAndSize_InCacheKey()
    {
        // Arrange
        var cacheKey = "ArticlesOrderedByDate_Page2_Size5";
        _cacheMock.Setup(c => c.GetAsync<PaginatedResult<ArticleDto>>(cacheKey))
                  .ReturnsAsync((PaginatedResult<ArticleDto>?)null);

        _repoMock.Setup(r => r.GetAllOrderedByDateAsync(2, 5, It.IsAny<CancellationToken>()))
                 .ReturnsAsync((new List<NewsFusion.Domain.Article>(), 0));

        // Act
        var result = await _sut.GetArticlesOrderedByDateAsync(2, 5);

        // Assert
        _cacheMock.Verify(c => c.GetAsync<PaginatedResult<ArticleDto>>(cacheKey), Times.Once);
        _repoMock.Verify(r => r.GetAllOrderedByDateAsync(2, 5, It.IsAny<CancellationToken>()), Times.Once);
    }
}

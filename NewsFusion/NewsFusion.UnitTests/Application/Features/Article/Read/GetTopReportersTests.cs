using AutoMapper;
using Moq;
using NewsFusion.Application.DTOs;
using NewsFusion.Application.Features.Article.Read.GetTopReporters;
using NewsFusion.Application.Interfaces.Cache;
using NewsFusion.Infrastructure.Repository.ReporterRepository;

namespace NewsFusion.UnitTests.Application.Features.Article.Read;

public class GetTopReportersTests
{
    private readonly Mock<IReporterRepository> _repoMock;
    private readonly Mock<ICacheService> _cacheMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly GetTopReporters _sut;

    public GetTopReportersTests()
    {
        _repoMock = new Mock<IReporterRepository>();
        _cacheMock = new Mock<ICacheService>();
        _mapperMock = new Mock<IMapper>();
        _sut = new GetTopReporters(_repoMock.Object, _cacheMock.Object, _mapperMock.Object);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldReturnFromCache_WhenCacheIsNotEmpty()
    {
        // Arrange
        var cachedList = new List<TopReporterDto>
        {
            new TopReporterDto { FirstName = "John", LastName = "Doe", ArticleCount = 5 }
        };
        _cacheMock.Setup(c => c.GetAsync<List<TopReporterDto>>(It.IsAny<string>()))
            .ReturnsAsync(cachedList);

        // Act
        var result = await _sut.ExecuteAsync();

        // Assert
        Assert.Equal(cachedList, result);
        _repoMock.Verify(
            r => r.GetTopReportersAsync(It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldFetchFromRepoAndCache_WhenCacheIsEmpty()
    {
        // Arrange
        _cacheMock.Setup(c => c.GetAsync<List<TopReporterDto>>(It.IsAny<string>()))
            .ReturnsAsync((List<TopReporterDto>?)null);

        var repoData = new List<(NewsFusion.Domain.Reporter Reporter, int ArticleCount)>
        {
            (new NewsFusion.Domain.Reporter { FirstName = "Jane", LastName = "Smith" }, 10)
        };

        _repoMock.Setup(r => r.GetTopReportersAsync(It.IsAny<DateTime>(), 5, It.IsAny<CancellationToken>()))
            .ReturnsAsync(repoData);

        // Act
        var result = await _sut.ExecuteAsync();

        // Assert
        Assert.Single(result);
        Assert.Equal("Jane", result[0].FirstName);
        Assert.Equal("Smith", result[0].LastName);
        Assert.Equal(10, result[0].ArticleCount);
        _cacheMock.Verify(c => c.SetAsync(It.IsAny<string>(), It.IsAny<List<TopReporterDto>>(), It.IsAny<TimeSpan>()),
            Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldUseDefaultFromDate_WhenFromDateIsNull()
    {
        // Arrange
        _cacheMock.Setup(c => c.GetAsync<List<TopReporterDto>>(It.IsAny<string>()))
            .ReturnsAsync((List<TopReporterDto>?)null);

        var repoData = new List<(NewsFusion.Domain.Reporter Reporter, int ArticleCount)>
        {
            (new NewsFusion.Domain.Reporter { FirstName = "Alice", LastName = "Brown" }, 7)
        };

        DateTime? capturedDate = null;
        _repoMock.Setup(r =>
                r.GetTopReportersAsync(It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .Callback<DateTime, int, CancellationToken>((fromDate, top, ct) => capturedDate = fromDate)
            .ReturnsAsync(repoData);

        // Act
        var result = await _sut.ExecuteAsync(null, 5);

        // Assert
        Assert.NotNull(capturedDate);
        Assert.True(capturedDate <= DateTime.UtcNow);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldPassCorrectTopParameter()
    {
        // Arrange
        _cacheMock.Setup(c => c.GetAsync<List<TopReporterDto>>(It.IsAny<string>()))
            .ReturnsAsync((List<TopReporterDto>?)null);

        var repoData = new List<(NewsFusion.Domain.Reporter Reporter, int ArticleCount)>();
        int capturedTop = 0;

        _repoMock.Setup(r =>
                r.GetTopReportersAsync(It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .Callback<DateTime, int, CancellationToken>((fromDate, top, ct) => capturedTop = top)
            .ReturnsAsync(repoData);

        // Act
        await _sut.ExecuteAsync(top: 20);

        // Assert
        Assert.Equal(20, capturedTop);
    }
}
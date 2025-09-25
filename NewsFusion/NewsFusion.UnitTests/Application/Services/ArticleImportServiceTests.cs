using AutoMapper;
using NewsFusion.Application.Interfaces;
using NewsFusion.Application.Interfaces.Cache;
using NewsFusion.Application.Mappers;
using NewsFusion.CrossCutting.Logger;
using NewsFusion.Infrastructure.Repository.ArticleRepository;
using NewsFusion.Infrastructure.Repository.ReporterRepository;
using NewsFusion.Infrastructure.Repository.UnitOfWork;

namespace NewsFusion.UnitTests.Application.Services;

using Moq;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using NewsFusion.Application.DTOs;
using NewsFusion.Application.Services;
using NewsFusion.Domain;
using Xunit;

public class ArticleImportServiceTests
{
    private readonly Mock<ICacheService> _cacheMock;
    private readonly Mock<ICsvReaderService> _csvReaderMock;
    private readonly Mock<ICsvToArticleMapper> _mapperMock;
    private readonly Mock<IArticleRepository> _articleRepoMock;
    private readonly Mock<IReporterRepository> _reporterRepoMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IAppLogger<ImportArticlesService>> _loggerMock;

    private readonly ImportArticlesService _sut;

    public ArticleImportServiceTests()
    {
        _loggerMock = new Mock<IAppLogger<ImportArticlesService>>();
        _cacheMock = new Mock<ICacheService>();
        _csvReaderMock = new Mock<ICsvReaderService>();
        _mapperMock = new Mock<ICsvToArticleMapper>();
        _articleRepoMock = new Mock<IArticleRepository>();
        _reporterRepoMock = new Mock<IReporterRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        

        _sut = new ImportArticlesService(
            _csvReaderMock.Object,
            _mapperMock.Object,
            _reporterRepoMock.Object,
            _articleRepoMock.Object,
            _unitOfWorkMock.Object,
            _cacheMock.Object,
            _loggerMock.Object
        );
    }

    [Fact]
    public async Task ImportArticlesAsync_ShouldAddNewReporterAndArticle_WhenReporterDoesNotExist()
    {
        // Arrange
        var csvContent = new List<Dictionary<string, string>>
        {
            new Dictionary<string, string>
                { ["Title"] = "Article1", ["ReporterFirstName"] = "Alice", ["ReporterLastName"] = "Smith" }
        };
        _csvReaderMock.Setup(c => c.ReadCsvAsync(It.IsAny<Stream>()))
            .ReturnsAsync(csvContent);

        var article = new Article { Title = "Article1" };
        var reporter = new Reporter { FirstName = "Alice", LastName = "Smith" };
        _mapperMock.Setup(m => m.Map(It.IsAny<Dictionary<string, string>>()))
            .Returns((article, reporter));

        _reporterRepoMock.Setup(r => r.GetByFullNameAsync("Alice", "Smith"))
            .ReturnsAsync((Reporter?)null);

        // Act
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes("dummy"));
        await _sut.ImportArticlesAsync(stream);

        // Assert
        _cacheMock.Verify(c => c.ClearAllCache(), Times.Once);
        _reporterRepoMock.Verify(r => r.AddAsync(reporter), Times.Once);
        _articleRepoMock.Verify(a => a.AddAsync(article), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task ImportArticlesAsync_ShouldUseExistingReporter_WhenReporterExists()
    {
        // Arrange
        var csvContent = new List<Dictionary<string, string>>
        {
            new Dictionary<string, string>
                { ["Title"] = "Article1", ["ReporterFirstName"] = "Bob", ["ReporterLastName"] = "Brown" }
        };
        _csvReaderMock.Setup(c => c.ReadCsvAsync(It.IsAny<Stream>()))
            .ReturnsAsync(csvContent);

        var article = new Article { Title = "Article1" };
        var reporter = new Reporter { FirstName = "Bob", LastName = "Brown" };
        _mapperMock.Setup(m => m.Map(It.IsAny<Dictionary<string, string>>()))
            .Returns((article, reporter));

        var existingReporter = new Reporter { FirstName = "Bob", LastName = "Brown" };
        _reporterRepoMock.Setup(r => r.GetByFullNameAsync("Bob", "Brown"))
            .ReturnsAsync(existingReporter);

        // Act
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes("dummy"));
        await _sut.ImportArticlesAsync(stream);

        // Assert
        Assert.Equal(existingReporter, article.Reporter);
        _reporterRepoMock.Verify(r => r.AddAsync(It.IsAny<Reporter>()), Times.Never);
        _articleRepoMock.Verify(a => a.AddAsync(article), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
        _cacheMock.Verify(c => c.ClearAllCache(), Times.Once);
    }

    [Fact]
    public async Task ImportArticlesAsync_ShouldDoNothing_WhenCsvIsEmpty()
    {
        // Arrange
        _csvReaderMock.Setup(c => c.ReadCsvAsync(It.IsAny<Stream>()))
            .ReturnsAsync(new List<Dictionary<string, string>>());

        // Act
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes("dummy"));
        var ex = await Record.ExceptionAsync(() => _sut.ImportArticlesAsync(stream));

        // Assert
        Assert.Null(ex);
        _articleRepoMock.Verify(a => a.AddAsync(It.IsAny<Article>()), Times.Never);
        _reporterRepoMock.Verify(r => r.AddAsync(It.IsAny<Reporter>()), Times.Never);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
        _cacheMock.Verify(c => c.ClearAllCache(), Times.Once);
    }
}
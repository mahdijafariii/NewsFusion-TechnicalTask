namespace NewsFusion.UnitTests.Application.Services;

using System.Globalization;
using System.IO;
using System.Text;
using NewsFusion.Application.Services;
using Xunit;

public class CsvReaderServiceTests
{
    private readonly CsvReaderService _sut;

    public CsvReaderServiceTests()
    {
        _sut = new CsvReaderService();
    }

    [Fact]
    public async Task ReadCsvAsync_ShouldReturnEmptyList_WhenStreamIsEmpty()
    {
        // Arrange
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(""));

        // Act
        var result = await _sut.ReadCsvAsync(stream);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task ReadCsvAsync_ShouldParseCsvCorrectly_WhenStreamHasData()
    {
        // Arrange
        var csvContent = "Name,Age\nAlice,30\nBob,25";
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csvContent));

        // Act
        var result = await _sut.ReadCsvAsync(stream);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal("Alice", result[0]["Name"]);
        Assert.Equal("30", result[0]["Age"]);
        Assert.Equal("Bob", result[1]["Name"]);
        Assert.Equal("25", result[1]["Age"]);
    }

    [Fact]
    public async Task ReadCsvAsync_ShouldHandleNullValues_WhenSomeColumnsAreEmpty()
    {
        // Arrange
        var csvContent = "Name,Age,City\nAlice,30,\nBob,,NY";
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csvContent));

        // Act
        var result = await _sut.ReadCsvAsync(stream);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal("", result[0]["City"]);  
        Assert.Equal("", result[1]["Age"]);  
        Assert.Equal("NY", result[1]["City"]);
    }
}

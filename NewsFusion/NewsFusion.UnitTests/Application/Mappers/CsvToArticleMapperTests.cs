using NewsFusion.Application.Mappers;
using NewsFusion.Domain;
using System;
using System.Collections.Generic;
using Xunit;

namespace NewsFusion.UnitTests.Application.Mappers
{
    public class CsvToArticleMapperTests
    {
        private readonly CsvToArticleMapper _sut;

        public CsvToArticleMapperTests()
        {
            _sut = new CsvToArticleMapper();
        }

        [Fact]
        public void Map_ShouldMapAllFieldsCorrectly_WhenAllFieldsProvided()
        {
            // Arrange
            var record = new Dictionary<string, string>
            {
                ["Title"] = "Test Title",
                ["Summary"] = "Test Summary",
                ["Content"] = "Test Content",
                ["PublishDate"] = "2025-09-24",
                ["Reporter"] = "Alice Smith",
                ["Extra1"] = "ExtraValue1",
                ["Extra2"] = "ExtraValue2"
            };

            // Act
            var (article, reporter) = _sut.Map(record);

            // Assert
            Assert.Equal("Test Title", article.Title);
            Assert.Equal("Test Summary", article.Summary);
            Assert.Equal("Test Content", article.Content);
            Assert.Equal(new DateTime(2025, 9, 24), article.PublishDate);
            Assert.Equal(2, article.ExtraFields.Count);
            Assert.Equal("Alice", reporter.FirstName);
            Assert.Equal("Smith", reporter.LastName);
        }

        [Fact]
        public void Map_ShouldHandleMissingPublishDateGracefully()
        {
            // Arrange
            var record = new Dictionary<string, string>
            {
                ["Title"] = "Test Title",
                ["Summary"] = "Test Summary",
                ["Content"] = "Test Content",
                ["Reporter"] = "Alice Smith"
            };

            // Act
            var (article, reporter) = _sut.Map(record);

            // Assert
            Assert.Equal(DateTime.MinValue, article.PublishDate);
            Assert.Equal("Alice", reporter.FirstName);
            Assert.Equal("Smith", reporter.LastName);
        }

        [Fact]
        public void Map_ShouldHandleEmptyReporter_WhenReporterNotProvided()
        {
            // Arrange
            var record = new Dictionary<string, string>
            {
                ["Title"] = "Test Title",
                ["Summary"] = "Test Summary",
                ["Content"] = "Test Content",
                ["PublishDate"] = "2025-09-24"
            };

            // Act
            var (article, reporter) = _sut.Map(record);

            // Assert
            Assert.Equal("Unknown", reporter.FirstName);
            Assert.Equal("Unknown", reporter.LastName);
        }

        [Fact]
        public void Map_ShouldHandleSingleNameReporter_WhenOnlyFirstNameProvided()
        {
            // Arrange
            var record = new Dictionary<string, string>
            {
                ["Title"] = "Test Title",
                ["Reporter"] = "Alice"
            };

            // Act
            var (article, reporter) = _sut.Map(record);

            // Assert
            Assert.Equal("Alice", reporter.FirstName);
            Assert.Equal("Unknown", reporter.LastName);
        }

        [Fact]
        public void Map_ShouldPutExtraFieldsCorrectly_WhenExtraFieldsProvided()
        {
            // Arrange
            var record = new Dictionary<string, string>
            {
                ["Title"] = "Test Title",
                ["Summary"] = "Test Summary",
                ["Content"] = "Test Content",
                ["PublishDate"] = "2025-09-24",
                ["Reporter"] = "Alice Smith",
                ["CustomField"] = "CustomValue"
            };

            // Act
            var (article, reporter) = _sut.Map(record);

            // Assert
            Assert.Single(article.ExtraFields);
        }
    }
}

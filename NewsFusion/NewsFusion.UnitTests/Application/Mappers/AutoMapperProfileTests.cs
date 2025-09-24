using AutoMapper;
using NewsFusion.Application.Mappers.MappingProfiles;

namespace NewsFusion.UnitTests.Application.Mappers;

public class AutoMapperProfileTests
{
    [Fact]
    public void ArticleProfile_ShouldHaveValidConfiguration()
    {
        // Arrange
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<ArticleProfile>();
        });

        // Act & Assert
        config.AssertConfigurationIsValid();
    }
}
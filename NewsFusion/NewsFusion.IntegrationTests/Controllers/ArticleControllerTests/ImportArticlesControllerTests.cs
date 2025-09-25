using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using NewsFusion.Infrastructure;
using Xunit;

namespace NewsFusion.IntegrationTests.Controllers
{
    public class ImportArticlesControllerTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;
        private readonly CustomWebApplicationFactory _factory;

        public ImportArticlesControllerTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task ImportArticles_ShouldReturnBadRequest_WhenFileIsNotProvided()
        {
            // Arrange
            var content = new MultipartFormDataContent(); 
            var requestUri = "/api/articles/";

            // Act
            var response = await _client.PostAsync(requestUri, content);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task ImportArticles_ShouldReturnOk_WhenFileIsProvided()
        {
            // Arrange
            var content = new MultipartFormDataContent();
            
            var fileContent = new ByteArrayContent(System.Text.Encoding.UTF8.GetBytes("Title,Summary,Content\nTest,Summary,Content"));
            fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse("text/csv");
            content.Add(fileContent, "File", "test-articles.csv");

            var requestUri = "/api/articles/";

            // Act
            var response = await _client.PostAsync(requestUri, content);
            var responseBody = await response.Content.ReadAsStringAsync();

            // Assert
            Assert.True(response.IsSuccessStatusCode);
            Assert.Contains("Articles imported successfully", responseBody); 
        }
    }
}

using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using NewsFusion.Application.DTOs;
using NewsFusion.Infrastructure;
using Xunit;

namespace NewsFusion.IntegrationTests.Controllers
{
    public class GetRecentArticlesControllerTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;
        private readonly CustomWebApplicationFactory _factory;

        public GetRecentArticlesControllerTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetRecentArticles_ShouldReturnArticlesInDescendingOrder_WhenPageNumberAndSizeProvided()
        {
            // Arrange
            var requestUri = "/api/articles/recent?days=7&pageNumber=1&pageSize=5";

            // Act
            var response = await _client.GetAsync(requestUri);
            var responseBody = await response.Content.ReadAsStringAsync();

            // Assert
            Assert.True(response.IsSuccessStatusCode);
            var result = await response.Content.ReadFromJsonAsync<PaginatedResult<ArticleDto>>();
            Assert.NotNull(result);
            var expectedOrder = result.Results.OrderByDescending(a => a.PublishDate).ToList();
            Assert.True(result.Results.SequenceEqual(expectedOrder));
        }

        [Fact]
        public async Task GetRecentArticles_ShouldReturnEmptyList_WhenNoArticlesExist()
        {
            // Arrange
            var requestUri = "/api/articles/recent?days=7&pageNumber=2&pageSize=5";

            // Act
            var response = await _client.GetAsync(requestUri);

            // Assert
            Assert.True(response.IsSuccessStatusCode);
            var result = await response.Content.ReadFromJsonAsync<PaginatedResult<ArticleDto>>();
            Assert.NotNull(result);
            Assert.Empty(result.Results);
        }

        [Fact]
        public async Task GetRecentArticles_ShouldReturnPagedResults_WhenPageSizeIsSmallerThanTotalArticles()
        {
            // Arrange
            var requestUri = "/api/articles/recent?days=7&pageNumber=1&pageSize=1";

            // Act
            var response = await _client.GetAsync(requestUri);

            // Assert
            Assert.True(response.IsSuccessStatusCode);
            var result = await response.Content.ReadFromJsonAsync<PaginatedResult<ArticleDto>>();
            Assert.NotNull(result);
            Assert.Single(result.Results);
        }

        [Fact]
        public async Task GetRecentArticles_ShouldReturnEmptyList_WhenPageNumberIsOutOfRange()
        {
            // Arrange
            var requestUri = "/api/articles/recent?days=7&pageNumber=999&pageSize=5";

            // Act
            var response = await _client.GetAsync(requestUri);

            // Assert
            Assert.True(response.IsSuccessStatusCode);
            var result = await response.Content.ReadFromJsonAsync<PaginatedResult<ArticleDto>>();
            Assert.NotNull(result);
            Assert.Empty(result.Results);
        }

        [Fact]
        public async Task GetRecentArticles_ShouldReturnBadRequest_WhenPageNumberOrSizeIsInvalid()
        {
            // Arrange
            var requestUri = "/api/articles/recent?days=7&pageNumber=-1&pageSize=0";

            // Act
            var response = await _client.GetAsync(requestUri);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
    }
}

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
    public class GetArticlesOrderByDateControllerTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;
        private readonly CustomWebApplicationFactory _factory;


        public GetArticlesOrderByDateControllerTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetArticlesService_ShouldReturnArticlesInDescendingOrder_WhenPageNumberAndSizeProvided()
        {
            // Arrange
            var pageNumber = 1;
            var pageSize = 5;
            var requestUri = $"/api/articles/ordered-by-date?pageNumber={pageNumber}&pageSize={pageSize}";

            // Act
            var response = await _client.GetAsync(requestUri);
            var responseBody = await response.Content.ReadAsStringAsync();
            Assert.True(response.IsSuccessStatusCode, $"Status {response.StatusCode}. Body: {responseBody}");

            var result = await response.Content.ReadFromJsonAsync<PaginatedResult<ArticleDto>>();

            // Assert
            Assert.NotNull(result);
            var expectedOrder = result.Results.OrderByDescending(a => a.PublishDate).ToList();
            Assert.True(result.Results.SequenceEqual(expectedOrder));
        }

        [Fact]
        public async Task GetArticlesService_ShouldReturnEmptyList_WhenNoArticlesExist()
        {
            // Arrange
            var requestUri = "/api/articles/ordered-by-date?pageNumber=2&pageSize=5";

            // Act
            var response = await _client.GetAsync(requestUri);

            // Assert
            Assert.True(response.IsSuccessStatusCode);
            var result = await response.Content.ReadFromJsonAsync<PaginatedResult<ArticleDto>>();
            Assert.NotNull(result);
            Assert.Empty(result.Results);
        }

        [Fact]
        public async Task GetArticlesService_ShouldReturnPagedResults_WhenPageSizeIsSmallerThanTotalArticles()
        {
            // Arrange
            var pageNumber = 1;
            var pageSize = 1;
            var requestUri = $"/api/articles/ordered-by-date?pageNumber={pageNumber}&pageSize={pageSize}";
            
            // Act
            var response = await _client.GetAsync(requestUri);

            // Assert
            Assert.True(response.IsSuccessStatusCode);
            var result = await response.Content.ReadFromJsonAsync<PaginatedResult<ArticleDto>>();
            Assert.NotNull(result);
            Assert.Single(result.Results);
        }

        [Fact]
        public async Task GetArticlesService_ShouldReturnEmptyList_WhenPageNumberIsOutOfRange()
        {
            // Arrange
            var pageNumber = 999;
            var pageSize = 5;
            var requestUri = $"/api/articles/ordered-by-date?pageNumber={pageNumber}&pageSize={pageSize}";

            // Act
            var response = await _client.GetAsync(requestUri);

            // Assert
            Assert.True(response.IsSuccessStatusCode);
            var result = await response.Content.ReadFromJsonAsync<PaginatedResult<ArticleDto>>();
            Assert.NotNull(result);
            Assert.Empty(result.Results);
        }

        [Fact]
        public async Task GetArticlesService_ShouldReturnBadRequest_WhenPageNumberOrSizeIsInvalid()
        {
            // Arrange
            var requestUri = "/api/articles/ordered-by-date?pageNumber=-1&pageSize=0";

            // Act
            var response = await _client.GetAsync(requestUri);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
    }
}
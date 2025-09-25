using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using NewsFusion.Application.DTOs;
using Xunit;

namespace NewsFusion.IntegrationTests.Controllers
{
    public class GetTopReportersControllerTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public GetTopReportersControllerTests(CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetTopReporters_ShouldReturnReporters_WhenDataExists()
        {
            // Arrange
            var fromDate = DateTime.UtcNow.AddYears(-2).ToString("yyyy-MM-dd");
            var top = 5;
            var requestUri = $"/api/reporters/top?fromDate={fromDate}&top={top}";

            // Act
            var response = await _client.GetAsync(requestUri);
            var responseBody = await response.Content.ReadAsStringAsync();
            Assert.True(response.IsSuccessStatusCode);

            var result = await response.Content.ReadFromJsonAsync<List<TopReporterDto>>();

            // Assert
            Assert.NotNull(result);
            Assert.NotEmpty(result);
            Assert.All(result, r => Assert.False(string.IsNullOrEmpty(r.FirstName)));
        }

        [Fact]
        public async Task GetTopReporters_ShouldReturnEmptyList_WhenNoReportersFoundInDateRange()
        {
            // Arrange
            var fromDate = DateTime.UtcNow.AddYears(10).ToString("yyyy-MM-dd");
            var top = 5;
            var requestUri = $"/api/reporters/top?fromDate={fromDate}&top={top}";

            // Act
            var response = await _client.GetAsync(requestUri);

            // Assert
            Assert.False(response.IsSuccessStatusCode);
        }

        [Fact]
        public async Task GetTopReporters_ShouldRespectTopLimit_WhenTopIsLessThanTotalReporters()
        {
            // Arrange
            var fromDate = DateTime.UtcNow.AddYears(-2).ToString("yyyy-MM-dd");
            var top = 1;
            var requestUri = $"/api/reporters/top?fromDate={fromDate}&top={top}";

            // Act
            var response = await _client.GetAsync(requestUri);

            // Assert
            Assert.True(response.IsSuccessStatusCode);
            var result = await response.Content.ReadFromJsonAsync<List<TopReporterDto>>();
            Assert.NotNull(result);
            Assert.Single(result);
        }

        [Fact]
        public async Task GetTopReporters_ShouldReturnBadRequest_WhenTopIsInvalid()
        {
            // Arrange
            var fromDate = DateTime.UtcNow.AddYears(-2).ToString("yyyy-MM-dd");
            var requestUri = $"/api/reporters/top?fromDate={fromDate}&top=0";

            // Act
            var response = await _client.GetAsync(requestUri);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
    }
}

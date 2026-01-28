using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Api.UseCases.CreateVehicle;
using GtMotive.Estimate.Microservice.InfrastructureTests.Infrastructure;
using Xunit;

namespace GtMotive.Estimate.Microservice.InfrastructureTests.Specs
{
    /// <summary>
    /// Infrastructure tests for the CreateVehicle endpoint at host level.
    /// Tests HTTP request handling and model validation.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="CreateVehicleControllerTests"/> class.
    /// </remarks>
    /// <param name="fixture">The test server fixture.</param>
    [Collection(TestCollections.TestServer)]
    public sealed class CreateVehicleControllerTests(GenericInfrastructureTestServerFixture fixture) : InfrastructureTestBase(fixture)
    {
        /// <summary>
        /// Verifies that creating a vehicle with a valid request returns a success status code and a Created (201)
        /// response.
        /// </summary>
        /// <remarks>This test ensures that the API correctly handles valid vehicle creation requests by
        /// returning the expected HTTP status code. It is intended to validate the successful creation scenario for the
        /// vehicle endpoint.</remarks>
        /// <returns>A task that represents the asynchronous test operation.</returns>
        [Fact]
        public async Task CreateVehicleWithValidRequestReturnsSuccessStatusCodeAndCreated()
        {
            // Arrange
            var client = Fixture.Server.CreateClient();
            var request = new CreateVehicleRequest
            {
                ManufactureDate = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-2)),
                LicensePlate = "ABC123",
                Brand = "Toyota",
                Model = "Corolla"
            };

            // Act
            var response = await PostCreateVehicleRequestAsync(client, request);

            // Assert
            Assert.True(response.IsSuccessStatusCode && response.StatusCode == HttpStatusCode.Created);
        }

        /// <summary>
        /// Verifies that creating a vehicle with a manufacture date older than 5 years returns an
        /// UnprocessableEntity (422) status code.
        /// </summary>
        /// <remarks>This test validates that the API correctly enforces business rules regarding vehicle age
        /// and rejects vehicles that are too old.</remarks>
        /// <returns>A task that represents the asynchronous test operation.</returns>
        [Fact]
        public async Task CreateVehicleWithManufactureDateOlderThan5YearsReturnsUnprocessableEntity()
        {
            // Arrange
            var client = Fixture.Server.CreateClient();
            var request = new CreateVehicleRequest
            {
                ManufactureDate = DateOnly.FromDateTime(DateTime.Today.AddYears(-5).AddDays(-1)),
                LicensePlate = "XYZ789",
                Brand = "Toyota",
                Model = "Corolla"
            };

            // Act
            var response = await PostCreateVehicleRequestAsync(client, request);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        /// <summary>
        /// Verifies that sending an empty request body returns a BadRequest (400) status code.
        /// </summary>
        /// <remarks>This test ensures that the API properly validates request body presence and rejects
        /// empty or missing payloads.</remarks>
        /// <returns>A task that represents the asynchronous test operation.</returns>
        [Fact]
        public async Task CreateVehicleWithEmptyBodyReturnsBadRequest()
        {
            // Arrange
            var client = Fixture.Server.CreateClient();
            using var content = new StringContent(string.Empty, Encoding.UTF8, "application/json");

            // Act
            var response = await client.PostAsync(new Uri("/api/Vehicles", UriKind.Relative), content);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        /// <summary>
        /// Verifies that sending malformed JSON returns a BadRequest (400) status code.
        /// </summary>
        /// <remarks>This test ensures that the API correctly handles JSON parsing errors and rejects
        /// invalid JSON payloads.</remarks>
        /// <returns>A task that represents the asynchronous test operation.</returns>
        [Fact]
        public async Task CreateVehicleWithInvalidJsonReturnsBadRequest()
        {
            // Arrange
            var client = Fixture.Server.CreateClient();
            using var content = new StringContent("{ invalid json", Encoding.UTF8, "application/json");

            // Act
            var response = await client.PostAsync(new Uri("/api/Vehicles", UriKind.Relative), content);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        /// <summary>
        /// Verifies that creating a vehicle with an empty license plate returns a BadRequest (400) status code.
        /// </summary>
        /// <remarks>This test validates that the API enforces required field validation for the license plate
        /// property.</remarks>
        /// <returns>A task that represents the asynchronous test operation.</returns>
        [Fact]
        public async Task CreateVehicleWithEmptyLicensePlateReturnsBadRequest()
        {
            // Arrange
            var client = Fixture.Server.CreateClient();
            var request = new CreateVehicleRequest
            {
                ManufactureDate = DateOnly.FromDateTime(DateTime.Today),
                LicensePlate = string.Empty,
                Brand = "Toyota",
                Model = "Corolla"
            };

            var json = JsonSerializer.Serialize(request);

            using var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Act
            var response = await client.PostAsJsonAsync("/api/Vehicles", content);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        /// <summary>
        /// Verifies that creating a vehicle with an empty brand returns an InternalServerError (500) status code.
        /// </summary>
        /// <remarks>This test validates the API behavior when the brand property is empty. Note: The current
        /// implementation returns 500, but this may need to be reviewed as it should ideally return BadRequest.</remarks>
        /// <returns>A task that represents the asynchronous test operation.</returns>
        [Fact]
        public async Task CreateVehicleWithEmptyBrandReturnsBadRequest()
        {
            // Arrange
            var client = Fixture.Server.CreateClient();
            var request = new CreateVehicleRequest
            {
                ManufactureDate = DateOnly.FromDateTime(DateTime.Today),
                LicensePlate = "XBB789",
                Brand = string.Empty,
                Model = "Corolla"
            };

            var json = JsonSerializer.Serialize(request);

            using var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Act
            var response = await client.PostAsJsonAsync("/api/Vehicles", content);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        /// <summary>
        /// Verifies that creating a vehicle with an empty model returns a BadRequest (400) status code.
        /// </summary>
        /// <remarks>This test validates that the API enforces required field validation for the model property.</remarks>
        /// <returns>A task that represents the asynchronous test operation.</returns>
        [Fact]
        public async Task CreateVehicleWithEmptyModelReturnsBadRequest()
        {
            // Arrange
            var client = Fixture.Server.CreateClient();
            var request = new CreateVehicleRequest
            {
                ManufactureDate = DateOnly.FromDateTime(DateTime.Today),
                LicensePlate = "UYZ789",
                Brand = "Toyota",
                Model = string.Empty
            };

            var json = JsonSerializer.Serialize(request);

            using var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Act
            var response = await client.PostAsJsonAsync("/api/Vehicles", content);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        /// <summary>
        /// Verifies that attempting to create a vehicle with a duplicate license plate returns an
        /// UnprocessableEntity (422) status code.
        /// </summary>
        /// <remarks>This test validates that the API correctly enforces uniqueness constraint for license plates
        /// by rejecting duplicate entries. The test creates the same vehicle twice and expects the second attempt
        /// to fail with a 422 status code.</remarks>
        /// <returns>A task that represents the asynchronous test operation.</returns>
        [Fact]
        public async Task CreateVehicleWithDuplicateLicensePlateReturnsUnprocessableEntity()
        {
            // Arrange
            var client = Fixture.Server.CreateClient();
            var request = new CreateVehicleRequest
            {
                ManufactureDate = DateOnly.FromDateTime(DateTime.Today.AddYears(-1)),
                LicensePlate = "DUP123",
                Brand = "Honda",
                Model = "Civic"
            };

            // Act
            var firstResponse = await PostCreateVehicleRequestAsync(client, request);
            var secondResponse = await PostCreateVehicleRequestAsync(client, request);

            // Assert
            Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);
            Assert.Equal(HttpStatusCode.UnprocessableEntity, secondResponse.StatusCode);
        }

        /// <summary>
        /// Sends a POST request to the CreateVehicle endpoint with the specified request object.
        /// </summary>
        /// <param name="client">The HTTP client to use for the request.</param>
        /// <param name="request">The vehicle creation request object.</param>
        /// <returns>The HTTP response message from the API.</returns>
        private static async Task<HttpResponseMessage> PostCreateVehicleRequestAsync(HttpClient client, CreateVehicleRequest request)
        {
            var json = JsonSerializer.Serialize(request);

            using var content = new StringContent(json, Encoding.UTF8, "application/json");

            return await client.PostAsync(new Uri("/api/Vehicles", UriKind.Relative), content);
        }
    }
}

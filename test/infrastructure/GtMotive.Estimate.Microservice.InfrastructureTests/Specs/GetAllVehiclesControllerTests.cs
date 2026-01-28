using System;
using System.Net;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.InfrastructureTests.Infrastructure;
using Xunit;

namespace GtMotive.Estimate.Microservice.InfrastructureTests.Specs
{
    /// <summary>
    /// Infrastructure tests for the GetAllVehicles endpoint at host level.
    /// Tests HTTP request handling and response validation.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="GetAllVehiclesControllerTests"/> class.
    /// </remarks>
    /// <param name="fixture">The test server fixture.</param>
    [Collection(TestCollections.TestServer)]
    public sealed class GetAllVehiclesControllerTests(GenericInfrastructureTestServerFixture fixture) : InfrastructureTestBase(fixture)
    {
        /// <summary>
        /// Verifies that getting all vehicles returns a success status code and an OK (200) response.
        /// </summary>
        /// <remarks>This test ensures that the API correctly handles requests to retrieve all vehicles
        /// by returning the expected HTTP status code. It validates the successful retrieval scenario for the
        /// vehicles endpoint.</remarks>
        /// <returns>A task that represents the asynchronous test operation.</returns>
        [Fact]
        public async Task GetAllVehiclesReturnsSuccessStatusCodeAndOk()
        {
            // Arrange
            var client = Fixture.Server.CreateClient();

            // Act
            var response = await client.GetAsync(new Uri("/api/Vehicles", UriKind.Relative));

            // Assert
            Assert.True(response.IsSuccessStatusCode && response.StatusCode == HttpStatusCode.OK);
        }
    }
}

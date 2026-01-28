#nullable enable

using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Api.UseCases.CreateVehicle;
using GtMotive.Estimate.Microservice.Api.UseCases.GetAllVehicles;
using GtMotive.Estimate.Microservice.FunctionalTests.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace GtMotive.Estimate.Microservice.FunctionalTests.Specs
{
    /// <summary>
    /// Functional tests for <see cref="GetAllVehiclesHandler"/>.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="GetAllVehiclesHandlerFunctionalTests"/> class.
    /// </remarks>
    /// <param name="fixture">The composition root test fixture.</param>
    public sealed class GetAllVehiclesHandlerFunctionalTests(CompositionRootTestFixture fixture)
        : FunctionalTestBase(fixture), IAsyncLifetime
    {
        public new async Task InitializeAsync()
        {
            // Limpiar la base de datos antes de cada test
            await Fixture.ResetDatabaseAsync();
        }

        public new Task DisposeAsync() => Task.CompletedTask;

        /// <summary>
        /// Verifies that getting all vehicles when no vehicles exist returns an OK result with an empty collection.
        /// </summary>
        /// <remarks>
        /// This functional test validates the complete flow from the handler through the use case,
        /// repository, ensuring that an empty collection is returned when no vehicles exist.
        /// </remarks>
        /// <returns>A task that represents the asynchronous test operation.</returns>
        [Fact]
        public async Task HandleWithNoVehiclesReturnsEmptyCollection()
        {
            // Arrange
            var request = new GetAllVehiclesRequest();

            // Act
            OkObjectResult? result = null;
            await Fixture.UsingHandlerForRequestResponse<GetAllVehiclesRequest, IActionResult>(async handler =>
            {
                var actionResult = await handler.Handle(request, CancellationToken.None);
                result = actionResult as OkObjectResult;
            });

            // Assert
            Assert.NotNull(result);
            Assert.Equal(StatusCodes.Status200OK, result.StatusCode);
            Assert.NotNull(result.Value);

            var response = result.Value as GetAllVehiclesResponse;
            Assert.NotNull(response);
            Assert.NotNull(response.Vehicles);
            Assert.Empty(response.Vehicles);
        }

        /// <summary>
        /// Verifies that getting all vehicles returns all existing vehicles with correct data.
        /// </summary>
        /// <remarks>
        /// This functional test validates the complete flow from the handler through the use case,
        /// repository, ensuring that all vehicles are retrieved correctly with their complete information.
        /// The test first creates multiple vehicles, then retrieves all of them.
        /// </remarks>
        /// <returns>A task that represents the asynchronous test operation.</returns>
        [Fact]
        public async Task HandleWithExistingVehiclesReturnsAllVehicles()
        {
            // Arrange - Create multiple vehicles first
            var vehicle1Request = new CreateVehicleRequest
            {
                ManufactureDate = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-2)),
                LicensePlate = $"ABC{Guid.NewGuid():N}"[..10],
                Brand = "Honda",
                Model = "Civic"
            };

            var vehicle2Request = new CreateVehicleRequest
            {
                ManufactureDate = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-3)),
                LicensePlate = $"DEF{Guid.NewGuid():N}"[..10],
                Brand = "Toyota",
                Model = "Corolla"
            };

            var vehicle3Request = new CreateVehicleRequest
            {
                ManufactureDate = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-1)),
                LicensePlate = $"GHI{Guid.NewGuid():N}"[..10],
                Brand = "Ford",
                Model = "Focus"
            };

            // Create the vehicles
            var vehicle1Id = Guid.Empty;
            var vehicle2Id = Guid.Empty;
            var vehicle3Id = Guid.Empty;

            await Fixture.UsingHandlerForRequestResponse<CreateVehicleRequest, IActionResult>(async handler =>
            {
                var result1 = await handler.Handle(vehicle1Request, CancellationToken.None) as CreatedResult;
                vehicle1Id = ((CreateVehicleResponse)result1!.Value!).VehicleId;
            });

            await Fixture.UsingHandlerForRequestResponse<CreateVehicleRequest, IActionResult>(async handler =>
            {
                var result2 = await handler.Handle(vehicle2Request, CancellationToken.None) as CreatedResult;
                vehicle2Id = ((CreateVehicleResponse)result2!.Value!).VehicleId;
            });

            await Fixture.UsingHandlerForRequestResponse<CreateVehicleRequest, IActionResult>(async handler =>
            {
                var result3 = await handler.Handle(vehicle3Request, CancellationToken.None) as CreatedResult;
                vehicle3Id = ((CreateVehicleResponse)result3!.Value!).VehicleId;
            });

            var getAllRequest = new GetAllVehiclesRequest();

            // Act
            OkObjectResult? result = null;
            await Fixture.UsingHandlerForRequestResponse<GetAllVehiclesRequest, IActionResult>(async handler =>
            {
                var actionResult = await handler.Handle(getAllRequest, CancellationToken.None);
                result = actionResult as OkObjectResult;
            });

            // Assert
            Assert.NotNull(result);
            Assert.Equal(StatusCodes.Status200OK, result.StatusCode);
            Assert.NotNull(result.Value);

            var response = result.Value as GetAllVehiclesResponse;
            Assert.NotNull(response);
            Assert.NotNull(response.Vehicles);
            Assert.Equal(3, response.Vehicles.Count);

            // Verify that all created vehicles are present in the response
            var createdVehicleIds = new[] { vehicle1Id, vehicle2Id, vehicle3Id };
            var returnedVehicleIds = response.Vehicles.Select(v => v.Id).ToList();

            foreach (var vehicleId in createdVehicleIds)
            {
                Assert.Contains(vehicleId, returnedVehicleIds);
            }

            // Verify specific vehicle data
            var vehicle1 = response.Vehicles.First(v => v.Id == vehicle1Id);
            Assert.Equal(vehicle1Request.LicensePlate, vehicle1.LicensePlate);
            Assert.Equal(vehicle1Request.Brand, vehicle1.Brand);
            Assert.Equal(vehicle1Request.Model, vehicle1.Model);
            Assert.Equal(vehicle1Request.ManufactureDate, vehicle1.ManufactureDate);

            var vehicle2 = response.Vehicles.First(v => v.Id == vehicle2Id);
            Assert.Equal(vehicle2Request.LicensePlate, vehicle2.LicensePlate);
            Assert.Equal(vehicle2Request.Brand, vehicle2.Brand);
            Assert.Equal(vehicle2Request.Model, vehicle2.Model);
            Assert.Equal(vehicle2Request.ManufactureDate, vehicle2.ManufactureDate);

            var vehicle3 = response.Vehicles.First(v => v.Id == vehicle3Id);
            Assert.Equal(vehicle3Request.LicensePlate, vehicle3.LicensePlate);
            Assert.Equal(vehicle3Request.Brand, vehicle3.Brand);
            Assert.Equal(vehicle3Request.Model, vehicle3.Model);
            Assert.Equal(vehicle3Request.ManufactureDate, vehicle3.ManufactureDate);
        }
    }
}

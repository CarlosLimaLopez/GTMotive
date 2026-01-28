#nullable enable

using System;
using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Api.UseCases.CreateVehicle;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.CreateVehicle;
using GtMotive.Estimate.Microservice.Domain;
using GtMotive.Estimate.Microservice.FunctionalTests.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace GtMotive.Estimate.Microservice.FunctionalTests.Specs
{
    /// <summary>
    /// Functional tests for <see cref="CreateVehicleHandler"/>.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="CreateVehicleHandlerFunctionalTests"/> class.
    /// </remarks>
    /// <param name="fixture">The composition root test fixture.</param>
    public sealed class CreateVehicleHandlerFunctionalTests(CompositionRootTestFixture fixture) : FunctionalTestBase(fixture)
    {
        /// <summary>
        /// Verifies that creating a vehicle with valid data returns a CreatedAtRoute result with status code 201.
        /// </summary>
        /// <remarks>
        /// This functional test validates the complete flow from the handler through the use case,
        /// repository, and unit of work, ensuring the vehicle is persisted correctly.
        /// </remarks>
        /// <returns>A task that represents the asynchronous test operation.</returns>
        [Fact]
        public async Task HandleWithValidRequestReturnsCreatedAtRouteResult()
        {
            // Arrange
            var request = new CreateVehicleRequest
            {
                ManufactureDate = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-2)),
                LicensePlate = "XYZ789",
                Brand = "Honda",
                Model = "Civic"
            };

            // Act
            CreatedResult? result = null;
            await Fixture.UsingHandlerForRequestResponse<CreateVehicleRequest, IActionResult>(async handler =>
            {
                var actionResult = await handler.Handle(request, CancellationToken.None);
                result = actionResult as CreatedResult;
            });

            // Assert
            Assert.NotNull(result);
            Assert.Equal(StatusCodes.Status201Created, result.StatusCode);
            Assert.NotNull(result.Location);

            var output = result.Value as CreateVehicleOutput;
            Assert.NotNull(output);
            Assert.NotEqual(Guid.Empty, output.VehicleId);

            Assert.Contains($"/api/Vehicles/{output.VehicleId}", result.Location, StringComparison.Ordinal);
        }

        /// <summary>
        /// Verifies that creating a vehicle with a manufacture date older than 5 years throws a DomainException.
        /// </summary>
        /// <remarks>
        /// This functional test validates the complete flow from the handler through the use case,
        /// ensuring that the domain validation rule preventing vehicles older than 5 years is enforced.
        /// Since there is no exception handling in the handler, the DomainException propagates to the caller.
        /// </remarks>
        /// <returns>A task that represents the asynchronous test operation.</returns>
        [Fact]
        public async Task HandleWithManufactureDateOlderThan5YearsThrowsDomainException()
        {
            // Arrange
            var oldManufactureDate = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-5).AddDays(-1));
            var request = new CreateVehicleRequest
            {
                ManufactureDate = oldManufactureDate,
                LicensePlate = "OLD123",
                Brand = "Toyota",
                Model = "Camry"
            };

            // Act & Assert
            DomainException? exception = null;
            await Fixture.UsingHandlerForRequestResponse<CreateVehicleRequest, IActionResult>(async handler =>
            {
                exception = await Assert.ThrowsAsync<DomainException>(async () =>
                    await handler.Handle(request, CancellationToken.None));
            });

            Assert.NotNull(exception);
            Assert.Contains("Vehicles older than 5 years cannot be created", exception.Message, StringComparison.Ordinal);
        }

        /// <summary>
        /// Verifies that creating a vehicle with a duplicate license plate returns an UnprocessableEntity result with status code 422.
        /// </summary>
        /// <remarks>
        /// This functional test validates the complete flow from the handler through the use case,
        /// ensuring that the business rule preventing duplicate license plates is enforced.
        /// The test first creates a vehicle successfully, then attempts to create another vehicle
        /// with the same license plate, expecting a 422 Unprocessable Entity response.
        /// </remarks>
        /// <returns>A task that represents the asynchronous test operation.</returns>
        [Fact]
        public async Task HandleWithDuplicateLicensePlateReturnsUnprocessableEntity()
        {
            // Arrange
            var licensePlate = $"DUP{Guid.NewGuid():N}"[..10]; // Generate unique license plate for this test
            var firstRequest = new CreateVehicleRequest
            {
                ManufactureDate = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-3).AddDays(-1)),
                LicensePlate = licensePlate,
                Brand = "Ford",
                Model = "Focus"
            };

            var duplicateRequest = new CreateVehicleRequest
            {
                ManufactureDate = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-2).AddDays(-1)),
                LicensePlate = licensePlate,
                Brand = "Chevrolet",
                Model = "Cruze"
            };

            // Act - First create a vehicle successfully
            CreatedResult? firstResult = null;
            await Fixture.UsingHandlerForRequestResponse<CreateVehicleRequest, IActionResult>(async handler =>
            {
                var actionResult = await handler.Handle(firstRequest, CancellationToken.None);
                firstResult = actionResult as CreatedResult;
            });

            // Assert first creation was successful
            Assert.NotNull(firstResult);
            Assert.Equal(StatusCodes.Status201Created, firstResult.StatusCode);

            // Act - Attempt to create vehicle with duplicate license plate
            UnprocessableEntityObjectResult? duplicateResult = null;
            await Fixture.UsingHandlerForRequestResponse<CreateVehicleRequest, IActionResult>(async handler =>
            {
                var actionResult = await handler.Handle(duplicateRequest, CancellationToken.None);
                duplicateResult = actionResult as UnprocessableEntityObjectResult;
            });

            // Assert duplicate creation returns UnprocessableEntity
            Assert.NotNull(duplicateResult);
            Assert.Equal(StatusCodes.Status422UnprocessableEntity, duplicateResult.StatusCode);
            Assert.NotNull(duplicateResult.Value);

            var problemDetails = duplicateResult.Value as ProblemDetails;
            Assert.NotNull(problemDetails);
            Assert.Equal("Unprocessable Entity", problemDetails.Title);
            Assert.Contains("A vehicle with this license plate already exists", problemDetails.Detail, StringComparison.Ordinal);
            Assert.Equal(StatusCodes.Status422UnprocessableEntity, problemDetails.Status);
        }
    }
}

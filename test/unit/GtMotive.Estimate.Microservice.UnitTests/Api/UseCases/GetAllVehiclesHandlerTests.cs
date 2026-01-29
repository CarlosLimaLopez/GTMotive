using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using GtMotive.Estimate.Microservice.Api.UseCases;
using GtMotive.Estimate.Microservice.Api.UseCases.GetAllVehicles;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.GetAllVehicles;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace GtMotive.Estimate.Microservice.UnitTests.Api.UseCases
{
    /// <summary>
    /// Unit tests for <see cref="GetAllVehiclesHandler"/>.
    /// </summary>
    public sealed class GetAllVehiclesHandlerTests
    {
        private readonly Mock<IUseCase<GetAllVehiclesInput>> _useCaseMock;
        private readonly Mock<IGetAllVehiclesOutputPort> _outputPortMock;
        private readonly Mock<IWebApiPresenter> _presenterMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly GetAllVehiclesHandler _sut;

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAllVehiclesHandlerTests"/> class.
        /// </summary>
        /// <remarks>
        /// Sets up mock dependencies including the use case, output port, mapper, and presenter.
        /// The output port is configured to also implement IWebApiPresenter for testing purposes.
        /// </remarks>
        public GetAllVehiclesHandlerTests()
        {
            _useCaseMock = new Mock<IUseCase<GetAllVehiclesInput>>();
            _outputPortMock = new Mock<IGetAllVehiclesOutputPort>();
            _presenterMock = _outputPortMock.As<IWebApiPresenter>();
            _mapperMock = new Mock<IMapper>();

            _sut = new GetAllVehiclesHandler(
                _useCaseMock.Object,
                _outputPortMock.Object,
                _mapperMock.Object);
        }

        /// <summary>
        /// Verifies that Handle executes the use case and returns OkObjectResult when retrieving vehicles is successful.
        /// </summary>
        /// <remarks>
        /// This test ensures that when the use case completes successfully, the handler returns a 200 OK response
        /// with the appropriate vehicle collection.
        /// </remarks>
        /// <returns>A task that represents the asynchronous test operation.</returns>
        [Fact]
        public async Task HandleWithValidRequestReturnsOkObjectResult()
        {
            // Arrange
            var request = new GetAllVehiclesRequest
            {
            };

            var input = new GetAllVehiclesInput();

            var vehicles = new List<VehicleResponse>
            {
                new(
                    id: Guid.NewGuid(),
                    brand: "Toyota",
                    model: "Corolla",
                    manufactureDate: DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-2)),
                    licensePlate: "ABC123",
                    currentRentalId: null),
                new(
                    id: Guid.NewGuid(),
                    brand: "Honda",
                    model: "Civic",
                    manufactureDate: DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-1)),
                    licensePlate: "XYZ789",
                    currentRentalId: null)
            };

            var expectedResult = new OkObjectResult(new GetAllVehiclesResponse
            {
                Vehicles = vehicles
            });

            _mapperMock
                .Setup(m => m.Map<GetAllVehiclesInput>(request))
                .Returns(input);

            _useCaseMock
                .Setup(u => u.Execute(input))
                .Returns(Task.CompletedTask);

            _presenterMock
                .Setup(p => p.ActionResult)
                .Returns(expectedResult);

            // Act
            var result = await _sut.Handle(request, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(StatusCodes.Status200OK, okResult.StatusCode);

            var response = Assert.IsType<GetAllVehiclesResponse>(okResult.Value);
            Assert.NotNull(response);
            Assert.Equal(2, response.Vehicles.Count);
            Assert.Equal("ABC123", response.Vehicles.ElementAt(0).LicensePlate);
            Assert.Equal("XYZ789", response.Vehicles.ElementAt(1).LicensePlate);

            _mapperMock.Verify(m => m.Map<GetAllVehiclesInput>(request), Times.Once);
            _useCaseMock.Verify(u => u.Execute(input), Times.Once);
            _presenterMock.Verify(p => p.ActionResult, Times.Once);
        }
    }
}

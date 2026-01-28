using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.GetAllVehicles;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Domain.Vehicles;
using Moq;
using Xunit;

namespace GtMotive.Estimate.Microservice.UnitTests.ApplicationCore.UseCases.GetAllVehicles
{
    /// <summary>
    /// Unit tests for <see cref="GetAllVehiclesUseCase"/>.
    /// </summary>
    public sealed class GetAllVehiclesUseCaseTests
    {
        private readonly Mock<IVehicleRepository> _vehicleRepositoryMock;
        private readonly Mock<IGetAllVehiclesOutputPort> _outputPortMock;
        private readonly Mock<IAppLogger<GetAllVehiclesUseCase>> _loggerMock;
        private readonly GetAllVehiclesUseCase _sut;

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAllVehiclesUseCaseTests"/> class.
        /// </summary>
        /// <remarks>
        /// Sets up mock dependencies including the vehicle repository, output port, and logger.
        /// Prepares the system under test (SUT) for use in test methods.
        /// </remarks>
        public GetAllVehiclesUseCaseTests()
        {
            _vehicleRepositoryMock = new Mock<IVehicleRepository>();
            _outputPortMock = new Mock<IGetAllVehiclesOutputPort>();
            _loggerMock = new Mock<IAppLogger<GetAllVehiclesUseCase>>();

            _sut = new GetAllVehiclesUseCase(
                _vehicleRepositoryMock.Object,
                _outputPortMock.Object,
                _loggerMock.Object);
        }

        /// <summary>
        /// Verifies that executing the use case with no vehicles in repository returns an empty collection
        /// and logs the appropriate information.
        /// </summary>
        /// <remarks>
        /// This test ensures that when the repository contains no vehicles, the use case returns an empty list
        /// and correctly handles the scenario with proper logging.
        /// </remarks>
        /// <returns>A task that represents the asynchronous test operation.</returns>
        [Fact]
        public async Task ExecuteWhenNoVehiclesExistReturnsEmptyCollection()
        {
            // Arrange
            var input = new GetAllVehiclesInput();
            var emptyVehicles = new List<Vehicle>().AsReadOnly();

            _vehicleRepositoryMock
                .Setup(x => x.GetAll())
                .ReturnsAsync(emptyVehicles);

            // Act
            await _sut.Execute(input);

            // Assert
            _vehicleRepositoryMock.Verify(x => x.GetAll(), Times.Once);

            _outputPortMock.Verify(
                x => x.StandardHandle(It.Is<GetAllVehiclesOutput>(o => o.Vehicles.Count == 0)),
                Times.Once);

            _loggerMock.Verify(
                x => x.LogInformation("Getting all vehicles"),
                Times.Once);

            _loggerMock.Verify(
                x => x.LogInformation("Retrieved {Count} vehicles", 0),
                Times.Once);
        }

        /// <summary>
        /// Verifies that executing the use case with vehicles in repository returns the correct collection
        /// and logs the appropriate information.
        /// </summary>
        /// <remarks>
        /// This test ensures that when the repository contains vehicles, the use case correctly retrieves them,
        /// maps them to output objects, and handles the response with proper logging.
        /// </remarks>
        /// <returns>A task that represents the asynchronous test operation.</returns>
        [Fact]
        public async Task ExecuteWithVehiclesReturnsCorrectCollection()
        {
            // Arrange
            var input = new GetAllVehiclesInput();
            var vehicle1 = new Vehicle(
                Guid.NewGuid(),
                DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-2)),
                "ABC123",
                "Toyota",
                "Corolla");

            var vehicle2 = new Vehicle(
                Guid.NewGuid(),
                DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-1)),
                "XYZ789",
                "Honda",
                "Civic");

            var vehicles = new List<Vehicle> { vehicle1, vehicle2 }.AsReadOnly();

            _vehicleRepositoryMock
                .Setup(x => x.GetAll())
                .ReturnsAsync(vehicles);

            // Act
            await _sut.Execute(input);

            // Assert
            _vehicleRepositoryMock.Verify(x => x.GetAll(), Times.Once);

            _outputPortMock.Verify(
                x => x.StandardHandle(It.Is<GetAllVehiclesOutput>(o =>
                    o.Vehicles.Count == 2 &&
                    o.Vehicles.Any(v => v.LicensePlate == "ABC123") &&
                    o.Vehicles.Any(v => v.LicensePlate == "XYZ789"))),
                Times.Once);

            _loggerMock.Verify(
                x => x.LogInformation("Getting all vehicles"),
                Times.Once);

            _loggerMock.Verify(
                x => x.LogInformation("Retrieved {Count} vehicles", 2),
                Times.Once);
        }
    }
}

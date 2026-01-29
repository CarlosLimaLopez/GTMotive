using System;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.CreateVehicle;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Domain.Vehicles;
using Moq;
using Xunit;

namespace GtMotive.Estimate.Microservice.UnitTests.ApplicationCore.UseCases.CreateVehicle
{
    /// <summary>
    /// Unit tests for <see cref="CreateVehicleUseCase"/>.
    /// </summary>
    public sealed class CreateVehicleUseCaseTests
    {
        private readonly Mock<IVehicleRepository> _vehicleRepositoryMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<ICreateVehicleOutputPort> _outputPortMock;
        private readonly Mock<IAppLogger<CreateVehicleUseCase>> _loggerMock;
        private readonly CreateVehicleUseCase _sut;

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateVehicleUseCaseTests"/> class for unit testing the CreateVehicleUseCase.
        /// component.
        /// </summary>
        /// <remarks>This constructor sets up mock dependencies required for testing, including the
        /// vehicle repository, unit of work, output port, and logger. It prepares the system under test (SUT) for use
        /// in test methods.</remarks>
        public CreateVehicleUseCaseTests()
        {
            _vehicleRepositoryMock = new Mock<IVehicleRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _outputPortMock = new Mock<ICreateVehicleOutputPort>();
            _loggerMock = new Mock<IAppLogger<CreateVehicleUseCase>>();

            _sut = new CreateVehicleUseCase(
                _vehicleRepositoryMock.Object,
                _unitOfWorkMock.Object,
                _outputPortMock.Object,
                _loggerMock.Object);
        }

        /// <summary>
        /// Verifies that executing the operation with a null input throws an ArgumentNullException.
        /// </summary>
        /// <remarks>This test ensures that the Execute method enforces null argument validation for its
        /// input parameter by throwing an ArgumentNullException when passed null.</remarks>
        /// <returns>A task that represents the asynchronous test operation.</returns>
        [Fact]
        public async Task ExecuteWithNullInputThrowsArgumentNullException()
        {
            // Arrange
            CreateVehicleInput input = null!;

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => _sut.Execute(input));
        }

        /// <summary>
        /// Verifies that executing the use case with valid input creates a vehicle successfully and triggers the
        /// expected repository, unit of work, output port, and logging interactions.
        /// </summary>
        /// <remarks>This test ensures that when provided with valid vehicle data, the use case adds the
        /// vehicle to the repository, commits the transaction, outputs the result, and logs the appropriate information. It also
        /// verifies that no duplicate license plate exists prior to creation.</remarks>
        /// <returns>A task that represents the asynchronous test operation.</returns>
        [Fact]
        public async Task ExecuteWithValidInputCreatesVehicleSuccessfully()
        {
            // Arrange
            var input = new CreateVehicleInput()
            {
                ManufactureDate = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-2)),
                LicensePlate = "ABC123",
                Brand = "Toyota",
                Model = "Corolla"
            };

            _vehicleRepositoryMock
                .Setup(x => x.ExistsByLicensePlate(input.LicensePlate))
                .ReturnsAsync(false);

            _unitOfWorkMock
                .Setup(x => x.CommitAsync())
                .Returns(Task.CompletedTask);

            // Act
            await _sut.Execute(input);

            // Assert
            _vehicleRepositoryMock.Verify(
                x => x.ExistsByLicensePlate(input.LicensePlate),
                Times.Once);

            _vehicleRepositoryMock.Verify(
                x => x.Add(It.Is<Vehicle>(v =>
                    v.LicensePlate == input.LicensePlate &&
                    v.Brand == input.Brand &&
                    v.Model == input.Model &&
                    v.ManufactureDate == input.ManufactureDate)),
                Times.Once);

            _unitOfWorkMock.Verify(x => x.CommitAsync(), Times.Once);

            _outputPortMock.Verify(
                x => x.StandardHandle(It.Is<CreateVehicleOutput>(o => o.VehicleId != Guid.Empty)),
                Times.Once);

            _loggerMock.Verify(
                x => x.LogInformation(
                    "Creating vehicle with license plate: {LicensePlate}",
                    input.LicensePlate),
                Times.Once);

            _loggerMock.Verify(
                x => x.LogInformation(
                    "Vehicle created successfully with ID: {VehicleId}",
                    It.IsAny<Guid>()),
                Times.Once);

            _loggerMock.VerifyNoOtherCalls();
        }

        /// <summary>
        /// Verifies that executing the use case with an existing license plate results in the UnprocessableEntityHandle
        /// method being called on the output port.
        /// </summary>
        /// <remarks>This test ensures that when a vehicle with the specified license plate already
        /// exists, the use case does not add a new vehicle or commit changes, and instead signals an unprocessable entity
        /// response. It also verifies that a warning is logged and that the standard output handler is not
        /// called.</remarks>
        /// <returns>A task that represents the asynchronous test operation.</returns>
        [Fact]
        public async Task ExecuteWhenLicensePlateAlreadyExistsCallsUnprocessableEntityHandle()
        {
            // Arrange
            var input = new CreateVehicleInput()
            {
                ManufactureDate = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-2)),
                LicensePlate = "ABC123",
                Brand = "Toyota",
                Model = "Corolla"
            };

            _vehicleRepositoryMock
                .Setup(x => x.ExistsByLicensePlate(input.LicensePlate))
                .ReturnsAsync(true);

            // Act
            await _sut.Execute(input);

            // Assert
            _vehicleRepositoryMock.Verify(
                x => x.ExistsByLicensePlate(input.LicensePlate),
                Times.Once);

            _vehicleRepositoryMock.Verify(
                x => x.Add(It.IsAny<Vehicle>()),
                Times.Never);

            _unitOfWorkMock.Verify(x => x.CommitAsync(), Times.Never);

            _outputPortMock.Verify(
                x => x.UnprocessableEntityHandle("A vehicle with this license plate already exists."),
                Times.Once);

            _outputPortMock.Verify(
                x => x.StandardHandle(It.IsAny<CreateVehicleOutput>()),
                Times.Never);

            _loggerMock.Verify(
                x => x.LogWarning(
                    "Vehicle with license plate {LicensePlate} already exists",
                    input.LicensePlate),
                Times.Once);
        }

        /// <summary>
        /// Verifies that the Execute method propagates exceptions thrown by the CommitAsync method,
        /// ensuring proper error handling during transaction commit.
        /// </summary>
        /// <remarks>This test ensures that when the unit of work's CommitAsync method fails,
        /// the exception is properly propagated to the caller for appropriate handling.</remarks>
        /// <returns>A task that represents the asynchronous test operation.</returns>
        [Fact]
        public async Task ExecuteWhenCommitFailsThrowsException()
        {
            // Arrange
            var input = new CreateVehicleInput()
            {
                ManufactureDate = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-2)),
                LicensePlate = "ABC123",
                Brand = "Toyota",
                Model = "Corolla"
            };

            _vehicleRepositoryMock
                .Setup(x => x.ExistsByLicensePlate(input.LicensePlate))
                .ReturnsAsync(false);

            var expectedException = new InvalidOperationException("Transaction commit failed");
            _unitOfWorkMock
                .Setup(x => x.CommitAsync())
                .ThrowsAsync(expectedException);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.Execute(input));

            Assert.Equal("Transaction commit failed", exception.Message);

            _vehicleRepositoryMock.Verify(
                x => x.ExistsByLicensePlate(input.LicensePlate),
                Times.Once);

            _vehicleRepositoryMock.Verify(
                x => x.Add(It.IsAny<Vehicle>()),
                Times.Once);

            _unitOfWorkMock.Verify(x => x.CommitAsync(), Times.Once);

            _outputPortMock.Verify(
                x => x.StandardHandle(It.IsAny<CreateVehicleOutput>()),
                Times.Never);
        }

        /// <summary>
        /// Verifies that executing the vehicle creation use case with multiple distinct vehicles generates unique
        /// vehicle identifiers for each created vehicle.
        /// </summary>
        /// <remarks>This test ensures that when the use case is executed with different vehicle inputs,
        /// each resulting vehicle is assigned a unique, non-empty identifier. It validates that no duplicate or default
        /// GUIDs are produced during the creation process.</remarks>
        /// <returns>A task that represents the asynchronous test operation.</returns>
        [Fact]
        public async Task ExecuteWithMultipleVehiclesGeneratesUniqueIds()
        {
            // Arrange
            var input1 = new CreateVehicleInput()
            {
                ManufactureDate = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-2)),
                LicensePlate = "ABC123",
                Brand = "Toyota",
                Model = "Corolla"
            };

            var input2 = new CreateVehicleInput()
            {
                ManufactureDate = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-1)),
                LicensePlate = "XYZ789",
                Brand = "Honda",
                Model = "Civic"
            };

            _vehicleRepositoryMock
                .Setup(x => x.ExistsByLicensePlate(It.IsAny<string>()))
                .ReturnsAsync(false);

            _unitOfWorkMock
                .Setup(x => x.CommitAsync())
                .Returns(Task.CompletedTask);

            var capturedIds = new System.Collections.Generic.List<Guid>();

            _outputPortMock
                .Setup(x => x.StandardHandle(It.IsAny<CreateVehicleOutput>()))
                .Callback<CreateVehicleOutput>(output => capturedIds.Add(output.VehicleId));

            // Act
            await _sut.Execute(input1);
            await _sut.Execute(input2);

            // Assert
            Assert.Equal(2, capturedIds.Count);
            Assert.NotEqual(capturedIds[0], capturedIds[1]);
            Assert.All(capturedIds, id => Assert.NotEqual(Guid.Empty, id));
        }

        /// <summary>
        /// Verifies that the Execute method throws an ObjectDisposedException when the unit of work has been disposed.
        /// </summary>
        /// <remarks>This test ensures that when attempting to commit a transaction on a disposed unit of work,
        /// an ObjectDisposedException is properly thrown, preventing operations on disposed resources.</remarks>
        /// <returns>A task that represents the asynchronous test operation.</returns>
        [Fact]
        public async Task ExecuteWhenUnitOfWorkIsDisposedThrowsObjectDisposedException()
        {
            // Arrange
            var input = new CreateVehicleInput()
            {
                ManufactureDate = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-2)),
                LicensePlate = "ABC123",
                Brand = "Toyota",
                Model = "Corolla"
            };

            _vehicleRepositoryMock
                .Setup(x => x.ExistsByLicensePlate(input.LicensePlate))
                .ReturnsAsync(false);

            _unitOfWorkMock
                .Setup(x => x.CommitAsync())
                .ThrowsAsync(new ObjectDisposedException("MongoUnitOfWork"));

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ObjectDisposedException>(() => _sut.Execute(input));

            Assert.Equal("MongoUnitOfWork", exception.ObjectName);

            _vehicleRepositoryMock.Verify(
                x => x.ExistsByLicensePlate(input.LicensePlate),
                Times.Once);

            _vehicleRepositoryMock.Verify(
                x => x.Add(It.IsAny<Vehicle>()),
                Times.Once);

            _unitOfWorkMock.Verify(x => x.CommitAsync(), Times.Once);

            _outputPortMock.Verify(
                x => x.StandardHandle(It.IsAny<CreateVehicleOutput>()),
                Times.Never);
        }
    }
}

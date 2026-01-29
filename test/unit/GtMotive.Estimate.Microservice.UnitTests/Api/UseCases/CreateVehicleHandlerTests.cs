using System;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using GtMotive.Estimate.Microservice.Api.UseCases;
using GtMotive.Estimate.Microservice.Api.UseCases.CreateVehicle;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.CreateVehicle;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace GtMotive.Estimate.Microservice.UnitTests.Api.UseCases
{
    /// <summary>
    /// Unit tests for <see cref="CreateVehicleHandler"/>.
    /// </summary>
    public sealed class CreateVehicleHandlerTests
    {
        private readonly Mock<IUseCase<CreateVehicleInput>> _useCaseMock;
        private readonly Mock<ICreateVehicleOutputPort> _outputPortMock;
        private readonly Mock<IWebApiPresenter> _presenterMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly CreateVehicleHandler _sut;

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateVehicleHandlerTests"/> class.
        /// </summary>
        /// <remarks>
        /// Sets up mock dependencies including the use case, output port, mapper, and presenter.
        /// The output port is configured to also implement IWebApiPresenter for testing purposes.
        /// </remarks>
        public CreateVehicleHandlerTests()
        {
            _useCaseMock = new Mock<IUseCase<CreateVehicleInput>>();
            _outputPortMock = new Mock<ICreateVehicleOutputPort>();
            _presenterMock = _outputPortMock.As<IWebApiPresenter>();
            _mapperMock = new Mock<IMapper>();

            _sut = new CreateVehicleHandler(
                _useCaseMock.Object,
                _outputPortMock.Object,
                _mapperMock.Object);
        }

        /// <summary>
        /// Verifies that Handle executes the use case and returns CreatedAtRouteResult when vehicle creation is successful.
        /// </summary>
        /// <remarks>
        /// This test ensures that when the use case completes successfully, the handler returns a 201 Created response
        /// with the appropriate route information and output data.
        /// </remarks>
        /// <returns>A task that represents the asynchronous test operation.</returns>
        [Fact]
        public async Task HandleWithValidRequestReturnsCreatedAtRouteResult()
        {
            // Arrange
            var request = new CreateVehicleRequest
            {
                ManufactureDate = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-2)),
                LicensePlate = "ABC123",
                Brand = "Toyota",
                Model = "Corolla"
            };

            var input = new CreateVehicleInput()
            {
                ManufactureDate = request.ManufactureDate,
                LicensePlate = request.LicensePlate,
                Brand = request.Brand,
                Model = request.Model
            };

            var output = new CreateVehicleOutput()
            {
                VehicleId = Guid.NewGuid()
            };

            var expectedResult = new CreatedAtRouteResult(
                "GetVehicleById",
                new { id = output.VehicleId },
                output);

            _mapperMock
                .Setup(m => m.Map<CreateVehicleInput>(request))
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
            var createdResult = Assert.IsType<CreatedAtRouteResult>(result);
            Assert.Equal("GetVehicleById", createdResult.RouteName);
            Assert.Equal(StatusCodes.Status201Created, createdResult.StatusCode);

            _mapperMock.Verify(m => m.Map<CreateVehicleInput>(request), Times.Once);
            _useCaseMock.Verify(u => u.Execute(input), Times.Once);
            _presenterMock.Verify(p => p.ActionResult, Times.Once);
        }

        /// <summary>
        /// Verifies that Handle returns UnprocessableEntityObjectResult when validation fails.
        /// </summary>
        /// <remarks>
        /// This test ensures that when the use case identifies a validation error, the handler returns a 422 Unprocessable Entity
        /// response with detailed error information via ProblemDetails.
        /// </remarks>
        /// <returns>A task that represents the asynchronous test operation.</returns>
        [Fact]
        public async Task HandleWithValidationErrorReturnsUnprocessableEntity()
        {
            // Arrange
            var request = new CreateVehicleRequest
            {
                ManufactureDate = DateOnly.MaxValue,
                LicensePlate = "INVALID",
                Brand = "InvalidBrand",
                Model = "InvalidModel"
            };

            var input = new CreateVehicleInput()
            {
                ManufactureDate = request.ManufactureDate,
                LicensePlate = request.LicensePlate,
                Brand = request.Brand,
                Model = request.Model
            };

            var errorMessage = "The manufacture date cannot be in the future.";

            var expectedResult = new UnprocessableEntityObjectResult(new ProblemDetails
            {
                Title = "Unprocessable Entity",
                Detail = errorMessage,
                Status = StatusCodes.Status422UnprocessableEntity
            });

            _mapperMock
                .Setup(m => m.Map<CreateVehicleInput>(request))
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
            var unprocessableResult = Assert.IsType<UnprocessableEntityObjectResult>(result);
            Assert.Equal(StatusCodes.Status422UnprocessableEntity, unprocessableResult.StatusCode);

            var problemDetails = Assert.IsType<ProblemDetails>(unprocessableResult.Value);
            Assert.Equal("Unprocessable Entity", problemDetails.Title);
            Assert.Equal(errorMessage, problemDetails.Detail);
            Assert.Equal(StatusCodes.Status422UnprocessableEntity, problemDetails.Status);

            _mapperMock.Verify(m => m.Map<CreateVehicleInput>(request), Times.Once);
            _useCaseMock.Verify(u => u.Execute(input), Times.Once);
            _presenterMock.Verify(p => p.ActionResult, Times.Once);
        }
    }
}

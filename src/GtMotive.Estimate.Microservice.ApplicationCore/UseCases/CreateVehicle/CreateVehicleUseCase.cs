using System;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Domain.Vehicles;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.CreateVehicle
{
    /// <summary>
    /// Use case for creating a new vehicle.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="CreateVehicleUseCase"/> class.
    /// </remarks>
    /// <param name="vehicleRepository">The vehicle repository.</param>
    /// <param name="unitOfWork">The unit of work for managing transactions.</param>
    /// <param name="outputPort">The output port for handling the response.</param>
    /// <param name="logger">The logger for recording execution information.</param>
    public sealed class CreateVehicleUseCase(
        IVehicleRepository vehicleRepository,
        IUnitOfWork unitOfWork,
        ICreateVehicleOutputPort outputPort,
        IAppLogger<CreateVehicleUseCase> logger) : IUseCase<CreateVehicleInput>
    {
        private readonly IVehicleRepository _vehicleRepository = vehicleRepository;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly ICreateVehicleOutputPort _outputPort = outputPort;
        private readonly IAppLogger<CreateVehicleUseCase> _logger = logger;

        /// <summary>
        /// Executes the use case to create a new vehicle.
        /// </summary>
        /// <param name="input">The input data containing vehicle information.</param>
        /// <exception cref="ArgumentNullException">Thrown when input is null.</exception>
        /// <exception cref="DomainException">Thrown when a vehicle with the same license plate already exists or when the creation fails.</exception>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        public async Task Execute(CreateVehicleInput input)
        {
            ArgumentNullException.ThrowIfNull(input);

            _logger.LogInformation("Creating vehicle with license plate: {LicensePlate}", input.LicensePlate);

            var exists = await _vehicleRepository.ExistsByLicensePlate(input.LicensePlate);
            if (exists)
            {
                _logger.LogWarning("Vehicle with license plate {LicensePlate} already exists", input.LicensePlate);

                _outputPort.UnprocessableEntityHandle("A vehicle with this license plate already exists.");

                return;
            }

            var vehicle = new Vehicle(
                Guid.NewGuid(),
                input.ManufactureDate,
                input.LicensePlate,
                input.Brand,
                input.Model);

            await _vehicleRepository.Add(vehicle);

            await _unitOfWork.CommitAsync();

            _logger.LogInformation("Vehicle created successfully with ID: {VehicleId}", vehicle.Id);

            _outputPort.StandardHandle(new CreateVehicleOutput() { VehicleId = vehicle.Id });
        }
    }
}

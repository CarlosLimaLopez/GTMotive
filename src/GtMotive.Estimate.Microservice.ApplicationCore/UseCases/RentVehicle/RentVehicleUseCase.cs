using System;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Domain.Rentals;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.RentVehicle
{
    /// <summary>
    /// Use case for renting a vehicle.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="RentVehicleUseCase"/> class.
    /// </remarks>
    /// <param name="vehicleRepository">The vehicle repository.</param>
    /// <param name="rentalRepository">The rental repository.</param>
    /// <param name="unitOfWork">The unit of work for managing transactions.</param>
    /// <param name="outputPort">The output port for handling the response.</param>
    /// <param name="logger">The logger for recording execution information.</param>
    public sealed class RentVehicleUseCase(
        IVehicleRepository vehicleRepository,
        IRentalRepository rentalRepository,
        IUnitOfWork unitOfWork,
        IRentVehicleOutputPort outputPort,
        IAppLogger<RentVehicleUseCase> logger) : IUseCase<RentVehicleInput>
    {
        private readonly IVehicleRepository _vehicleRepository = vehicleRepository;
        private readonly IRentalRepository _rentalRepository = rentalRepository;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IRentVehicleOutputPort _outputPort = outputPort;
        private readonly IAppLogger<RentVehicleUseCase> _logger = logger;

        /// <summary>
        /// Executes the use case to rent a vehicle.
        /// </summary>
        /// <param name="input">The input data containing rental information.</param>
        /// <exception cref="ArgumentNullException">Thrown when input is null.</exception>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        public async Task Execute(RentVehicleInput input)
        {
            ArgumentNullException.ThrowIfNull(input);

            _logger.LogInformation(
                "Renting vehicle {VehicleId} for customer {CustomerId}",
                input.VehicleId,
                input.CustomerId);

            var hasActiveRental = await _rentalRepository.HasActiveRental(input.CustomerId);
            if (hasActiveRental)
            {
                _logger.LogWarning("Customer {CustomerId} already has an active rental", input.CustomerId);

                _outputPort.UnprocessableEntityHandle($"Customer {input.CustomerId} already has an active rental.");

                return;
            }

            var vehicle = await _vehicleRepository.GetById(input.VehicleId);
            if (vehicle is null)
            {
                _logger.LogWarning("Vehicle {VehicleId} not found", input.VehicleId);
                _outputPort.NotFoundHandle($"Vehicle with ID {input.VehicleId} not found.");
                return;
            }

            vehicle.Rent();

            var rental = new Rental(
                Guid.NewGuid(),
                input.CustomerId,
                input.VehicleId);

            await _rentalRepository.Add(rental);
            await _vehicleRepository.Update(vehicle);
            await _unitOfWork.CommitAsync();

            _logger.LogInformation(
                "Vehicle {VehicleId} rented successfully with rental ID: {RentalId}",
                vehicle.Id,
                rental.Id);

            _outputPort.StandardHandle(
                new RentVehicleOutput()
                {
                    RentalId = rental.Id,
                    VehicleId = rental.VehicleId,
                    CustomerId = rental.CustomerId,
                    StartDate = rental.StartDate
                });
        }
    }
}

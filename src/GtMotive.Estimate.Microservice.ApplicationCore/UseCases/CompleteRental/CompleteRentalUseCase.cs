using System;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Interfaces;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.CompleteRental
{
    /// <summary>
    /// Use case for completing a rental.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="CompleteRentalUseCase"/> class.
    /// </remarks>
    /// <param name="rentalRepository">The rental repository.</param>
    /// <param name="vehicleRepository">The vehicle repository.</param>
    /// <param name="unitOfWork">The unit of work for managing transactions.</param>
    /// <param name="outputPort">The output port for handling the response.</param>
    /// <param name="logger">The logger for recording execution information.</param>
    public sealed class CompleteRentalUseCase(
        IRentalRepository rentalRepository,
        IVehicleRepository vehicleRepository,
        IUnitOfWork unitOfWork,
        ICompleteRentalOutputPort outputPort,
        IAppLogger<CompleteRentalUseCase> logger) : IUseCase<CompleteRentalInput>
    {
        private readonly IRentalRepository _rentalRepository = rentalRepository;
        private readonly IVehicleRepository _vehicleRepository = vehicleRepository;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly ICompleteRentalOutputPort _outputPort = outputPort;
        private readonly IAppLogger<CompleteRentalUseCase> _logger = logger;

        /// <summary>
        /// Executes the use case to complete a rental.
        /// </summary>
        /// <param name="input">The input data containing rental completion information.</param>
        /// <exception cref="ArgumentNullException">Thrown when input is null.</exception>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        public async Task Execute(CompleteRentalInput input)
        {
            ArgumentNullException.ThrowIfNull(input);

            _logger.LogInformation(
                "Completing rental {RentalId}",
                input.RentalId);

            var rental = await _rentalRepository.GetById(input.RentalId);
            if (rental is null)
            {
                _logger.LogWarning("Rental {RentalId} not found", input.RentalId);
                _outputPort.NotFoundHandle($"Rental with ID {input.RentalId} not found.");
                return;
            }

            if (!rental.IsActive)
            {
                _logger.LogWarning("Rental {RentalId} is already completed", input.RentalId);
                _outputPort.UnprocessableEntityHandle($"Rental {input.RentalId} is already completed.");
                return;
            }

            var vehicle = await _vehicleRepository.GetById(rental.VehicleId);
            if (vehicle is null)
            {
                _logger.LogWarning("Vehicle {VehicleId} not found for rental {RentalId}", rental.VehicleId, input.RentalId);
                _outputPort.NotFoundHandle($"Vehicle with ID {rental.VehicleId} not found.");
                return;
            }

            rental.Complete();
            vehicle.Return();

            await _rentalRepository.Update(rental);
            await _vehicleRepository.Update(vehicle);
            await _unitOfWork.CommitAsync();

            _logger.LogInformation(
                "Rental {RentalId} completed successfully. Vehicle {VehicleId} is now available.",
                rental.Id,
                vehicle.Id);

            _outputPort.StandardHandle(
                new CompleteRentalOutput()
                {
                    RentalId = rental.Id,
                    VehicleId = rental.VehicleId,
                    CustomerId = rental.CustomerId,
                    StartDate = rental.StartDate,
                    EndDate = rental.EndDate!.Value
                });
        }
    }
}

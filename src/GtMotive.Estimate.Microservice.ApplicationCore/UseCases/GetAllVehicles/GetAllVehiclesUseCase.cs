using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Interfaces;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.GetAllVehicles
{
    /// <summary>
    /// Use case for getting all vehicles.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="GetAllVehiclesUseCase"/> class.
    /// </remarks>
    /// <param name="vehicleRepository">The vehicle repository.</param>
    /// <param name="rentalRepository">The rental repository.</param>
    /// <param name="outputPort">The output port for handling the response.</param>
    /// <param name="logger">The logger for recording execution information.</param>
    public sealed class GetAllVehiclesUseCase(
        IVehicleRepository vehicleRepository,
        IRentalRepository rentalRepository,
        IGetAllVehiclesOutputPort outputPort,
        IAppLogger<GetAllVehiclesUseCase> logger) : IUseCase<GetAllVehiclesInput>
    {
        private readonly IVehicleRepository _vehicleRepository = vehicleRepository;
        private readonly IRentalRepository _rentalRepository = rentalRepository;
        private readonly IGetAllVehiclesOutputPort _outputPort = outputPort;
        private readonly IAppLogger<GetAllVehiclesUseCase> _logger = logger;

        /// <summary>
        /// Executes the use case to get all vehicles.
        /// </summary>
        /// <param name="input">The input data.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        public async Task Execute(GetAllVehiclesInput input)
        {
            _logger.LogInformation("Getting all vehicles");

            var vehicles = await _vehicleRepository.GetAll();

            var rentedVehicleIds = vehicles
                .Where(v => v.IsRented)
                .Select(v => v.Id)
                .ToArray();

            var activeRentalsMap = rentedVehicleIds.Length > 0
                ? await _rentalRepository.GetActiveRentalsByVehicleIds(rentedVehicleIds)
                : new Dictionary<System.Guid, Domain.Rentals.Rental>();

            var vehicleOutputs = vehicles.Select(vehicle =>
            {
                var currentRentalId = vehicle.IsRented && activeRentalsMap.TryGetValue(vehicle.Id, out var rental)
                    ? rental.Id
                    : (System.Guid?)null;

                return new VehicleOutput()
                {
                    Id = vehicle.Id,
                    ManufactureDate = vehicle.ManufactureDate,
                    LicensePlate = vehicle.LicensePlate,
                    Brand = vehicle.Brand,
                    Model = vehicle.Model,
                    CurrentRentalId = currentRentalId
                };
            }).ToList();

            var output = new GetAllVehiclesOutput()
            {
                Vehicles = vehicleOutputs
            };

            _logger.LogInformation("Retrieved {Count} vehicles", vehicleOutputs.Count);

            _outputPort.StandardHandle(output);
        }
    }
}

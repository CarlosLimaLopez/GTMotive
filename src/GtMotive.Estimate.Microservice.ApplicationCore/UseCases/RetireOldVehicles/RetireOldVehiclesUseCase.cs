using System;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Interfaces;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.RetireOldVehicles
{
    /// <summary>
    /// Use case for retiring old vehicles that are eligible for retirement.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="RetireOldVehiclesUseCase"/> class.
    /// </remarks>
    /// <param name="vehicleRepository">The vehicle repository.</param>
    /// <param name="unitOfWork">The unit of work for managing transactions.</param>
    /// <param name="outputPort">The output port for handling the response.</param>
    /// <param name="logger">The logger for recording execution information.</param>
    public sealed class RetireOldVehiclesUseCase(
        IVehicleRepository vehicleRepository,
        IUnitOfWork unitOfWork,
        IRetireOldVehiclesOutputPort outputPort,
        IAppLogger<RetireOldVehiclesUseCase> logger) : IUseCase<RetireOldVehiclesInput>
    {
        private readonly IVehicleRepository _vehicleRepository = vehicleRepository;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IRetireOldVehiclesOutputPort _outputPort = outputPort;
        private readonly IAppLogger<RetireOldVehiclesUseCase> _logger = logger;

        /// <summary>
        /// Executes the use case to retire all eligible old vehicles.
        /// </summary>
        /// <param name="input">The input data.</param>
        /// <exception cref="ArgumentNullException">Thrown when input is null.</exception>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        public async Task Execute(RetireOldVehiclesInput input)
        {
            ArgumentNullException.ThrowIfNull(input);

            _logger.LogInformation("Starting retirement process for old vehicles");

            var retirableVehicles = await _vehicleRepository.GetRetirableVehicles();

            if (retirableVehicles.Count == 0)
            {
                _logger.LogInformation("No vehicles eligible for retirement found");

                _outputPort.StandardHandle(new RetireOldVehiclesOutput
                {
                    RetiredVehicles = []
                });

                return;
            }

            _logger.LogInformation(
                "Found {Count} vehicles eligible for retirement",
                retirableVehicles.Count);

            var retiredVehicles = new System.Collections.Generic.List<RetiredVehicleOutput>();
            foreach (var vehicle in retirableVehicles)
            {
                vehicle.Retire();
                await _vehicleRepository.Update(vehicle);

                retiredVehicles.Add(new RetiredVehicleOutput
                {
                    VehicleId = vehicle.Id
                });

                _logger.LogInformation(
                    "Vehicle {VehicleId} with license plate {LicensePlate} retired successfully",
                    vehicle.Id,
                    vehicle.LicensePlate);
            }

            await _unitOfWork.CommitAsync();

            _logger.LogInformation(
                "Retirement process completed. {RetiredCount} out of {TotalCount} vehicles were retired",
                retiredVehicles.Count,
                retirableVehicles.Count);

            _outputPort.StandardHandle(new RetireOldVehiclesOutput
            {
                RetiredVehicles = retiredVehicles.AsReadOnly()
            });
        }
    }
}

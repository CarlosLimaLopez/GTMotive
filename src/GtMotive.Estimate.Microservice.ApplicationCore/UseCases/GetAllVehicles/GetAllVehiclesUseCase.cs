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
    /// <param name="outputPort">The output port for handling the response.</param>
    /// <param name="logger">The logger for recording execution information.</param>
    public sealed class GetAllVehiclesUseCase(
        IVehicleRepository vehicleRepository,
        IGetAllVehiclesOutputPort outputPort,
        IAppLogger<GetAllVehiclesUseCase> logger) : IUseCase<GetAllVehiclesInput>
    {
        private readonly IVehicleRepository _vehicleRepository = vehicleRepository;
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

            var vehicleOutputs = vehicles.Select(v => new VehicleOutput(
                v.Id,
                v.ManufactureDate,
                v.LicensePlate,
                v.Brand,
                v.Model)).ToList();

            var output = new GetAllVehiclesOutput(vehicleOutputs);

            _logger.LogInformation("Retrieved {Count} vehicles", vehicleOutputs.Count);

            _outputPort.StandardHandle(output);
        }
    }
}

using System.Collections.Generic;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.GetAllVehicles
{
    /// <summary>
    /// Output for GetAllVehicles use case.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="GetAllVehiclesOutput"/> class.
    /// </remarks>
    /// <param name="vehicles">The collection of vehicles.</param>
    public sealed class GetAllVehiclesOutput(IReadOnlyCollection<VehicleOutput> vehicles) : IUseCaseOutput
    {
        /// <summary>
        /// Gets the collection of vehicles.
        /// </summary>
        public IReadOnlyCollection<VehicleOutput> Vehicles { get; } = vehicles;
    }
}

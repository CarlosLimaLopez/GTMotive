using System.Collections.Generic;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.RetireOldVehicles
{
    /// <summary>
    /// Output for the retire old vehicles use case.
    /// </summary>
    public sealed record RetireOldVehiclesOutput : IUseCaseOutput
    {
        /// <summary>
        /// Gets the collection of retired vehicles.
        /// </summary>
        public IReadOnlyCollection<RetiredVehicleOutput> RetiredVehicles { get; init; } = [];
    }
}

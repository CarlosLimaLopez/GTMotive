using System;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.RetireOldVehicles
{
    /// <summary>
    /// Represents a retired vehicle in the output.
    /// </summary>
    public sealed record RetiredVehicleOutput
    {
        /// <summary>
        /// Gets the vehicle identifier.
        /// </summary>
        public Guid VehicleId { get; init; }
    }
}

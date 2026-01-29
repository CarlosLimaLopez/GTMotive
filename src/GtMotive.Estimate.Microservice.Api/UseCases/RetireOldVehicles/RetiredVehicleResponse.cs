using System;
using System.ComponentModel.DataAnnotations;

namespace GtMotive.Estimate.Microservice.Api.UseCases.RetireOldVehicles
{
    /// <summary>
    /// Response model for a retired vehicle.
    /// </summary>
    public sealed record RetiredVehicleResponse
    {
        /// <summary>
        /// Gets the vehicle identifier.
        /// </summary>
        [Required]
        public Guid VehicleId { get; init; }
    }
}

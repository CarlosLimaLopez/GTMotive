using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GtMotive.Estimate.Microservice.Api.UseCases.RetireOldVehicles
{
    /// <summary>
    /// Response model for RetireOldVehicles.
    /// </summary>
    public sealed record RetireOldVehiclesResponse
    {
        /// <summary>
        /// Gets the collection of retired vehicles.
        /// </summary>
        [Required]
        public IReadOnlyCollection<RetiredVehicleResponse> RetiredVehicles { get; init; } = [];
    }
}

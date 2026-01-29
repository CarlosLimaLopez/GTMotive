using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GtMotive.Estimate.Microservice.Api.UseCases.GetAllVehicles
{
    /// <summary>
    /// Response model for GetAllVehicles.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="GetAllVehiclesResponse"/> class.
    /// </remarks>
    public sealed record GetAllVehiclesResponse
    {
        /// <summary>
        /// Gets the collection of vehicles.
        /// </summary>
        [Required]
        public IReadOnlyCollection<VehicleResponse> Vehicles { get; init; } = [];
    }
}

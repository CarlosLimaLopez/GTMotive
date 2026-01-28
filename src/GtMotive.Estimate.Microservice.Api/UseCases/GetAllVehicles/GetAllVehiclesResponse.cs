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
    /// <param name="vehicles">The collection of vehicles.</param>
    public sealed class GetAllVehiclesResponse(IReadOnlyCollection<VehicleResponse> vehicles)
    {
        /// <summary>
        /// Gets the collection of vehicles.
        /// </summary>
        [Required]
        public IReadOnlyCollection<VehicleResponse> Vehicles { get; } = vehicles;
    }
}

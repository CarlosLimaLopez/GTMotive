using System;
using System.ComponentModel.DataAnnotations;

namespace GtMotive.Estimate.Microservice.Api.UseCases.CreateVehicle
{
    /// <summary>
    /// Response model for CreateVehicle.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="CreateVehicleResponse"/> class.
    /// </remarks>
    public sealed record CreateVehicleResponse
    {
        /// <summary>
        /// Gets the created vehicle identifier.
        /// </summary>
        [Required]
        public Guid VehicleId { get; init; }
    }
}

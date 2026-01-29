using System;
using System.ComponentModel.DataAnnotations;

namespace GtMotive.Estimate.Microservice.Api.UseCases.RentVehicle
{
    /// <summary>
    /// Response model for RentVehicle.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="RentVehicleResponse"/> class.
    /// </remarks>
    public sealed record RentVehicleResponse
    {
        /// <summary>
        /// Gets the rental identifier.
        /// </summary>
        [Required]
        public Guid RentalId { get; init; }

        /// <summary>
        /// Gets the vehicle identifier.
        /// </summary>
        [Required]
        public Guid VehicleId { get; init; }

        /// <summary>
        /// Gets the customer identifier.
        /// </summary>
        [Required]
        public string CustomerId { get; init; } = string.Empty;

        /// <summary>
        /// Gets the rental start date.
        /// </summary>
        [Required]
        public DateOnly StartDate { get; init; }
    }
}

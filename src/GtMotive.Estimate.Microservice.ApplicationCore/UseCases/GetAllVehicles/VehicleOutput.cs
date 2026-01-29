using System;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.GetAllVehicles
{
    /// <summary>
    /// Represents a vehicle in the output.
    /// </summary>
    public sealed record VehicleOutput
    {
        /// <summary>
        /// Gets the vehicle identifier.
        /// </summary>
        public Guid Id { get; init; }

        /// <summary>
        /// Gets the manufacture date.
        /// </summary>
        public DateOnly ManufactureDate { get; init; }

        /// <summary>
        /// Gets the license plate.
        /// </summary>
        public string LicensePlate { get; init; } = string.Empty;

        /// <summary>
        /// Gets the brand.
        /// </summary>
        public string Brand { get; init; } = string.Empty;

        /// <summary>
        /// Gets the model.
        /// </summary>
        public string Model { get; init; } = string.Empty;

        /// <summary>
        /// Gets the active rental identifier if the vehicle is rented; otherwise, null.
        /// </summary>
        public Guid? CurrentRentalId { get; init; }
    }
}

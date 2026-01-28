using System;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.GetAllVehicles
{
    /// <summary>
    /// Represents a vehicle in the output.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="VehicleOutput"/> class.
    /// </remarks>
    /// <param name="id">The vehicle identifier.</param>
    /// <param name="manufactureDate">The manufacture date.</param>
    /// <param name="licensePlate">The license plate.</param>
    /// <param name="brand">The brand.</param>
    /// <param name="model">The model.</param>
    public sealed class VehicleOutput(Guid id, DateOnly manufactureDate, string licensePlate, string brand, string model)
    {
        /// <summary>
        /// Gets the vehicle identifier.
        /// </summary>
        public Guid Id { get; } = id;

        /// <summary>
        /// Gets the manufacture date.
        /// </summary>
        public DateOnly ManufactureDate { get; } = manufactureDate;

        /// <summary>
        /// Gets the license plate.
        /// </summary>
        public string LicensePlate { get; } = licensePlate;

        /// <summary>
        /// Gets the brand.
        /// </summary>
        public string Brand { get; } = brand;

        /// <summary>
        /// Gets the model.
        /// </summary>
        public string Model { get; } = model;
    }
}

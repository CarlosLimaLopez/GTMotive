using System;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.CreateVehicle
{
    /// <summary>
    /// Input data for creating a vehicle.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="CreateVehicleInput"/> class.
    /// </remarks>
    /// <param name="manufactureDate">The manufacturing date of the vehicle.</param>
    /// <param name="licensePlate">The license plate number.</param>
    /// <param name="brand">The brand of the vehicle.</param>
    /// <param name="model">The model of the vehicle.</param>
    public sealed class CreateVehicleInput(
        DateOnly manufactureDate,
        string licensePlate,
        string brand,
        string model) : IUseCaseInput
    {
        /// <summary>
        /// Gets the manufacturing date of the vehicle.
        /// </summary>
        public DateOnly ManufactureDate { get; } = manufactureDate;

        /// <summary>
        /// Gets the license plate number.
        /// </summary>
        public string LicensePlate { get; } = licensePlate;

        /// <summary>
        /// Gets the brand of the vehicle.
        /// </summary>
        public string Brand { get; } = brand;

        /// <summary>
        /// Gets the model of the vehicle.
        /// </summary>
        public string Model { get; } = model;
    }
}

using System;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.CreateVehicle
{
    /// <summary>
    /// Input data for creating a vehicle.
    /// </summary>
    public sealed record CreateVehicleInput : IUseCaseInput
    {
        /// <summary>
        /// Gets the manufacturing date of the vehicle.
        /// </summary>
        public DateOnly ManufactureDate { get; init; }

        /// <summary>
        /// Gets the license plate number.
        /// </summary>
        public string LicensePlate { get; init; } = string.Empty;

        /// <summary>
        /// Gets the brand of the vehicle.
        /// </summary>
        public string Brand { get; init; } = string.Empty;

        /// <summary>
        /// Gets the model of the vehicle.
        /// </summary>
        public string Model { get; init; } = string.Empty;
    }
}

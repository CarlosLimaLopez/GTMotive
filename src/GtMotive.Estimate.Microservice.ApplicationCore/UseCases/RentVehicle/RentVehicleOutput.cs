using System;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.RentVehicle
{
    /// <summary>
    /// Output data for rent vehicle use case.
    /// </summary>
    public sealed record RentVehicleOutput : IUseCaseOutput
    {
        /// <summary>
        /// Gets the rental identifier.
        /// </summary>
        public Guid RentalId { get; init; }

        /// <summary>
        /// Gets the vehicle identifier.
        /// </summary>
        public Guid VehicleId { get; init; }

        /// <summary>
        /// Gets the customer identifier.
        /// </summary>
        public string CustomerId { get; init; } = string.Empty;

        /// <summary>
        /// Gets the rental start date.
        /// </summary>
        public DateOnly StartDate { get; init; }
    }
}

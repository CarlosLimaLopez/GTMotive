using System;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.RentVehicle
{
    /// <summary>
    /// Input data for renting a vehicle.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="RentVehicleInput"/> class.
    /// </remarks>
    /// <param name="vehicleId">The vehicle identifier.</param>
    /// <param name="customerId">The customer identifier.</param>
    /// <param name="startDate">The rental start date.</param>
    public sealed class RentVehicleInput(Guid vehicleId, string customerId, DateOnly startDate) : IUseCaseInput
    {
        /// <summary>
        /// Gets the vehicle identifier.
        /// </summary>
        public Guid VehicleId { get; } = vehicleId;

        /// <summary>
        /// Gets the customer identifier.
        /// </summary>
        public string CustomerId { get; } = customerId;

        /// <summary>
        /// Gets the rental start date.
        /// </summary>
        public DateOnly StartDate { get; } = startDate;
    }
}

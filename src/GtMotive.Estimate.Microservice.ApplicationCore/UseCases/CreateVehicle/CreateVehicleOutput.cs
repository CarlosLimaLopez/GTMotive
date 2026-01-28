using System;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.CreateVehicle
{
    /// <summary>
    /// Output data for the create vehicle use case.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="CreateVehicleOutput"/> class.
    /// </remarks>
    /// <param name="vehicleId">The unique identifier of the created vehicle.</param>
    public sealed class CreateVehicleOutput(Guid vehicleId) : IUseCaseOutput
    {
        /// <summary>
        /// Gets the unique identifier of the created vehicle.
        /// </summary>
        public Guid VehicleId { get; } = vehicleId;
    }
}

using System;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.CreateVehicle
{
    /// <summary>
    /// Output data for the create vehicle use case.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="CreateVehicleOutput"/> class.
    /// </remarks>
    public sealed class CreateVehicleOutput : IUseCaseOutput
    {
        /// <summary>
        /// Gets the unique identifier of the created vehicle.
        /// </summary>
        public Guid VehicleId { get; init; }
    }
}

#nullable enable

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Vehicles;

namespace GtMotive.Estimate.Microservice.Domain.Interfaces
{
    /// <summary>
    /// Repository interface for Vehicle entity operations.
    /// </summary>
    public interface IVehicleRepository
    {
        /// <summary>
        /// Adds a new vehicle to the repository.
        /// </summary>
        /// <param name="vehicle">The vehicle to add.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        Task Add(Vehicle vehicle);

        /// <summary>
        /// Checks if a vehicle with the specified license plate already exists.
        /// </summary>
        /// <param name="licensePlate">The license plate to check.</param>
        /// <returns>True if the license plate exists; otherwise, false.</returns>
        Task<bool> ExistsByLicensePlate(string licensePlate);

        /// <summary>
        /// Gets all vehicles from the repository.
        /// </summary>
        /// <returns>A collection of all vehicles.</returns>
        Task<IReadOnlyCollection<Vehicle>> GetAll();

        /// <summary>
        /// Gets a vehicle by its identifier.
        /// </summary>
        /// <param name="vehicleId">The vehicle identifier.</param>
        /// <returns>The vehicle if found; otherwise, null.</returns>
        Task<Vehicle?> GetById(Guid vehicleId);

        /// <summary>
        /// Gets all vehicles that can be retired.
        /// A vehicle is retirable if it is older than 5 years, not retired, and not currently rented.
        /// </summary>
        /// <returns>A collection of vehicles that meet the retirement criteria.</returns>
        Task<IReadOnlyCollection<Vehicle>> GetRetirableVehicles();

        /// <summary>
        /// Updates an existing vehicle in the repository.
        /// </summary>
        /// <param name="vehicle">The vehicle to update.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        Task Update(Vehicle vehicle);
    }
}

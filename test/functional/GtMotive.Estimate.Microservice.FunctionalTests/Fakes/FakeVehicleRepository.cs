using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Domain.Vehicles;

namespace GtMotive.Estimate.Microservice.FunctionalTests.Fakes
{
    /// <summary>
    /// In-memory fake implementation of IVehicleRepository for functional testing.
    /// </summary>
    internal sealed class FakeVehicleRepository : IVehicleRepository
    {
        private readonly ConcurrentDictionary<Guid, Vehicle> _vehicles = new();

        /// <inheritdoc/>
        public Task Add(Vehicle vehicle)
        {
            ArgumentNullException.ThrowIfNull(vehicle);

            return !_vehicles.TryAdd(vehicle.Id, vehicle)
                ? throw new InvalidOperationException($"Vehicle with ID {vehicle.Id} already exists.")
                : Task.CompletedTask;
        }

        /// <inheritdoc/>
        public Task<bool> ExistsByLicensePlate(string licensePlate)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(licensePlate);

            var exists = _vehicles.Values.Any(v => string.Equals(v.LicensePlate, licensePlate, StringComparison.OrdinalIgnoreCase));

            return Task.FromResult(exists);
        }

        /// <inheritdoc/>
        public Task<IReadOnlyCollection<Vehicle>> GetAll()
        {
            var vehicles = _vehicles.Values.ToList();
            return Task.FromResult((IReadOnlyCollection<Vehicle>)vehicles.AsReadOnly());
        }

        /// <summary>
        /// Clears all vehicles from the repository.
        /// </summary>
        public void Clear()
        {
            _vehicles.Clear();
        }

        public Task<Vehicle> GetById(Guid vehicleId)
        {
            throw new NotImplementedException();
        }

        public Task Update(Vehicle vehicle)
        {
            throw new NotImplementedException();
        }

        public Task<IReadOnlyCollection<Vehicle>> GetRetirableVehicles()
        {
            throw new NotImplementedException();
        }
    }
}

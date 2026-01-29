#nullable enable

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Domain.Rentals;

namespace GtMotive.Estimate.Microservice.FunctionalTests.Fakes
{
    /// <summary>
    /// In-memory fake implementation of IRentalRepository for functional testing.
    /// </summary>
    internal sealed class FakeRentalRepository : IRentalRepository
    {
        private readonly ConcurrentDictionary<Guid, Rental> _rentals = new();

        /// <inheritdoc/>
        public Task Add(Rental rental)
        {
            ArgumentNullException.ThrowIfNull(rental);

            return !_rentals.TryAdd(rental.Id, rental)
                ? throw new InvalidOperationException($"Rental with ID {rental.Id} already exists.")
                : Task.CompletedTask;
        }

        /// <inheritdoc/>
        public Task<Rental?> GetById(Guid rentalId)
        {
            _rentals.TryGetValue(rentalId, out var rental);
            return Task.FromResult(rental);
        }

        /// <inheritdoc/>
        public Task<bool> HasActiveRental(string customerId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(customerId);

            var hasActive = _rentals.Values.Any(r =>
                string.Equals(r.CustomerId, customerId, StringComparison.OrdinalIgnoreCase) &&
                r.EndDate == null);

            return Task.FromResult(hasActive);
        }

        /// <inheritdoc/>
        public Task<IReadOnlyDictionary<Guid, Rental>> GetActiveRentalsByVehicleIds(Guid[] vehicleIds)
        {
            ArgumentNullException.ThrowIfNull(vehicleIds);

            if (vehicleIds.Length == 0)
            {
                return Task.FromResult((IReadOnlyDictionary<Guid, Rental>)new Dictionary<Guid, Rental>());
            }

            var activeRentals = _rentals.Values
                .Where(r => vehicleIds.Contains(r.VehicleId) && r.EndDate == null)
                .ToDictionary(r => r.VehicleId, r => r);

            return Task.FromResult((IReadOnlyDictionary<Guid, Rental>)activeRentals);
        }

        /// <inheritdoc/>
        public Task Update(Rental rental)
        {
            ArgumentNullException.ThrowIfNull(rental);

            if (!_rentals.ContainsKey(rental.Id))
            {
                throw new InvalidOperationException($"Rental with ID {rental.Id} does not exist.");
            }

            _rentals[rental.Id] = rental;
            return Task.CompletedTask;
        }

        /// <summary>
        /// Clears all rentals from the repository.
        /// </summary>
        public void Clear()
        {
            _rentals.Clear();
        }
    }
}

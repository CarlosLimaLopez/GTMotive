using System;

namespace GtMotive.Estimate.Microservice.Domain.Rentals
{
    /// <summary>
    /// Represents a vehicle rental transaction.
    /// </summary>
    public class Rental
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Rental"/> class.
        /// </summary>
        /// <param name="id">The rental identifier.</param>
        /// <param name="customerId">The customer identifier.</param>
        /// <param name="vehicleId">The vehicle identifier.</param>
        /// <exception cref="ArgumentException">Thrown if any parameter is invalid.</exception>
        public Rental(Guid id, string customerId, Guid vehicleId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(customerId);

            Id = id != Guid.Empty ? id : throw new ArgumentException("Rental ID cannot be empty", nameof(id));
            VehicleId = vehicleId != Guid.Empty ? vehicleId : throw new ArgumentException("Vehicle ID cannot be empty", nameof(vehicleId));
            CustomerId = customerId;
            StartDate = DateOnly.FromDateTime(DateTime.UtcNow);
        }

        /// <summary>
        /// Gets the rental identifier.
        /// </summary>
        public Guid Id { get; init; }

        /// <summary>
        /// Gets the customer identifier.
        /// </summary>
        public string CustomerId { get; init; }

        /// <summary>
        /// Gets the vehicle identifier.
        /// </summary>
        public Guid VehicleId { get; init; }

        /// <summary>
        /// Gets the rental start date.
        /// </summary>
        public DateOnly StartDate { get; init; }

        /// <summary>
        /// Gets the rental end date.
        /// </summary>
        public DateOnly? EndDate { get; private set; }

        /// <summary>
        /// Gets a value indicating whether the rental is active.
        /// </summary>
        public bool IsActive => EndDate is null;

        /// <summary>
        /// Completes the rental by setting the end date to the current date and marking it as inactive.
        /// </summary>
        /// <exception cref="DomainException">Thrown if the rental is already completed.</exception>
        public void Complete()
        {
            if (!IsActive)
            {
                throw new DomainException("Rental is already completed");
            }

            EndDate = DateOnly.FromDateTime(DateTime.UtcNow);
        }
    }
}

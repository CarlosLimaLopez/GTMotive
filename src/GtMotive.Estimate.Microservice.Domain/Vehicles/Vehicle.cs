using System;

namespace GtMotive.Estimate.Microservice.Domain.Vehicles
{
    /// <summary>
    /// Represents a vehicle in the rental fleet.
    /// </summary>
    public class Vehicle
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Vehicle"/> class. Validates that the vehicle is no older than 5 years.
        /// </summary>
        /// <param name="id">The unique identifier for the vehicle.</param>
        /// <param name="manufactureDate">The manufacturing date of the vehicle.</param>
        /// <param name="licensePlate">The license plate number.</param>
        /// <param name="brand">The brand of the vehicle.</param>
        /// <param name="model">The model of the vehicle.</param>
        /// <exception cref="ArgumentException">Thrown if any parameter is invalid.</exception>
        /// <exception cref="DomainException">Thrown if business rules are violated.</exception>
        public Vehicle(Guid id, DateOnly manufactureDate, string licensePlate, string brand, string model)
        {
            ValidateManufactureDate(manufactureDate);

            ArgumentException.ThrowIfNullOrWhiteSpace(licensePlate);
            ArgumentException.ThrowIfNullOrWhiteSpace(brand);
            ArgumentException.ThrowIfNullOrWhiteSpace(model);

            Id = id != Guid.Empty ? id : throw new ArgumentException("Vehicle ID cannot be empty", nameof(id));
            ManufactureDate = manufactureDate;
            LicensePlate = licensePlate;
            Brand = brand;
            Model = model;
            IsRented = false;
            IsRetired = false;
        }

        /// <summary>
        /// Gets the unique identifier for the vehicle.
        /// </summary>
        public Guid Id { get; init; }

        /// <summary>
        /// Gets the date when the vehicle was manufactured.
        /// </summary>
        public DateOnly ManufactureDate { get; init; }

        /// <summary>
        /// Gets the license plate number of the vehicle.
        /// </summary>
        public string LicensePlate { get; init; }

        /// <summary>
        /// Gets the brand of the vehicle.
        /// </summary>
        public string Brand { get; init; }

        /// <summary>
        /// Gets the model of the vehicle.
        /// </summary>
        public string Model { get; init; }

        /// <summary>
        /// Gets a value indicating whether the vehicle is currently rented.
        /// </summary>
        public bool IsRented { get; private set; }

        /// <summary>
        /// Gets a value indicating whether the vehicle has been retired from the fleet.
        /// </summary>
        public bool IsRetired { get; private set; }

        /// <summary>
        /// Marks the vehicle as rented.
        /// </summary>
        /// <exception cref="DomainException">Thrown if the vehicle is already rented.</exception>
        public void Rent()
        {
            if (IsRented)
            {
                throw new DomainException("Vehicle is already rented");
            }

            IsRented = true;
        }

        /// <summary>
        /// Marks the vehicle as returned (available).
        /// </summary>
        /// <exception cref="DomainException">Thrown if the vehicle is not rented.</exception>
        public void Return()
        {
            if (!IsRented)
            {
                throw new DomainException("Vehicle is not currently rented");
            }

            IsRented = false;
        }

        /// <summary>
        /// Retires the vehicle from the fleet.
        /// A vehicle can only be retired if it is older than 5 years and is not currently rented.
        /// </summary>
        /// <exception cref="DomainException">Thrown if the vehicle cannot be retired.</exception>
        public void Retire()
        {
            if (IsRetired)
            {
                throw new DomainException("Vehicle is already retired");
            }

            if (IsRented)
            {
                throw new DomainException("Cannot retire a vehicle that is currently rented");
            }

            var fiveYearsAgo = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-5));
            if (ManufactureDate >= fiveYearsAgo)
            {
                throw new DomainException("Vehicle is not old enough to be retired (must be older than 5 years)");
            }

            IsRetired = true;
        }

        /// <summary>
        /// Validates that the vehicle is no older than 5 years at the moment of creation.
        /// </summary>
        /// <param name="manufactureDate">The manufacturing date of the vehicle.</param>
        /// <exception cref="DomainException">
        /// Thrown if the vehicle is older than 5 years.
        /// </exception>
        private static void ValidateManufactureDate(DateOnly manufactureDate)
        {
            var fiveYearsAgo = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-5));

            if (manufactureDate < fiveYearsAgo)
            {
                throw new DomainException(
                    "Vehicles older than 5 years cannot be created");
            }
        }
    }
}

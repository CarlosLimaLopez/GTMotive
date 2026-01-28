#nullable enable

using System;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Rentals;

namespace GtMotive.Estimate.Microservice.Domain.Interfaces
{
    /// <summary>
    /// Repository interface for Rental entity operations.
    /// </summary>
    public interface IRentalRepository
    {
        /// <summary>
        /// Adds a new rental to the repository.
        /// </summary>
        /// <param name="rental">The rental to add.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        Task Add(Rental rental);

        /// <summary>
        /// Gets a rental by its identifier.
        /// </summary>
        /// <param name="rentalId">The rental identifier.</param>
        /// <returns>The rental if found; otherwise, null.</returns>
        Task<Rental?> GetById(Guid rentalId);

        /// <summary>
        /// Checks if a customer has an active rental.
        /// </summary>
        /// <param name="customerId">The customer identifier.</param>
        /// <returns>True if the customer has an active rental; otherwise, false.</returns>
        Task<bool> HasActiveRental(string customerId);
    }
}

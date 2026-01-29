using System;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.CompleteRental
{
    /// <summary>
    /// Input data for completing a rental.
    /// </summary>
    public sealed record CompleteRentalInput : IUseCaseInput
    {
        /// <summary>
        /// Gets the rental identifier.
        /// </summary>
        public Guid RentalId { get; init; }
    }
}

using System;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.UseCases.CompleteRental
{
    /// <summary>
    /// Request for completing a rental.
    /// </summary>
    public sealed record CompleteRentalRequest : IRequest<IActionResult>
    {
        /// <summary>
        /// Gets the rental identifier.
        /// </summary>
        public Guid RentalId { get; init; }
    }
}

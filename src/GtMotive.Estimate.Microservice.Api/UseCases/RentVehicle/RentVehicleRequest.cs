using System;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.UseCases.RentVehicle
{
    /// <summary>
    /// Request for renting a vehicle.
    /// </summary>
    public sealed record RentVehicleRequest : IRequest<IActionResult>
    {
        /// <summary>
        /// Gets the vehicle identifier.
        /// </summary>
        public Guid VehicleId { get; init; }

        /// <summary>
        /// Gets the customer identifier.
        /// </summary>
        public string CustomerId { get; init; } = string.Empty;

        /// <summary>
        /// Gets the rental start date.
        /// </summary>
        public DateOnly StartDate { get; init; }
    }
}

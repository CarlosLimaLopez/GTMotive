using System;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.UseCases.CreateVehicle
{
    /// <summary>
    /// Request for creating a new vehicle.
    /// </summary>
    public sealed record CreateVehicleRequest : IRequest<IActionResult>
    {
        /// <summary>
        /// Gets the manufacturing date of the vehicle.
        /// </summary>
        public DateOnly ManufactureDate { get; init; }

        /// <summary>
        /// Gets the license plate number.
        /// </summary>
        public string LicensePlate { get; init; } = string.Empty;

        /// <summary>
        /// Gets the brand of the vehicle.
        /// </summary>
        public string Brand { get; init; } = string.Empty;

        /// <summary>
        /// Gets the model of the vehicle.
        /// </summary>
        public string Model { get; init; } = string.Empty;
    }
}

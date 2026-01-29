using System;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Api.UseCases.CompleteRental;
using GtMotive.Estimate.Microservice.Api.UseCases.RentVehicle;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Host.Controllers
{
    /// <summary>
    /// Controller for managing rental operations.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="RentalsController"/> class.
    /// </remarks>
    /// <param name="mediator">The mediator instance.</param>
    [ApiController]
    [Route("api/[controller]")]
    public sealed class RentalsController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;

        /// <summary>
        /// Creates a new rental for a vehicle.
        /// </summary>
        /// <param name="request">The rental creation request data.</param>
        /// <returns>The created rental information.</returns>
        [HttpPost]
        public async Task<IActionResult> CreateRental([FromBody] RentVehicleRequest request)
        {
            return await _mediator.Send(request);
        }

        /// <summary>
        /// Completes an existing rental.
        /// </summary>
        /// <param name="rentalId">The rental identifier.</param>
        /// <returns>The completed rental information.</returns>
        [HttpPut("{rentalId}/complete")]
        public async Task<IActionResult> CompleteRental([FromRoute] Guid rentalId)
        {
            return await _mediator.Send(
                new CompleteRentalRequest()
                {
                    RentalId = rentalId
                });
        }
    }
}

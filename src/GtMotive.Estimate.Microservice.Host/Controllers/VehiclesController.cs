using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Api.UseCases.CreateVehicle;
using GtMotive.Estimate.Microservice.Api.UseCases.GetAllVehicles;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Host.Controllers
{
    /// <summary>
    /// Controller for managing vehicle operations.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="VehiclesController"/> class.
    /// </remarks>
    /// <param name="mediator">The mediator instance.</param>
    [ApiController]
    [Route("api/[controller]")]
    public sealed class VehiclesController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;

        /// <summary>
        /// Creates a new vehicle.
        /// </summary>
        /// <param name="request">The vehicle creation request data.</param>
        /// <returns>The created vehicle information.</returns>
        [HttpPost]
        public async Task<IActionResult> CreateVehicle([FromBody] CreateVehicleRequest request)
        {
            return await _mediator.Send(request);
        }

        /// <summary>
        /// Gets all vehicles.
        /// </summary>
        /// <returns>A collection of all vehicles.</returns>
        [HttpGet]
        public async Task<IActionResult> GetAllVehicles()
        {
            return await _mediator.Send(new GetAllVehiclesRequest());
        }
    }
}

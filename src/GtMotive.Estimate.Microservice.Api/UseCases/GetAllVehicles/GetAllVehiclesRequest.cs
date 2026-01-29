using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.UseCases.GetAllVehicles
{
    /// <summary>
    /// Request to get all vehicles.
    /// </summary>
    public sealed record GetAllVehiclesRequest : IRequest<IActionResult>
    {
    }
}

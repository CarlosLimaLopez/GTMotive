using MediatR;

namespace GtMotive.Estimate.Microservice.Api.UseCases.RetireOldVehicles
{
    /// <summary>
    /// Request to retire old vehicles.
    /// </summary>
    public sealed record RetireOldVehiclesRequest : IRequest;
}

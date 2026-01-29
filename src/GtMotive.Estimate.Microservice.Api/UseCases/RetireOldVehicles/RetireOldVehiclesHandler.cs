using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.RetireOldVehicles;
using MediatR;

namespace GtMotive.Estimate.Microservice.Api.UseCases.RetireOldVehicles
{
    /// <summary>
    /// Handles the RetireOldVehicles request using MediatR.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="RetireOldVehiclesHandler"/> class.
    /// </remarks>
    /// <param name="useCase">The retire old vehicles use case.</param>
    public sealed class RetireOldVehiclesHandler(
        IUseCase<RetireOldVehiclesInput> useCase) : IRequestHandler<RetireOldVehiclesRequest>
    {
        private readonly IUseCase<RetireOldVehiclesInput> _useCase = useCase;

        /// <summary>
        /// Handles the retire old vehicles request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task Handle(RetireOldVehiclesRequest request, CancellationToken cancellationToken)
        {
            var input = new RetireOldVehiclesInput();

            await _useCase.Execute(input);
        }
    }
}

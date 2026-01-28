using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.RentVehicle;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.UseCases.RentVehicle
{
    /// <summary>
    /// Handles the RentVehicle request using MediatR.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="RentVehicleHandler"/> class.
    /// </remarks>
    /// <param name="useCase">The rent vehicle use case.</param>
    /// <param name="outputPort">The output port presenter.</param>
    /// <param name="mapper">The AutoMapper instance.</param>
    public sealed class RentVehicleHandler(
        IUseCase<RentVehicleInput> useCase,
        IRentVehicleOutputPort outputPort,
        IMapper mapper) : IRequestHandler<RentVehicleRequest, IActionResult>
    {
        private readonly IUseCase<RentVehicleInput> _useCase = useCase;
        private readonly IRentVehicleOutputPort _outputPort = outputPort;
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// Handles the rent vehicle request.
        /// </summary>
        /// <param name="request">The request containing rental data.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>An action result with the rental information.</returns>
        public async Task<IActionResult> Handle(RentVehicleRequest request, CancellationToken cancellationToken)
        {
            var input = _mapper.Map<RentVehicleInput>(request);

            await _useCase.Execute(input);

            return ((IWebApiPresenter)_outputPort).ActionResult;
        }
    }
}

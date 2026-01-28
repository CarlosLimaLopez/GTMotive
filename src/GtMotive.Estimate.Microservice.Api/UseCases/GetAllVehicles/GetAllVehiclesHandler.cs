using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.GetAllVehicles;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.UseCases.GetAllVehicles
{
    /// <summary>
    /// Handles the GetAllVehicles request using MediatR.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="GetAllVehiclesHandler"/> class.
    /// </remarks>
    /// <param name="useCase">The get all vehicles use case.</param>
    /// <param name="outputPort">The output port presenter.</param>
    /// <param name="mapper">The AutoMapper instance.</param>
    public sealed class GetAllVehiclesHandler(
        IUseCase<GetAllVehiclesInput> useCase,
        IGetAllVehiclesOutputPort outputPort,
        IMapper mapper) : IRequestHandler<GetAllVehiclesRequest, IActionResult>
    {
        private readonly IUseCase<GetAllVehiclesInput> _useCase = useCase;
        private readonly IGetAllVehiclesOutputPort _outputPort = outputPort;
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// Handles the get all vehicles request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>An action result with the vehicles information.</returns>
        public async Task<IActionResult> Handle(GetAllVehiclesRequest request, CancellationToken cancellationToken)
        {
            var input = _mapper.Map<GetAllVehiclesInput>(request);

            await _useCase.Execute(input);

            return ((IWebApiPresenter)_outputPort).ActionResult;
        }
    }
}

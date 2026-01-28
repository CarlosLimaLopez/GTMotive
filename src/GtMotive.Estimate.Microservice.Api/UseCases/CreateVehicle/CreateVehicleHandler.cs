using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.CreateVehicle;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.UseCases.CreateVehicle
{
    /// <summary>
    /// Handles the CreateVehicle request using MediatR.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="CreateVehicleHandler"/> class.
    /// </remarks>
    /// <param name="useCase">The create vehicle use case.</param>
    /// <param name="outputPort">The output port presenter.</param>
    /// <param name="mapper">The AutoMapper instance.</param>
    public sealed class CreateVehicleHandler(
        IUseCase<CreateVehicleInput> useCase,
        ICreateVehicleOutputPort outputPort,
        IMapper mapper) : IRequestHandler<CreateVehicleRequest, IActionResult>
    {
        private readonly IUseCase<CreateVehicleInput> _useCase = useCase;
        private readonly ICreateVehicleOutputPort _outputPort = outputPort;
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// Handles the create vehicle request.
        /// </summary>
        /// <param name="request">The request containing vehicle data.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>An action result with the created vehicle information.</returns>
        public async Task<IActionResult> Handle(CreateVehicleRequest request, CancellationToken cancellationToken)
        {
            var input = _mapper.Map<CreateVehicleInput>(request);

            await _useCase.Execute(input);

            return ((IWebApiPresenter)_outputPort).ActionResult;
        }
    }
}

using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.CompleteRental;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.UseCases.CompleteRental
{
    /// <summary>
    /// Handles the CompleteRental request using MediatR.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="CompleteRentalHandler"/> class.
    /// </remarks>
    /// <param name="useCase">The complete rental use case.</param>
    /// <param name="outputPort">The output port presenter.</param>
    /// <param name="mapper">The AutoMapper instance.</param>
    public sealed class CompleteRentalHandler(
        IUseCase<CompleteRentalInput> useCase,
        ICompleteRentalOutputPort outputPort,
        IMapper mapper) : IRequestHandler<CompleteRentalRequest, IActionResult>
    {
        private readonly IUseCase<CompleteRentalInput> _useCase = useCase;
        private readonly ICompleteRentalOutputPort _outputPort = outputPort;
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// Handles the complete rental request.
        /// </summary>
        /// <param name="request">The request containing rental completion data.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>An action result with the rental completion information.</returns>
        public async Task<IActionResult> Handle(CompleteRentalRequest request, CancellationToken cancellationToken)
        {
            var input = _mapper.Map<CompleteRentalInput>(request);

            await _useCase.Execute(input);

            return ((IWebApiPresenter)_outputPort).ActionResult;
        }
    }
}

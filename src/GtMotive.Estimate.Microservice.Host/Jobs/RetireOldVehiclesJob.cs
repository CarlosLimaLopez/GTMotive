using System;
using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Api.UseCases.RetireOldVehicles;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using MediatR;

namespace GtMotive.Estimate.Microservice.Host.Jobs
{
    /// <summary>
    /// Background job that retires old vehicles daily.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="RetireOldVehiclesJob"/> class.
    /// </remarks>
    /// <param name="mediator">The mediator instance.</param>
    /// <param name="logger">The logger instance.</param>
    internal sealed class RetireOldVehiclesJob(IMediator mediator, IAppLogger<RetireOldVehiclesJob> logger)
    {
        private readonly IMediator _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        private readonly IAppLogger<RetireOldVehiclesJob> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        /// <summary>
        /// Executes the job to retire old vehicles.
        /// </summary>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        public async Task ExecuteAsync()
        {
            _logger.LogInformation("Starting daily job to retire old vehicles at {ExecutionTime}", DateTime.UtcNow);

            try
            {
                var request = new RetireOldVehiclesRequest();

                await _mediator.Send(request, CancellationToken.None);

                _logger.LogInformation("Daily job to retire old vehicles completed successfully at {CompletionTime}", DateTime.UtcNow);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while executing daily job to retire old vehicles");
                throw;
            }
        }
    }
}

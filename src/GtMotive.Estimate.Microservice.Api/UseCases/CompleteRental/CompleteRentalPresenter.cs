using System;
using AutoMapper;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.CompleteRental;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.UseCases.CompleteRental
{
    /// <summary>
    /// Presenter for the complete rental use case.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="CompleteRentalPresenter"/> class.
    /// </remarks>
    /// <param name="mapper">The AutoMapper instance.</param>
    public sealed class CompleteRentalPresenter(IMapper mapper) : ICompleteRentalOutputPort, IWebApiPresenter
    {
        private readonly IMapper _mapper = mapper;

        public IActionResult ActionResult { get; private set; }

        /// <summary>
        /// Handles successful rental completion.
        /// </summary>
        /// <param name="output">The output containing the completed rental information.</param>
        public void StandardHandle(CompleteRentalOutput output)
        {
            ArgumentNullException.ThrowIfNull(output);

            var response = _mapper.Map<CompleteRentalResponse>(output);

            ActionResult = new OkObjectResult(response)
            {
                StatusCode = StatusCodes.Status200OK
            };
        }

        /// <summary>
        /// Handles the case when the requested rental is not found.
        /// </summary>
        /// <param name="message">The not found error message.</param>
        public void NotFoundHandle(string message)
        {
            ActionResult = new NotFoundObjectResult(new ProblemDetails
            {
                Title = "Not Found",
                Detail = message,
                Status = StatusCodes.Status404NotFound
            });
        }

        /// <summary>
        /// Handles the case when there is a validation error preventing rental completion.
        /// </summary>
        /// <param name="message">The validation error message.</param>
        public void UnprocessableEntityHandle(string message)
        {
            ActionResult = new UnprocessableEntityObjectResult(new ProblemDetails
            {
                Title = "Unprocessable Entity",
                Detail = message,
                Status = StatusCodes.Status422UnprocessableEntity
            });
        }
    }
}

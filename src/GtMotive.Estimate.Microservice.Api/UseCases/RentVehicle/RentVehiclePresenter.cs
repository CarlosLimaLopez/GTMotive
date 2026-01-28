using System;
using AutoMapper;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.RentVehicle;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.UseCases.RentVehicle
{
    /// <summary>
    /// Presenter for handling RentVehicle use case output and converting it to HTTP responses.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="RentVehiclePresenter"/> class.
    /// </remarks>
    /// <param name="mapper">The AutoMapper instance.</param>
    public sealed class RentVehiclePresenter(IMapper mapper) : IRentVehicleOutputPort, IWebApiPresenter
    {
        private readonly IMapper _mapper = mapper;

        public IActionResult ActionResult { get; private set; }

        /// <summary>
        /// Handles successful vehicle rental.
        /// </summary>
        /// <param name="output">The output containing the rental information.</param>
        public void StandardHandle(RentVehicleOutput output)
        {
            ArgumentNullException.ThrowIfNull(output);

            var response = _mapper.Map<RentVehicleResponse>(output);

            ActionResult = new CreatedResult(
                $"/api/Rentals/{response.RentalId}",
                response);
        }

        /// <summary>
        /// Handles the case when the requested vehicle is not found.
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
        /// Handles the case when there is a validation error preventing vehicle rental.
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

using System;
using AutoMapper;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.CreateVehicle;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.UseCases.CreateVehicle
{
    /// <summary>
    /// Presenter for handling CreateVehicle use case output and converting it to HTTP responses.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="CreateVehiclePresenter"/> class.
    /// </remarks>
    /// <param name="mapper">The AutoMapper instance.</param>
    public sealed class CreateVehiclePresenter(IMapper mapper) : ICreateVehicleOutputPort, IWebApiPresenter
    {
        private readonly IMapper _mapper = mapper;

        public IActionResult ActionResult { get; private set; }

        /// <summary>
        /// Handles successful vehicle creation.
        /// </summary>
        /// <param name="output">The output containing the created vehicle information.</param>
        public void StandardHandle(CreateVehicleOutput output)
        {
            ArgumentNullException.ThrowIfNull(output);

            var response = _mapper.Map<CreateVehicleResponse>(output);

            ActionResult = new CreatedResult(
                $"/api/Vehicles/{response.VehicleId}",
                response);
        }

        /// <summary>
        /// Handles the case when there is a validation error preventing vehicle creation.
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

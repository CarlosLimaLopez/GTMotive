using System;
using AutoMapper;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.GetAllVehicles;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.UseCases.GetAllVehicles
{
    /// <summary>
    /// Presenter for GetAllVehicles use case.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="GetAllVehiclesPresenter"/> class.
    /// </remarks>
    /// <param name="mapper">The AutoMapper instance.</param>
    public sealed class GetAllVehiclesPresenter(IMapper mapper) : IGetAllVehiclesOutputPort, IWebApiPresenter
    {
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// Gets the action result.
        /// </summary>
        public IActionResult ActionResult { get; private set; }

        /// <summary>
        /// Handles standard output.
        /// </summary>
        /// <param name="output">The output data.</param>
        public void StandardHandle(GetAllVehiclesOutput output)
        {
            ArgumentNullException.ThrowIfNull(output);

            var response = _mapper.Map<GetAllVehiclesResponse>(output);

            ActionResult = new OkObjectResult(response);
        }
    }
}

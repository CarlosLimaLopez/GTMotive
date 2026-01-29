using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.RetireOldVehicles;

namespace GtMotive.Estimate.Microservice.Api.UseCases.RetireOldVehicles
{
    /// <summary>
    /// Presenter for the retire old vehicles use case when executed as a background job.
    /// </summary>
    public sealed class RetireOldVehiclesPresenter : IRetireOldVehiclesOutputPort
    {
        /// <summary>
        /// Handles the standard output when vehicles are successfully retired.
        /// </summary>
        /// <param name="output">The use case output containing retired vehicles information.</param>
        public void StandardHandle(RetireOldVehiclesOutput output)
        {
        }
    }
}

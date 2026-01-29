namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.CompleteRental
{
    /// <summary>
    /// Output port for the complete rental use case.
    /// </summary>
    public interface ICompleteRentalOutputPort : IOutputPortStandard<CompleteRentalOutput>, IOutputPortNotFound, IOutputPortUnprocessableEntity
    {
    }
}

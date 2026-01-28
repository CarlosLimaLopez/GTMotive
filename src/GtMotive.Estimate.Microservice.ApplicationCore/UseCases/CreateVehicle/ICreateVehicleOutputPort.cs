namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.CreateVehicle
{
    /// <summary>
    /// Output port interface for the Create Vehicle use case.
    /// Combines standard and business validation error handling.
    /// </summary>
    public interface ICreateVehicleOutputPort :
        IOutputPortStandard<CreateVehicleOutput>,
        IOutputPortUnprocessableEntity
    {
    }
}

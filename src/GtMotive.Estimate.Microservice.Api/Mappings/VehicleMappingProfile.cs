using AutoMapper;
using GtMotive.Estimate.Microservice.Api.UseCases.CreateVehicle;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.CreateVehicle;

namespace GtMotive.Estimate.Microservice.Api.Mappings
{
    /// <summary>
    /// AutoMapper profile for vehicle-related mappings.
    /// </summary>
    public sealed class VehicleMappingProfile : Profile
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="VehicleMappingProfile"/> class.
        /// </summary>
        public VehicleMappingProfile()
        {
            CreateMap<CreateVehicleRequest, CreateVehicleInput>();
        }
    }
}

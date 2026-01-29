using AutoMapper;
using GtMotive.Estimate.Microservice.Api.UseCases.CompleteRental;
using GtMotive.Estimate.Microservice.Api.UseCases.CreateVehicle;
using GtMotive.Estimate.Microservice.Api.UseCases.GetAllVehicles;
using GtMotive.Estimate.Microservice.Api.UseCases.RentVehicle;
using GtMotive.Estimate.Microservice.Api.UseCases.RetireOldVehicles;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.CompleteRental;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.CreateVehicle;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.GetAllVehicles;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.RentVehicle;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.RetireOldVehicles;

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
            // Request to Input mappings
            CreateMap<CreateVehicleRequest, CreateVehicleInput>();
            CreateMap<GetAllVehiclesRequest, GetAllVehiclesInput>();
            CreateMap<RentVehicleRequest, RentVehicleInput>();
            CreateMap<CompleteRentalRequest, CompleteRentalInput>();
            CreateMap<RetireOldVehiclesRequest, RetireOldVehiclesInput>();

            // Output to Response mappings
            CreateMap<CreateVehicleOutput, CreateVehicleResponse>();
            CreateMap<VehicleOutput, VehicleResponse>();
            CreateMap<GetAllVehiclesOutput, GetAllVehiclesResponse>()
                .ForMember(dest => dest.Vehicles, opt => opt.MapFrom(src => src.Vehicles));
            CreateMap<RentVehicleOutput, RentVehicleResponse>();
            CreateMap<CompleteRentalOutput, CompleteRentalResponse>();
            CreateMap<RetiredVehicleOutput, RetiredVehicleResponse>();
            CreateMap<RetireOldVehiclesOutput, RetireOldVehiclesResponse>()
                .ForMember(dest => dest.RetiredVehicles, opt => opt.MapFrom(src => src.RetiredVehicles));
        }
    }
}

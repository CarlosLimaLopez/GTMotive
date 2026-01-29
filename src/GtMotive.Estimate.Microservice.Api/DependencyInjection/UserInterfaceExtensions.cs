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
using Microsoft.Extensions.DependencyInjection;

namespace GtMotive.Estimate.Microservice.Api.DependencyInjection
{
    public static class UserInterfaceExtensions
    {
        public static IServiceCollection AddPresenters(this IServiceCollection services)
        {
            services.AddScoped<ICreateVehicleOutputPort, CreateVehiclePresenter>();
            services.AddScoped<IGetAllVehiclesOutputPort, GetAllVehiclesPresenter>();
            services.AddScoped<IRentVehicleOutputPort, RentVehiclePresenter>();
            services.AddScoped<ICompleteRentalOutputPort, CompleteRentalPresenter>();
            services.AddScoped<IRetireOldVehiclesOutputPort, RetireOldVehiclesPresenter>();

            return services;
        }
    }
}

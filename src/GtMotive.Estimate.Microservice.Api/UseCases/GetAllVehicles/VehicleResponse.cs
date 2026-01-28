using System.ComponentModel.DataAnnotations;

namespace GtMotive.Estimate.Microservice.Api.UseCases.GetAllVehicles
{
    /// <summary>
    /// Response model for a vehicle.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="VehicleResponse"/> class.
    /// </remarks>
    /// <param name="id">The vehicle identifier.</param>
    /// <param name="manufactureDate">The manufacture date.</param>
    /// <param name="licensePlate">The license plate.</param>
    /// <param name="brand">The brand.</param>
    /// <param name="model">The model.</param>
    public sealed class VehicleResponse(System.Guid id, System.DateOnly manufactureDate, string licensePlate, string brand, string model)
    {
        /// <summary>
        /// Gets the vehicle identifier.
        /// </summary>
        [Required]
        public System.Guid Id { get; } = id;

        /// <summary>
        /// Gets the manufacture date.
        /// </summary>
        [Required]
        public System.DateOnly ManufactureDate { get; } = manufactureDate;

        /// <summary>
        /// Gets the license plate.
        /// </summary>
        [Required]
        public string LicensePlate { get; } = licensePlate;

        /// <summary>
        /// Gets the brand.
        /// </summary>
        [Required]
        public string Brand { get; } = brand;

        /// <summary>
        /// Gets the model.
        /// </summary>
        [Required]
        public string Model { get; } = model;
    }
}

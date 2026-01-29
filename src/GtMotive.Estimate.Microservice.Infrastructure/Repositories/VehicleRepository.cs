#nullable enable

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Domain.Vehicles;
using GtMotive.Estimate.Microservice.Infrastructure.MongoDb.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace GtMotive.Estimate.Microservice.Infrastructure.MongoDb.Repositories
{
    /// <summary>
    /// MongoDB implementation of the Vehicle repository.
    /// </summary>
    public sealed class VehicleRepository : IVehicleRepository
    {
        private readonly IMongoCollection<Vehicle> _vehicles;

        /// <summary>
        /// Initializes a new instance of the <see cref="VehicleRepository"/> class.
        /// </summary>
        /// <param name="mongoService">The MongoDB service.</param>
        /// <param name="settings">The MongoDB settings.</param>
        public VehicleRepository(MongoService mongoService, IOptions<MongoDbSettings> settings)
        {
            ArgumentNullException.ThrowIfNull(mongoService);
            ArgumentNullException.ThrowIfNull(settings);

            var database = mongoService.MongoClient.GetDatabase(settings.Value.MongoDbDatabaseName);
            _vehicles = database.GetCollection<Vehicle>("vehicles");
        }

        /// <inheritdoc/>
        public async Task Add(Vehicle vehicle)
        {
            await _vehicles.InsertOneAsync(vehicle);
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsByLicensePlate(string licensePlate)
        {
            var filter = Builders<Vehicle>.Filter.Eq(v => v.LicensePlate, licensePlate);
            var count = await _vehicles.CountDocumentsAsync(filter);
            return count > 0;
        }

        /// <inheritdoc/>
        public async Task<IReadOnlyCollection<Vehicle>> GetAll()
        {
            var vehicles = await _vehicles.Find(_ => true).ToListAsync();
            return vehicles.AsReadOnly();
        }

        /// <inheritdoc/>
        public async Task<Vehicle?> GetById(Guid vehicleId)
        {
            var filter = Builders<Vehicle>.Filter.Eq(v => v.Id, vehicleId);
            return await _vehicles.Find(filter).FirstOrDefaultAsync();
        }

        /// <inheritdoc/>
        public async Task<IReadOnlyCollection<Vehicle>> GetRetirableVehicles()
        {
            var fiveYearsAgo = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-5));

            var filter = Builders<Vehicle>.Filter.And(
                Builders<Vehicle>.Filter.Lt(v => v.ManufactureDate, fiveYearsAgo),
                Builders<Vehicle>.Filter.Eq(v => v.IsRetired, false),
                Builders<Vehicle>.Filter.Eq(v => v.IsRented, false));

            var vehicles = await _vehicles.Find(filter).ToListAsync();
            return vehicles.AsReadOnly();
        }

        /// <inheritdoc/>
        public async Task Update(Vehicle vehicle)
        {
            ArgumentNullException.ThrowIfNull(vehicle);

            var filter = Builders<Vehicle>.Filter.Eq(v => v.Id, vehicle.Id);
            await _vehicles.ReplaceOneAsync(filter, vehicle);
        }
    }
}

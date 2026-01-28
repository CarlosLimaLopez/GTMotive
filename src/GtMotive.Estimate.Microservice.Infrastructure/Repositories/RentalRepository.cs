#nullable enable

using System;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Domain.Rentals;
using GtMotive.Estimate.Microservice.Infrastructure.MongoDb.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace GtMotive.Estimate.Microservice.Infrastructure.MongoDb.Repositories
{
    /// <summary>
    /// MongoDB implementation of the Rental repository.
    /// </summary>
    public sealed class RentalRepository : IRentalRepository
    {
        private readonly IMongoCollection<Rental> _rentals;

        /// <summary>
        /// Initializes a new instance of the <see cref="RentalRepository"/> class.
        /// </summary>
        /// <param name="mongoService">The MongoDB service.</param>
        /// <param name="settings">The MongoDB settings.</param>
        public RentalRepository(MongoService mongoService, IOptions<MongoDbSettings> settings)
        {
            ArgumentNullException.ThrowIfNull(mongoService);
            ArgumentNullException.ThrowIfNull(settings);

            var database = mongoService.MongoClient.GetDatabase(settings.Value.MongoDbDatabaseName);
            _rentals = database.GetCollection<Rental>("rentals");
        }

        /// <inheritdoc/>
        public async Task Add(Rental rental)
        {
            ArgumentNullException.ThrowIfNull(rental);

            await _rentals.InsertOneAsync(rental);
        }

        /// <inheritdoc/>
        public async Task<Rental?> GetById(Guid rentalId)
        {
            var filter = Builders<Rental>.Filter.Eq(r => r.Id, rentalId);
            return await _rentals.Find(filter).FirstOrDefaultAsync();
        }

        /// <inheritdoc/>
        public async Task<bool> HasActiveRental(string customerId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(customerId);

            var filter = Builders<Rental>.Filter.And(
                Builders<Rental>.Filter.Eq(r => r.CustomerId, customerId),
                Builders<Rental>.Filter.Eq(r => r.IsActive, true));

            var count = await _rentals.CountDocumentsAsync(filter);
            return count > 0;
        }
    }
}

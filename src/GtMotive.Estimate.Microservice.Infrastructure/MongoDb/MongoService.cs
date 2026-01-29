using GtMotive.Estimate.Microservice.Domain.Rentals;
using GtMotive.Estimate.Microservice.Domain.Vehicles;
using GtMotive.Estimate.Microservice.Infrastructure.MongoDb.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;

namespace GtMotive.Estimate.Microservice.Infrastructure.MongoDb
{
    public class MongoService
    {
        public MongoService(IOptions<MongoDbSettings> options)
        {
            MongoClient = new MongoClient(options.Value.ConnectionString);

            BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));

            RegisterClassMaps();
        }

        public MongoClient MongoClient { get; }

        private static void RegisterClassMaps()
        {
            if (!BsonClassMap.IsClassMapRegistered(typeof(Rental)))
            {
                BsonClassMap.RegisterClassMap<Rental>(cm =>
                {
                    cm.AutoMap();
                    cm.MapIdProperty(r => r.Id).SetSerializer(new GuidSerializer(BsonType.String));
                    cm.MapProperty(r => r.VehicleId).SetSerializer(new GuidSerializer(BsonType.String));
                });
            }

            if (!BsonClassMap.IsClassMapRegistered(typeof(Vehicle)))
            {
                BsonClassMap.RegisterClassMap<Vehicle>(cm =>
                {
                    cm.AutoMap();
                    cm.MapIdProperty(v => v.Id).SetSerializer(new GuidSerializer(BsonType.String));
                });
            }
        }
    }
}

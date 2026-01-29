using System;
using GtMotive.Estimate.Microservice.Host.Jobs;
using Hangfire;
using Hangfire.Mongo;
using Hangfire.Mongo.Migration.Strategies;
using Hangfire.Mongo.Migration.Strategies.Backup;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace GtMotive.Estimate.Microservice.Host.DependencyInjection
{
    /// <summary>
    /// Extension methods for configuring Hangfire services with MongoDB.
    /// </summary>
    internal static class HangfireExtensions
    {
        /// <summary>
        /// Adds Hangfire services with MongoDB storage to the service collection.
        /// </summary>
        /// <param name="services">The service collection.</param>
        /// <param name="configuration">The configuration.</param>
        /// <returns>The updated service collection.</returns>
        public static IServiceCollection AddHangfireWithMongoDB(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var mongoConnectionString = configuration["MongoDb:ConnectionString"]
                ?? throw new InvalidOperationException("MongoDB connection string is not configured.");

            var databaseName = configuration["MongoDb:HangfireDatabaseName"]
                ?? throw new InvalidOperationException("Hangfire database name is not configured.");

            var mongoClientSettings = MongoClientSettings.FromConnectionString(mongoConnectionString);
            mongoClientSettings.ServerSelectionTimeout = TimeSpan.FromSeconds(20); // Tiempo de espera para que el Replica Set esté listo

            var mongoClient = new MongoClient(mongoClientSettings);

            var storageOptions = new MongoStorageOptions
            {
                MigrationOptions = new MongoMigrationOptions
                {
                    MigrationStrategy = new MigrateMongoMigrationStrategy(),
                    BackupStrategy = new CollectionMongoBackupStrategy()
                },
                CheckConnection = false,
                MigrationLockTimeout = TimeSpan.FromSeconds(30)
            };

            services.AddHangfire(config => config
                .UseMongoStorage(mongoClient, databaseName, storageOptions));

            services.AddHangfireServer();

            return services;
        }

        /// <summary>
        /// Configures recurring Hangfire jobs.
        /// </summary>
        /// <param name="recurringJobManager">The recurring job manager.</param>
        public static void ConfigureRecurringJobs(IRecurringJobManager recurringJobManager)
        {
            recurringJobManager.AddOrUpdate<RetireOldVehiclesJob>(
                "retire-old-vehicles-daily",
                job => job.ExecuteAsync(),
                Cron.Daily(0, 0),
                new RecurringJobOptions
                {
                    TimeZone = TimeZoneInfo.Utc
                });
        }
    }
}

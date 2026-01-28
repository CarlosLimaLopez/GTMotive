using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Mongo2Go;

[assembly: CLSCompliant(false)]

namespace GtMotive.Estimate.Microservice.InfrastructureTests.Infrastructure
{
    public sealed class GenericInfrastructureTestServerFixture : IDisposable
    {
        private readonly MongoDbRunner mongoDb;

        public GenericInfrastructureTestServerFixture()
        {
            mongoDb = MongoDbRunner.Start(singleNodeReplSet: true);

            var hostBuilder = new WebHostBuilder()
                .UseContentRoot(Directory.GetCurrentDirectory())
                .UseEnvironment("IntegrationTest")
                .UseDefaultServiceProvider(options => { options.ValidateScopes = true; })
                .ConfigureAppConfiguration((context, builder) =>
                {
                    builder.AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
                           .AddJsonFile($"appsettings.{context.HostingEnvironment.EnvironmentName}.json", optional: true, reloadOnChange: false);

                    builder.AddInMemoryCollection(
                    [
                        new KeyValuePair<string, string>(
                            "MongoDb:ConnectionString", mongoDb.ConnectionString),
                        new KeyValuePair<string, string>(
                            "MongoDb:MongoDbDatabaseName", "EstimateTestDb")
                    ]);
                })
                .UseStartup<Startup>();

            Server = new TestServer(hostBuilder);
        }

        public TestServer Server { get; }

        /// <inheritdoc />
        public void Dispose()
        {
            Server?.Dispose();
            mongoDb?.Dispose();
        }
    }
}

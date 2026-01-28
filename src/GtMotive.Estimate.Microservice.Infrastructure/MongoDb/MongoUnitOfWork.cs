using System;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using MongoDB.Driver;

namespace GtMotive.Estimate.Microservice.Infrastructure.MongoDb
{
    /// <summary>
    /// Implementation of the Unit of Work pattern for MongoDB using transactional sessions.
    /// </summary>
    public sealed class MongoUnitOfWork : IUnitOfWork, IDisposable
    {
        private bool _disposed;

        /// <summary>
        /// Initializes a new instance of the <see cref="MongoUnitOfWork"/> class and starts a transaction.
        /// </summary>
        /// <param name="mongoService">MongoDB service that provides access to the client.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="mongoService"/> is null.</exception>
        public MongoUnitOfWork(MongoService mongoService)
        {
            ArgumentNullException.ThrowIfNull(mongoService);
            Session = mongoService.MongoClient.StartSession();
            Session.StartTransaction();
        }

        /// <summary>
        /// Gets the MongoDB session associated with this unit of work.
        /// </summary>
        public IClientSessionHandle Session { get; }

        /// <summary>
        /// Commits the current transaction. If an error occurs, automatically aborts the transaction.
        /// </summary>
        /// <returns>A task that represents the asynchronous commit operation.</returns>
        /// <exception cref="ObjectDisposedException">Thrown when the Unit of Work has been disposed.</exception>
        public async Task CommitAsync()
        {
            ObjectDisposedException.ThrowIf(_disposed, nameof(MongoUnitOfWork));

            try
            {
                await Session.CommitTransactionAsync();
            }
            catch
            {
                await Session.AbortTransactionAsync();
                throw;
            }
        }

        /// <summary>
        /// Releases the resources used by the MongoDB session.
        /// </summary>
        public void Dispose()
        {
            if (!_disposed)
            {
                Session.Dispose();
                _disposed = true;
            }
        }
    }
}

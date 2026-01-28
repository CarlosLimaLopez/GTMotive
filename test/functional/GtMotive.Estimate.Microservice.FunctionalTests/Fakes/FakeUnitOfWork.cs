using System;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Interfaces;

namespace GtMotive.Estimate.Microservice.FunctionalTests.Fakes
{
    /// <summary>
    /// In-memory fake implementation of IUnitOfWork for functional testing.
    /// This implementation simulates transactional behavior without requiring a real database.
    /// </summary>
    internal sealed class FakeUnitOfWork : IUnitOfWork, IDisposable
    {
        /// <summary>
        /// Gets a value indicating whether the transaction has been committed.
        /// </summary>
        public bool IsCommitted { get; private set; }

        /// <summary>
        /// Gets a value indicating whether the transaction has been disposed.
        /// </summary>
        public bool IsDisposed { get; private set; }

        /// <inheritdoc/>
        public Task CommitAsync()
        {
            ObjectDisposedException.ThrowIf(IsDisposed, nameof(FakeUnitOfWork));

            if (IsCommitted)
            {
                throw new InvalidOperationException("Transaction has already been committed.");
            }

            IsCommitted = true;
            return Task.CompletedTask;
        }

        /// <inheritdoc/>
        public void Dispose()
        {
            if (!IsDisposed)
            {
                IsDisposed = true;
            }
        }
    }
}

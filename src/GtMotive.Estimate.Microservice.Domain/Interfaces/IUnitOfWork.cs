using System.Threading.Tasks;

namespace GtMotive.Estimate.Microservice.Domain.Interfaces
{
    /// <summary>
    /// Defines the Unit of Work pattern to coordinate transactions and changes in the repository.
    /// </summary>
    public interface IUnitOfWork
    {
        /// <summary>
        /// Commits all pending changes in the current transaction.
        /// </summary>
        /// <returns>A task that represents the asynchronous commit operation.</returns>
        /// <exception cref="System.ObjectDisposedException">Thrown when the Unit of Work has been disposed.</exception>
        Task CommitAsync();
    }
}

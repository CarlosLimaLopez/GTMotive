namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases
{
    /// <summary>
    /// Interface to define the Unprocessable Entity Output Port.
    /// Used when the request is syntactically correct but semantically invalid.
    /// </summary>
    public interface IOutputPortUnprocessableEntity
    {
        /// <summary>
        /// Informs that the request cannot be processed due to semantic errors or business rule violations.
        /// </summary>
        /// <param name="message">Text description.</param>
        void UnprocessableEntityHandle(string message);
    }
}

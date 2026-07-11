namespace NexusRpc.Handlers
{
    /// <summary>
    /// Interface for a method extension that can extract operation handlers from service instances.
    /// </summary>
    public interface IMethodExtension
    {
        /// <summary>
        /// Extracts an operation handler for the given service instance and operation definition.
        /// </summary>
        /// <param name="serviceInstance">The service instance.</param>
        /// <param name="operationDefinition">The operation definition.</param>
        /// <returns>An operation handler, or null if not found.</returns>
        IOperationHandler<object?, object?>? Extract(object serviceInstance, OperationDefinition operationDefinition);
    }
}
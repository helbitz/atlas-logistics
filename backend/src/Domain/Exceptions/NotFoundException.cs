namespace Atlas.Domain.Exceptions;

public class NotFoundException : DomainException
{
    public string EntityName { get; }
    public long EntityId { get; }

    public NotFoundException(string entityName, long entityId)
        : base("NOT_FOUND", $"{entityName} with ID {entityId} not found.")
    {
        EntityName = entityName;
        EntityId = entityId;
    }
}

namespace Gims.Core.Dms;

public class DocumentLink
{
    public Guid DocumentLinkId { get; private set; } = Guid.NewGuid();

    public Guid DocumentId { get; private set; }
    public Document Document { get; private set; }

    public Guid? PolicyId { get; private set; }
    public Guid? PolicyVersionId { get; private set; }
    public Guid? EndorsementId { get; private set; }
    public Guid? CustomerId { get; private set; }

    public string EntityType { get; private set; }
    public Guid EntityId { get; private set; }

    private DocumentLink() { }

    public DocumentLink(
        Document document,
        string entityType,
        Guid entityId,
        Guid? policyId = null,
        Guid? policyVersionId = null,
        Guid? endorsementId = null,
        Guid? customerId = null)
    {
        Document = document;
        DocumentId = document.DocumentId;

        EntityType = entityType;
        EntityId = entityId;

        PolicyId = policyId;
        PolicyVersionId = policyVersionId;
        EndorsementId = endorsementId;
        CustomerId = customerId;
    }
}
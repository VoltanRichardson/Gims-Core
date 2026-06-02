namespace Gims.Core.Dms;

public class DocumentType
{
    public Guid DocumentTypeId { get; private set; } = Guid.NewGuid();

    public string Name { get; private set; }

    public string? Description { get; private set; }   // ✅ ADD THIS BACK

    public DocumentContext Context { get; private set; }

    public bool IsSystemGenerated { get; private set; }

    public bool IsUserUploaded { get; private set; }

    public bool RequiresPolicyVersion { get; private set; }

    public bool IsLegalDocument { get; private set; }

    private DocumentType() { }

    public DocumentType(
        string name,
        string? description,
        DocumentContext context,
        bool requiresPolicyVersion,
        bool isLegalDocument,
        bool isSystemGenerated,
        bool isUserUploaded)
    {
        Name = name;
        Description = description;   // ✅ now initialized
        Context = context;
        RequiresPolicyVersion = requiresPolicyVersion;
        IsLegalDocument = isLegalDocument;
        IsSystemGenerated = isSystemGenerated;
        IsUserUploaded = isUserUploaded;
    }
}

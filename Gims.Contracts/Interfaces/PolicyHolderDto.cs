public class PolicyHolderDto
{
    public string Name { get; set; } = string.Empty;

    public string? Identifier { get; set; }  // e.g. ID / TRN / Registration

    public string? Type { get; set; }        // Individual / Company (optional for now)
}
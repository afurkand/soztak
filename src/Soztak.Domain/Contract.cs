namespace Soztak.Domain;

public enum ContractStatus
{
    Draft,
    Active,
    Suspended,
    Expired
}

public sealed class Contract
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Counterparty { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public ContractStatus Status { get; set; }
    public string SpecificationSummary { get; set; } = string.Empty;
    public string LicenseKey { get; set; } = string.Empty;
    public string ProposalReference { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
}

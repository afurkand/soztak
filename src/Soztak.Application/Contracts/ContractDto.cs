namespace Soztak.Application.Contracts;

public sealed record ContractDto(
    Guid Id,
    string Title,
    string Counterparty,
    DateOnly StartDate,
    DateOnly? EndDate,
    string Status,
    string SpecificationSummary,
    string LicenseKey,
    string ProposalReference,
    string Notes);

namespace Soztak.Web.Services;

public sealed class ContractsClient(HttpClient httpClient)
{
    public async Task<IReadOnlyCollection<ContractViewModel>> GetContractsAsync(
        CancellationToken cancellationToken = default)
    {
        var contracts = await httpClient.GetFromJsonAsync<IReadOnlyCollection<ContractViewModel>>(
            "api/contracts",
            cancellationToken);

        return contracts ?? Array.Empty<ContractViewModel>();
    }
}

public sealed record ContractViewModel(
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

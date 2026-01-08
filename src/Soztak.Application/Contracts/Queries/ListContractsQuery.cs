using MediatR;
using Soztak.Application.Abstractions;
using Soztak.Application.Contracts;

namespace Soztak.Application.Contracts.Queries;

public sealed record ListContractsQuery() : IRequest<IReadOnlyCollection<ContractDto>>;

public sealed class ListContractsQueryHandler(IContractRepository repository)
    : IRequestHandler<ListContractsQuery, IReadOnlyCollection<ContractDto>>
{
    public async Task<IReadOnlyCollection<ContractDto>> Handle(ListContractsQuery request, CancellationToken cancellationToken)
    {
        var contracts = await repository.ListAsync(cancellationToken);
        return contracts
            .Select(contract => new ContractDto(
                contract.Id,
                contract.Title,
                contract.Counterparty,
                contract.StartDate,
                contract.EndDate,
                contract.Status.ToString(),
                contract.SpecificationSummary,
                contract.LicenseKey,
                contract.ProposalReference,
                contract.Notes))
            .ToArray();
    }
}

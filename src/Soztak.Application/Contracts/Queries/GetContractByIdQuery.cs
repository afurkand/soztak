using MediatR;
using Soztak.Application.Abstractions;
using Soztak.Application.Contracts;

namespace Soztak.Application.Contracts.Queries;

public sealed record GetContractByIdQuery(Guid Id) : IRequest<ContractDto?>;

public sealed class GetContractByIdQueryHandler(IContractRepository repository)
    : IRequestHandler<GetContractByIdQuery, ContractDto?>
{
    public async Task<ContractDto?> Handle(GetContractByIdQuery request, CancellationToken cancellationToken)
    {
        var contract = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (contract is null)
        {
            return null;
        }

        return new ContractDto(
            contract.Id,
            contract.Title,
            contract.Counterparty,
            contract.StartDate,
            contract.EndDate,
            contract.Status.ToString(),
            contract.SpecificationSummary,
            contract.LicenseKey,
            contract.ProposalReference,
            contract.Notes);
    }
}

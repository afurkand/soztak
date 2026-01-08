using MediatR;
using Soztak.Application.Abstractions;
using Soztak.Application.Contracts;
using Soztak.Domain;

namespace Soztak.Application.Contracts.Commands;

public sealed record CreateContractCommand(
    string Title,
    string Counterparty,
    DateOnly StartDate,
    DateOnly? EndDate,
    string SpecificationSummary,
    string LicenseKey,
    string ProposalReference,
    string Notes) : IRequest<ContractDto>;

public sealed class CreateContractCommandHandler(IContractRepository repository)
    : IRequestHandler<CreateContractCommand, ContractDto>
{
    public async Task<ContractDto> Handle(CreateContractCommand request, CancellationToken cancellationToken)
    {
        var contract = new Contract
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Counterparty = request.Counterparty,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            SpecificationSummary = request.SpecificationSummary,
            LicenseKey = request.LicenseKey,
            ProposalReference = request.ProposalReference,
            Notes = request.Notes,
            Status = ContractStatus.Draft
        };

        await repository.AddAsync(contract, cancellationToken);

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

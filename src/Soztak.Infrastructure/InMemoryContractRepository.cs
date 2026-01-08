using Soztak.Application.Abstractions;
using Soztak.Domain;

namespace Soztak.Infrastructure;

public sealed class InMemoryContractRepository : IContractRepository
{
    private readonly List<Contract> _contracts = new();

    public Task AddAsync(Contract contract, CancellationToken cancellationToken)
    {
        _contracts.Add(contract);
        return Task.CompletedTask;
    }

    public Task<Contract?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var contract = _contracts.FirstOrDefault(item => item.Id == id);
        return Task.FromResult(contract);
    }

    public Task<IReadOnlyCollection<Contract>> ListAsync(CancellationToken cancellationToken)
    {
        return Task.FromResult((IReadOnlyCollection<Contract>)_contracts.ToArray());
    }
}

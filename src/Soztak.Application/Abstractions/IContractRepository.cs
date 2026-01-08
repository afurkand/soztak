using Soztak.Domain;

namespace Soztak.Application.Abstractions;

public interface IContractRepository
{
    Task AddAsync(Contract contract, CancellationToken cancellationToken);
    Task<Contract?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<Contract>> ListAsync(CancellationToken cancellationToken);
}

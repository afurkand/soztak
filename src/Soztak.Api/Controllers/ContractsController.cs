using MediatR;
using Microsoft.AspNetCore.Mvc;
using Soztak.Application.Contracts;
using Soztak.Application.Contracts.Commands;
using Soztak.Application.Contracts.Queries;

namespace Soztak.Api.Controllers;

[ApiController]
[Route("api/contracts")]
public sealed class ContractsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<ContractDto>>> List(CancellationToken cancellationToken)
    {
        var results = await mediator.Send(new ListContractsQuery(), cancellationToken);
        return Ok(results);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ContractDto>> Get(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetContractByIdQuery(id), cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<ContractDto>> Create(CreateContractCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
    }
}

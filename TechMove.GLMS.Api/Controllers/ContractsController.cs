using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechMove.GLMS.Api.Services.Application;
using TechMove.GLMS.Shared.DTOs;

namespace TechMove.GLMS.Api.Controllers
{
    [ApiController]
    [Route("api/contracts")]
    [Produces("application/json")]
    [Authorize]
    public class ContractsController : ControllerBase
    {
        private readonly IContractService _contractService;

        public ContractsController(IContractService contractService)
        {
            _contractService = contractService;
        }

   
        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<ContractDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll([FromQuery] ContractFilterDto filter, CancellationToken cancellationToken)
        {
            var contracts = await _contractService.GetAllAsync(filter, cancellationToken);
            return Ok(contracts);
        }

       
        [HttpGet("available")]
        [ProducesResponseType(typeof(IReadOnlyList<ContractDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAvailable(CancellationToken cancellationToken)
        {
            var contracts = await _contractService.GetAvailableForRequestsAsync(cancellationToken);
            return Ok(contracts);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ContractDetailsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var contract = await _contractService.GetByIdAsync(id, cancellationToken);
            return contract == null ? NotFound() : Ok(contract);
        }

       
        [HttpPost]
        [ProducesResponseType(typeof(ContractDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateContractDto dto, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var created = await _contractService.CreateAsync(dto, cancellationToken);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

  
        [HttpPatch("{id:int}/status")]
        [ProducesResponseType(typeof(ContractDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] ContractStatusUpdateDto dto, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = await _contractService.UpdateStatusAsync(id, dto, cancellationToken);
            return updated == null ? NotFound() : Ok(updated);
        }
    }
}

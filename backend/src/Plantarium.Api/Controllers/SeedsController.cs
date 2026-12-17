using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Plantarium.Modules.Seeds.Application.DTOs;
using Plantarium.Modules.Seeds.Application.Interfaces;
using Plantarium.Modules.Shared.Application.Pagination;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class SeedsController : ControllerBase
{
    private readonly ISeedService _seedService;

    public SeedsController(ISeedService seedService)
    {
        _seedService = seedService;
    }

    [HttpGet]
    [AllowAnonymous]
    [Produces("application/json")]
    public async Task<ActionResult<PagedResult<SeedResponseDto>>> GetPaginated(
        [FromQuery] PaginationParams paginationParams,
        CancellationToken cancellationToken = default
    )
    {
        var pagedSeeds = await _seedService.GetPaginatedAsync(
            paginationParams,
            cancellationToken
        );
        return Ok(pagedSeeds);
    }

    [HttpGet("all")]
    [AllowAnonymous]
    [Produces("application/json")]
    public async Task<ActionResult<IEnumerable<SeedResponseDto>>> GetAll(
        CancellationToken cancellationToken
    )
    {
        var seeds = await _seedService.GetAllAsync(cancellationToken);
        return Ok(seeds);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    [Produces("application/json")]
    public async Task<ActionResult<SeedResponseDto>> GetById(
        Guid id,
        CancellationToken cancellationToken
    )
    {
        var seed = await _seedService.GetByIdAsync(id, cancellationToken);
        if (seed is null)
        {
            return NotFound();
        }

        return Ok(seed);
    }

    [HttpPost]
    [Produces("application/json")]
    public async Task<ActionResult<SeedResponseDto>> Create(
        CreateSeedDto dto,
        CancellationToken cancellationToken
    )
    {
        var seed = await _seedService.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = seed.Id }, seed);
    }

    [HttpPut("{id}")]
    [Produces("application/json")]
    public async Task<ActionResult<SeedResponseDto>> Update(
        Guid id,
        UpdateSeedDto dto,
        CancellationToken cancellationToken
    )
    {
        var updated = await _seedService.UpdateAsync(id, dto, cancellationToken);
        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    [Produces("application/json")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await _seedService.DeleteAsync(id, cancellationToken);
        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}

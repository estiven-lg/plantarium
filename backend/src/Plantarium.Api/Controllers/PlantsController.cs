using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Plantarium.Modules.Shared.Application.Pagination;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]

public class PlantsController : ControllerBase
{
    private readonly IPlantService _plantService;

    public PlantsController(IPlantService plantService)
    {
        _plantService = plantService;
    }

    [HttpGet]
    [AllowAnonymous]
    [Produces("application/json")]
    public async Task<ActionResult<PagedResult<PlantResponseDto>>> GetPaginated(
        [FromQuery] PaginationParams paginationParams,
        CancellationToken cancellationToken = default
    )
    {
        var pagedPlants = await _plantService.GetPaginatedAsync(
            paginationParams,
            cancellationToken
        );
        return Ok(pagedPlants);
    }

    [HttpGet("all")]
    [AllowAnonymous]
    [Produces("application/json")]
    public async Task<ActionResult<IEnumerable<PlantResponseDto>>> GetAll()
    {
        var plants = await _plantService.GetAllAsync();
        return Ok(plants);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    [Produces("application/json")]
    public async Task<ActionResult<PlantResponseDto>> GetById(Guid id)
    {
        var plant = await _plantService.GetByIdAsync(id);
        if (plant is null)
        {
            return NotFound();
        }
        return Ok(plant);
    }

    [HttpPost]
    [Produces("application/json")]
    public async Task<ActionResult<PlantResponseDto>> Create(CreatePlantDto dto)
    {
        var plant = await _plantService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = plant.Id }, plant);
    }

    [HttpPut("{id}")]
    [Produces("application/json")]
    public async Task<ActionResult<PlantResponseDto>> Update(Guid id, UpdatePlantDto dto)
    {
        var updatedPlant = await _plantService.UpdateAsync(id, dto);
        if (updatedPlant is null)
        {
            return NotFound();
        }

        return Ok(updatedPlant);
    }

    [HttpDelete("{id}")]
    [Produces("application/json")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await _plantService.DeleteAsync(id);
        }
        catch (Exception ex)
        {
            return NotFound(new { message = ex.Message });
        }

        return NoContent();
    }
}
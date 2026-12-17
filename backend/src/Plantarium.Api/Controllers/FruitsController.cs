using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Plantarium.Modules.Fruits.Application.Interfaces;
using Plantarium.Modules.Shared.Application.Pagination;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class FruitsController : ControllerBase
{
    private readonly IFruitService _fruitService;

    public FruitsController(IFruitService fruitService)
    {
        _fruitService = fruitService;
    }

    [HttpGet]
    [AllowAnonymous]
    [Produces("application/json")]
    public async Task<ActionResult<PagedResult<FruitResponseDto>>> GetPaginated(
        [FromQuery] PaginationParams paginationParams,
        CancellationToken cancellationToken = default
    )
    {
        var pagedFruits = await _fruitService.GetPaginatedAsync(
            paginationParams,
            cancellationToken
        );
        return Ok(pagedFruits);
    }

    [HttpGet("all")]
    [AllowAnonymous]
    [Produces("application/json")]
    public async Task<ActionResult<IEnumerable<FruitResponseDto>>> GetAll()
    {
        var fruits = await _fruitService.GetAllAsync();
        return Ok(fruits);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    [Produces("application/json")]
    public async Task<ActionResult<FruitResponseDto>> GetById(Guid id)
    {
        var fruit = await _fruitService.GetByIdAsync(id);
        if (fruit is null)
        {
            return NotFound();
        }
        return Ok(fruit);
    }

    [HttpPost]
    [Produces("application/json")]
    public async Task<ActionResult<FruitResponseDto>> Create(CreateFruitDto dto)
    {
        var fruit = await _fruitService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = fruit.Id }, fruit);
    }

    [HttpPut("{id}")]
    [Produces("application/json")]
    public async Task<ActionResult<FruitResponseDto>> Update(Guid id, UpdateFruitDto dto)
    {
        var updatedFruit = await _fruitService.UpdateAsync(id, dto);
        if (updatedFruit is null)
        {
            return NotFound();
        }

        return Ok(updatedFruit);
    }

    [HttpDelete("{id}")]
    [Produces("application/json")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await _fruitService.DeleteAsync(id);
        }
        catch (Exception ex)
        {
            return NotFound(new { message = ex.Message });
        }

        return NoContent();
    }
}

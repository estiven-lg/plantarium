using System.ComponentModel;
using ModelContextProtocol.Server;
using Plantarium.Modules.Seeds.Application.DTOs;
using Plantarium.Modules.Seeds.Application.Interfaces;
using Plantarium.Modules.Shared.Application.Pagination;

namespace Plantarium.Mcp.Tools;

[McpServerToolType]
public class SeedsTools
{
    private readonly ISeedService _seedService;

    public SeedsTools(ISeedService seedService)
    {
        _seedService = seedService;
    }

    [
        McpServerTool,
        Description(
            "Create or add a new seed to the database. Use this when the user asks to add, create, or register a seed."
        )
    ]
    public async Task<SeedResponseDto> CreateSeed(
        [Description("The name of the seed, e.g. girasol")] string name,
        [Description("A short description of the seed. Optional.")] string description = ""
    )
    {
        return await _seedService.CreateAsync(
            new CreateSeedDto() { Name = name, Description = description }
        );
    }

    [McpServerTool, Description("returns the list of seeds")]
    public async Task<IEnumerable<SeedSlimDto>> GetSeeds(
        [Description("Optional search term to filter seeds by name or description")]
            string search = "",
        [Description("Optional maximum number of seeds to return")] int limit = 10
    )
    {
        return await _seedService.GetAllSlimAsync(search, limit);
    }

    [McpServerTool, Description("returns a seed by its ID")]
    public async Task<SeedResponseDto?> GetSeedById(
        [Description("The ID of the seed to retrieve")] Guid id
    )
    {
        return await _seedService.GetByIdAsync(id);
    }

    [McpServerTool, Description("updates a seed by its ID")]
    public async Task<SeedResponseDto> UpdateSeed(
        [Description("The ID of the seed to update")] Guid id,
        [Description("The new name of the seed")] string name,
        [Description("The new description of the seed")] string description
    )
    {
        bool success = await _seedService.UpdateAsync(
            id,
            new UpdateSeedDto() { Name = name, Description = description }
        );

        if (!success)
        {
            throw new InvalidOperationException("Failed to update seed");
        }

        return new SeedResponseDto()
        {
            Id = id,
            Name = name,
            Description = description,
        };
    }

    [McpServerTool, Description("deletes a seed by its ID")]
    public async Task DeleteSeed([Description("The ID of the seed to delete")] Guid id)
    {
        await _seedService.DeleteAsync(id);
    }
}

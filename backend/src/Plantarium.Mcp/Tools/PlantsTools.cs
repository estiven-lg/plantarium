using System.ComponentModel;
using ModelContextProtocol.Server;
using Plantarium.Modules.Plants.Application.DTOs;

namespace Plantarium.Mcp.Tools;

[McpServerToolType]
public class PlantsTools
{
    private readonly IPlantService _plantService;

    public PlantsTools(IPlantService plantService)
    {
        _plantService = plantService;
    }

    [
        McpServerTool,
        Description(
            "Create or add a new plant to the database. Use this when the user asks to add, create, or register a plant."
        )
    ]
    public async Task<PlantResponseDto> CreatePlant(
        [Description("The name of the plant, e.g. monstera")] string name,
        [Description("The scientific name of the plant. Optional.")] string scientificName = "",
        [Description("A short description of the plant. Optional.")] string description = "",
        [Description("The price of the plant. Optional.")] decimal price = 0,
        [Description("Optional image URL of the plant.")] string imageUrl = ""
    )
    {
        return await _plantService.CreateAsync(
            new CreatePlantDto
            {
                Name = name,
                ScientificName = scientificName,
                Description = description,
                Price = price,
                ImageUrl = imageUrl,
            }
        );
    }

    [McpServerTool, Description("returns the list of plants")]
    public async Task<IEnumerable<PlantSlimDto>> GetPlants(
        [Description("Optional search term to filter plants by name, scientific name, or description")]
            string search = "",
        [Description("Optional maximum number of plants to return")] int limit = 10
    )
    {
        return await _plantService.GetAllSlimAsync(search, limit);
    }

    [McpServerTool, Description("returns a plant by its ID")]
    public async Task<PlantResponseDto?> GetPlantById(
        [Description("The ID of the plant to retrieve")] Guid id
    )
    {
        return await _plantService.GetByIdAsync(id);
    }

    [McpServerTool, Description("updates a plant by its ID")]
    public async Task<PlantResponseDto> UpdatePlant(
        [Description("The ID of the plant to update")] Guid id,
        [Description("Optional new price of the plant")] decimal? price = 0,
        [Description("Optional new stock of the plant")] int? stock = 0,
        [Description("Optional new image URL of the plant")] string imageUrl = ""
    )
    {
        var updated = await _plantService.UpdateAsync(
            id,
            new UpdatePlantDto
            {
                Price = price,
                Stock = stock,
                ImageUrl = imageUrl,
            }
        );

        return updated ?? throw new InvalidOperationException("Failed to update plant");
    }

    [McpServerTool, Description("deletes a plant by its ID")]
    public async Task DeletePlant([Description("The ID of the plant to delete")] Guid id)
    {
        await _plantService.DeleteAsync(id);
    }
}

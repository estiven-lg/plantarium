using System.ComponentModel;
using ModelContextProtocol.Server;
using Plantarium.Modules.Fruits.Application.DTOs;
using Plantarium.Modules.Fruits.Application.Interfaces;

namespace Plantarium.Mcp.Tools;

[McpServerToolType]
public class FruitsTools
{
    private readonly IFruitService _fruitService;

    public FruitsTools(IFruitService fruitService)
    {
        _fruitService = fruitService;
    }

    [
        McpServerTool,
        Description(
            "Create or add a new fruit to the database. Use this when the user asks to add, create, or register a fruit."
        )
    ]
    public async Task<FruitResponseDto> CreateFruit(
        [Description("The name of the fruit, e.g. pera")] string name,
        [Description("The scientific name of the fruit. Optional.")] string scientificName = "",
        [Description("A short description of the fruit. Optional.")] string description = "",
        [Description("The price of the fruit. Optional.")] decimal price = 0,
        [Description("The stock of the fruit. Optional.")] int stock = 0,
        [Description("Optional image URL of the fruit.")] string imageUrl = ""
    )
    {
        return await _fruitService.CreateAsync(
            new CreateFruitDto
            {
                Name = name,
                ScientificName = scientificName,
                Description = description,
                Price = price,
                Stock = stock,
                ImageUrl = imageUrl,
            }
        );
    }

    [McpServerTool, Description("returns the list of fruits")]
    public async Task<IEnumerable<FruitSlimDto>> GetFruits(
        [Description(
            "Optional search term to filter fruits by name, scientific name, or description"
        )]
            string search = "",
        [Description("Optional maximum number of fruits to return")] int limit = 10
    )
    {
        return await _fruitService.GetAllSlimAsync(search, limit);
    }

    [McpServerTool, Description("returns a fruit by its ID")]
    public async Task<FruitResponseDto?> GetFruitById(
        [Description("The ID of the fruit to retrieve")] Guid id
    )
    {
        return await _fruitService.GetByIdAsync(id);
    }

    [McpServerTool, Description("updates a fruit by its ID")]
    public async Task<FruitResponseDto> UpdateFruit(
        [Description("The ID of the fruit to update")] Guid id,
        [Description("The new price of the fruit")] decimal price,
        [Description("The new stock of the fruit")] int stock,
        [Description("Optional new image URL of the fruit")] string imageUrl = ""
    )
    {
        var updated = await _fruitService.UpdateAsync(
            id,
            new UpdateFruitDto
            {
                Price = price,
                Stock = stock,
                ImageUrl = imageUrl,
            }
        );

        return updated ?? throw new InvalidOperationException("Failed to update fruit");
    }

    [McpServerTool, Description("deletes a fruit by its ID")]
    public async Task DeleteFruit([Description("The ID of the fruit to delete")] Guid id)
    {
        await _fruitService.DeleteAsync(id);
    }
}

namespace Plantarium.Modules.Plants.Domain.Entities;

public class Plant
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string ScientificName { get; private set; }
    public string Description { get; private set; }
    public decimal Price { get;  set; }
    public DateTime CreatedAt { get; private set; }
    public int Stock { get;  set; }
    public string? ImageUrl { get; set; }

    public Plant(string name, string scientificName, string description, decimal price, string? imageUrl = null)
    {
        Id = Guid.NewGuid();
        Name = name;
        ScientificName = scientificName;
        Description = description;
        Price = price;
        CreatedAt = DateTime.UtcNow;
        Stock = 0;
        ImageUrl = imageUrl;
    }
}
namespace Plantarium.Modules.Fruits.Domain.Entities;

public class Fruit
{
    public Fruit(string name, string scientificName, string description, decimal price, int stock, string? imageUrl = null)
    {
        Id = Guid.NewGuid();
        Name = name;
        ScientificName = scientificName;
        Description = description;
        Price = price;
        Stock = stock;
        CreatedAt = DateTime.UtcNow;
        ImageUrl = imageUrl;
    }

    public Guid Id { get; set; }
    public string Name { get; set; }
    public string ScientificName { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? ImageUrl { get; set; }

    public static void ValidateUrlImage(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            return; // is optional
        }

        // validate length
        if (url.Length > 500)
        {
            throw new ArgumentException("Image URL is too long");
        }

        // validate http format
        if (
            !Uri.TryCreate(url, UriKind.Absolute, out var uri)
            || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
        )
        {
            throw new ArgumentException(
                "La URL de la imagen debe ser una dirección HTTP o HTTPS válida.",
                nameof(url)
            );
        }
    }
}

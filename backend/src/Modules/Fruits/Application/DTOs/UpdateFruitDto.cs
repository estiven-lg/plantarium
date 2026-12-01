public class UpdateFruitDto
{
    public required decimal Price { get; set; }
    public required int Stock { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
}

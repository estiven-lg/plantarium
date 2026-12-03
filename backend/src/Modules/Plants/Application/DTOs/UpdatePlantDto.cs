public class UpdatePlantDto
{
    public decimal? Price { get; set; }
    public int? Stock { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
}
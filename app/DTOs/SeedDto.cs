namespace DTOs;

public class SeedDto
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public float Quantity { get; set; }
    public int GerminationTime { get; set; }
    public string Description { get; set; } = string.Empty;
    public long? VegetableId { get; set; }
    public DateTimeOffset ExpiryDate { get; set; }
}

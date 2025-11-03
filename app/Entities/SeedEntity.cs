namespace Entities;

public class SeedEntity
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public float Quantity { get; set; }
    public int Germinationtime { get; set; }
    public string Description { get; set; } = string.Empty;
    public int? VegetableId { get; set; }
    public DateTime ExpiryDate { get; set; }
}
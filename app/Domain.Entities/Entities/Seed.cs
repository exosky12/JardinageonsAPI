namespace Domain.Entities.Entities;

public class Seed
{
    public long Id { get; set; }
    public string Name { get; set; }
    public float Quantity { get; set; }
    public int Germinationtime { get; set; }
    public string Description { get; set; }
    public int? VegetableId { get; set; }
    public DateTime ExpiryDate { get; set; }
}
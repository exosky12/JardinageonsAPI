namespace Entities;

public class HarvestEntity
{
    public long Id { get; set; }
    
    public DateTime HarvestTime { get; set; }
    
    public int  Quantity { get; set; }
    
    public string? Description { get; set; }
    
    public int? VegetableId { get; set; }
    
}
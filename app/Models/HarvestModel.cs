namespace Models;

public class HarvestModel
{
    public long Id { get; set; }
    
    public DateTime HarvestTime { get; set; }
    
    public int  Quantity { get; set; }

    public string Description { get; set; } = string.Empty;
    
    public int? VegetableId { get; set; }


    public HarvestModel(long id, DateTime harvestTime, int quantity, int? vegetableId)
    {
        Id = id;
        HarvestTime = harvestTime;
        Quantity = quantity;
        VegetableId = vegetableId;
    }
}
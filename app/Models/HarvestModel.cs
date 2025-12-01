namespace Models;

public class HarvestModel
{
    public long Id { get; set; }

    public int PlantId { get; set; }

    public DateTime Date { get; set; }

    public int Quantity { get; set; }

    public string Description { get; set; } = string.Empty;

    public HarvestModel() { }

    public HarvestModel(long id, int plantId, DateTime date, int quantity, string description)
    {
        Id = id;
        PlantId = plantId;
        Date = date;
        Quantity = quantity;
        Description = description;
    }
}

namespace Entities;

public class HarvestEntity
{
    public long Id { get; set; }

    public int PlantId { get; set; }

    public DateTime Date { get; set; }

    public int Quantity { get; set; }

    public string Description { get; set; } = string.Empty;

}

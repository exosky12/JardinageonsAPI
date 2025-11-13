namespace DTOs;
public class VegetableDto
{
    public long Id { get; set; }
    public string Name { get; set; } = String.Empty;
    public int GerminationTime { get; set; }
    public string Description { get; set; } = String.Empty;
    public DateTimeOffset SowingStart { get; set; }
    public DateTimeOffset SowingEnd { get; set; }
    public DateTimeOffset HarvestStart { get; set; }
    public DateTimeOffset HarvestEnd { get; set; }
}


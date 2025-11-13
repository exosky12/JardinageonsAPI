using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models;
public class VegetableModel
{
    public long Id { get; set; }
    public string Name { get; set; } = String.Empty;
    public int GerminationTime { get; set; }
    public string Description { get; set; } = String.Empty;
    public DateTimeOffset SowingStart { get; set; }
    public DateTimeOffset SowingEnd { get; set; }
    public DateTimeOffset HarvestStart { get; set; }
    public DateTimeOffset HarvestEnd { get; set; }
    public VegetableModel() { }
    public VegetableModel(long id, string name, int germinationTime, string description, DateTimeOffset sowingStart, DateTimeOffset sowingEnd, DateTimeOffset harvestStart, DateTimeOffset harvestEnd)
    {
        Id = id;
        Name = name;
        GerminationTime = germinationTime;
        Description = description;
        SowingStart = sowingStart;
        SowingEnd = sowingEnd;
        HarvestStart = harvestStart;
        HarvestEnd = harvestEnd;
    }
}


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
    public DateTime SowingStart { get; set; }
    public DateTime SowingEnd { get; set; }
    public DateTime HarvestStart { get; set; }
    public DateTime HarvestEnd { get; set; }
    public VegetableModel() { }
    public VegetableModel(long id, string name, int germinationTime, string description, DateTime sowingStart, DateTime sowingEnd, DateTime harvestStart, DateTime harvestEnd)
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


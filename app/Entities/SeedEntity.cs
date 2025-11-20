using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Entities;

public class SeedEntity// : IEquatable<SeedEntity>
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public float Quantity { get; set; }
    public int GerminationTime { get; set; }
    public string Description { get; set; } = string.Empty;
    public int? VegetableId { get; set; }

    //public VegetableEntity? Vegetable { get; set; }
    
    public DateTimeOffset ExpiryDate { get; set; }

    //public override bool Equals(object? obj)
    //{
    //    if (ReferenceEquals(obj, null)) return false;
    //    if (ReferenceEquals(obj, this)) return true;
    //    if (GetType() != obj.GetType()) return false;
    //    return Equals(obj as SeedEntity);
    //}
    //public override int GetHashCode()
    //{
    //    return Id.GetHashCode();
    //}
    //public bool Equals(SeedEntity? other)
    //{
    //    return Id == other?.Id;
    //}
}
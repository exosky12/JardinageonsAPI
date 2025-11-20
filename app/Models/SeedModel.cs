namespace Models
{
    public class SeedModel
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public float Quantity { get; set; }
        public int GerminationTime { get; set; }
        public string Description { get; set; } = string.Empty;
        public long? VegetableId { get; set; }
        public DateTimeOffset ExpiryDate { get; set; } = DateTimeOffset.UtcNow;

        public SeedModel() { }

        public SeedModel(long id, string name, float quantity, int germinationTime, string description, long? vegetableId, DateTimeOffset expiryDate)
        {
            Id = id;
            Name = name;
            Quantity = quantity;
            GerminationTime = germinationTime;
            Description = description;
            VegetableId = vegetableId;
            ExpiryDate = expiryDate;
        }
    }
}

namespace Models
{
    public class GardenModel
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        
        public string Canvas_JSON { get; set; } = string.Empty;

        public GardenModel() { }

        public GardenModel(long id, string name,string canvas_JSON)
        {
            Id = id;
            Name = name;
            Canvas_JSON = canvas_JSON;
        }
    }
}
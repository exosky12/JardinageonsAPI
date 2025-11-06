namespace Models
{
	public class AdviceModel
	{
		public long Id { get; set; }
		public string Month { get; set; } = string.Empty;
		public string Titre { get; set; } = string.Empty;
		public string Advice { get; set; } = string.Empty;

		public AdviceModel() { }

		public AdviceModel(long id, string name, string type, string advice)
		{
			Id = id;
			Month = name;
			Titre = type;
			Advice = advice;
			
		}
	}
}
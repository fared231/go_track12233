namespace go_track12233.Models
{
	public class Company
	{
		public int CompanyId { get; set; }
		public string CompanyName { get; set; }
		public string Specialization { get; set; }
		public string ContactNumber { get; set; }
		public string Location { get; set; }
		public string Address { get; set; }
		public DateTime CreatedAt { get; set; }
		public string Notes { get; set; }

		public ICollection<Visit> Visits { get; set; }
		public ICollection<Delivery> Deliveries { get; set; }
	}
}

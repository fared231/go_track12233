namespace go_track12233.Models
{
	public class Delivery
	{
		public int DeliveryId { get; set; }
		public int TaskId { get; set; }
		public int SalesmanId { get; set; }
		public int CompanyId { get; set; }
		public string ProductsDelivered { get; set; }
		public DateTime? DeliveryDate { get; set; }
		public string DeliveryStatus { get; set; }
		public string DeliveryNotes { get; set; }
		public string CompletionReport { get; set; }
		public DateTime CreatedAt { get; set; }
		public DateTime UpdatedAt { get; set; }

		public Task Task { get; set; }
		public Salesman Salesman { get; set; }
		public Company Company { get; set; }
	}
}

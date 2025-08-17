namespace go_track12233.Models
{
	public class Task
	{
		public int TaskId { get; set; }
		public int ReportId { get; set; }
		public int SalesmanId { get; set; }
		public string TaskDescription { get; set; }
		public DateTime? Deadline { get; set; }
		public string Priority { get; set; }
		public string Status { get; set; }
		public string CompletionNotes { get; set; }
		public DateTime? CompletedAt { get; set; }
		public DateTime CreatedAt { get; set; }

		public MeetingReport MeetingReport { get; set; }
		public Salesman Salesman { get; set; }
		public ICollection<Delivery> Deliveries { get; set; }
	}
}

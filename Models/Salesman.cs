namespace go_track12233.Models
{
	public class Salesman
	{
		public int SalesmanId { get; set; }
		public int UserId { get; set; }
		public string Territory { get; set; }
		public string ContactInfo { get; set; }

		public User User { get; set; }
		public ICollection<MeetingReport> MeetingReports { get; set; }
		public ICollection<Task> Tasks { get; set; }
		public ICollection<Delivery> Deliveries { get; set; }
	}
}

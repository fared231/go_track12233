namespace go_track12233.Models
{
	public class MeetingReport
	{
		public int ReportId { get; set; }
		public int MeetingId { get; set; }
		public string ExtractedPoints { get; set; }
		public string ActionItems { get; set; }
		public string Deadlines { get; set; }
		public string PdfFilePath { get; set; }
		public DateTime GeneratedAt { get; set; }
		public string ReportStatus { get; set; }
		public int? AdminId { get; set; }
		public int? SalesmanId { get; set; }

		public Meeting Meeting { get; set; }
		public Admin Admin { get; set; }
		public Salesman Salesman { get; set; }
		public ICollection<Task> Tasks { get; set; }
	}
}

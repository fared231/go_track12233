namespace go_track12233.Models
{
	public class Meeting
	{
		public int MeetingId { get; set; }
		public int VisitId { get; set; }
		public int ProjectAdminId { get; set; }
		public string MeetingTitle { get; set; }
		public DateTime MeetingDate { get; set; }
		public TimeSpan StartTime { get; set; }
		public TimeSpan? EndTime { get; set; }
		public string AudioFilePath { get; set; }
		public string Transcript { get; set; }
		public string Status { get; set; }
		public DateTime CreatedAt { get; set; }

		public Visit Visit { get; set; }
		public ProjectAdministrator ProjectAdministrator { get; set; }
		public MeetingReport MeetingReport { get; set; }
	}
}

namespace go_track12233.Models
{
	public class Admin
	{
		public int AdminId { get; set; }
		public int UserId { get; set; }
		public string AdminLevel { get; set; }
		public DateTime? LastLogin { get; set; }

		public User User { get; set; }
		public ICollection<MeetingReport> MeetingReports { get; set; }
	}
}

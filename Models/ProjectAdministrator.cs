namespace go_track12233.Models
{
	public class ProjectAdministrator
	{
		public int ProjectAdminId { get; set; }
		public int UserId { get; set; }
		public string Location { get; set; }
		public string Specialization { get; set; }

		public User User { get; set; }
		public ICollection<Visit> Visits { get; set; }
		public ICollection<Meeting> Meetings { get; set; }
	}
}

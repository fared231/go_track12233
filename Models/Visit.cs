namespace go_track12233.Models
{
	public class Visit
	{
		public int VisitId { get; set; }
		public int ProjectAdminId { get; set; }
		public int CompanyId { get; set; }
		public string VisitName { get; set; }
		public DateTime VisitDate { get; set; }
		public TimeSpan VisitTime { get; set; }
		public string Location { get; set; }
		public string Notes { get; set; }
		public string Status { get; set; }
		public DateTime CreatedAt { get; set; }

		public ProjectAdministrator ProjectAdministrator { get; set; }
		public Company Company { get; set; }
		public ICollection<Meeting> Meetings { get; set; }
	}
}

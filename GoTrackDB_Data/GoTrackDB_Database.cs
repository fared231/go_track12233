using go_track12233.Models;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace go_track12233.GoTrackDB_Data
{
	public class GoTrackDB_Database 	: DbContext
	{
		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			optionsBuilder.UseSqlServer("DataSource=LEVASCH-STD041;InitialCatalog=GoTrackDB;IntegratedSecurity=True;Encrypt=False");
		}
		public DbSet<User> Users { get; set; }
		public DbSet<Admin> Admins { get; set; }
		public DbSet<Company> Companys { get; set; }
		public DbSet<Delivery> Deliveryes { get; set; }
		public DbSet<Meeting> Meeting { get; set; }
		public DbSet<MeetingReport> MeetingReport { get; set; }
		public DbSet<ProjectAdministrator> ProjectAdministrators { get; set; }
		public DbSet<Salesman> Salesman { get; set; }
		public DbSet<Models.Task> Tasks { get; set; }
		public DbSet<Visit> Visits { get; set; }

	}
}

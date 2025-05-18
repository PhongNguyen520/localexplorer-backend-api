 namespace LocalExplorer.Repositories.Entities
{
	public class Schedule : BaseEntity
	{
		public string Name { get; set; }
		public string Description { get; set; }
		public DateTime StartDate { get; set; }
		public DateTime EndDate { get; set; }
		public double Budget { get; set; }
		public string Vehicle { get; set; }
		public string Destination { get; set; }
		public int MemberNumber { get; set; }
		public string Accommodation { get; set; }
		public string Status { get; set; }
		public Guid UserId { get; set; }
		public virtual User User { get; set; }
		public virtual ICollection<Day> Days { get; set; }
	}
}

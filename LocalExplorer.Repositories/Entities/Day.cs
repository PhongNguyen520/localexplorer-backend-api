 namespace LocalExplorer.Repositories.Entities
{
	public class Day : BaseEntity
	{
		public string Title { get; set; }
		public DateTime DateTime { get; set; }
		public int DayNumber { get; set; }
		public string? Note { get; set; }
		public Status Status { get; set; }
		public Guid ScheduleId { get; set; }
		public virtual Schedule Schedule { get; set; }
		public virtual ICollection<Activity> Activities { get; set; }
	}
}

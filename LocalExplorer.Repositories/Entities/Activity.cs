namespace LocalExplorer.Repositories.Entities
{
	public class Activity : BaseEntity
	{
		public TimeOnly Timeline { get; set; }
		public string? Description { get; set; }
		public string? Note { get; set; }
		public string Status { get; set; }
		public Guid? BusinessId { get; set; }
		public Guid DayId { get; set; }
		public virtual Day Day { get; set; }
		public Guid ActivityTypeId { get; set; }
		public virtual ActivityType ActivityType { get; set; }
	}
}

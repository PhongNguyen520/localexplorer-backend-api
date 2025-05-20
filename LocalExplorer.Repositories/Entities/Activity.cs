namespace LocalExplorer.Repositories.Entities
{
	public class Activity : BaseEntity
	{
		public TimeOnly Timeline { get; set; }
		public string? Description { get; set; }
		public double? Cost { get; set; }
		public string? Note { get; set; }
		public string Status { get; set; }
		public Guid? BusinessId { get; set; }
		public Guid DayId { get; set; }
		public Day Day { get; set; }
		public Guid ActivityTypeId { get; set; }
		public ActivityType ActivityType { get; set; }
	}
}

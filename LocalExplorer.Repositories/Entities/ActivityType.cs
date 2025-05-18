namespace LocalExplorer.Repositories.Entities
{
	public class ActivityType : BaseEntity
	{
		public string Name { get; set; }
		public string Description { get; set; }
		public Status Status { get; set; }
		public virtual ICollection<Activity> Activities { get; set;} = new List<Activity>();
	}
}

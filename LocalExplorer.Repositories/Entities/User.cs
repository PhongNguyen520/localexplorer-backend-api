namespace LocalExplorer.Repositories.Entities
{
	public class User : IdentityUser<Guid>
	{
		public string FirstName { get; set; }
		public string LastName { get; set; }
		public DateTime DOB { get; set; }
		public GenderEnum Gender { get; set; }
		public string? Avatar { get; set; }
		public UserStatus Status { get; set; }
		public int ScheduleCount { get; set; }
		public string? LastUpdatedBy { get; set; }
		public string? DeletedBy { get; set; }
		public DateTimeOffset CreatedTime { get; set; }
		public DateTimeOffset LastUpdatedTime { get; set; }
		public DateTimeOffset? DeletedTime { get; set; }
		public virtual ICollection<Transaction> Transactions { get; set; }
		public virtual ICollection<Feedback> Feedbacks { get; set; }
		public virtual ICollection<Collection> Collections { get; set; }
		public virtual ICollection<Business> Businesses { get; set; }
		public virtual ICollection<Notification> Notifications { get; set; }
		public virtual ICollection<Schedule> Schedules { get; set; }
		public virtual ICollection<Report> Reports { get; set; }
	}
}

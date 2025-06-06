namespace LocalExplorer.Repositories.Entities
{
	public class Business : BaseEntity
	{
		public string Name { get; set; }
		public string Introduction { get; set; }
		public string Description { get; set; }
		public string? Logo { get; set; }
		public string? Background { get; set; }
		public int? FavoriteCount { get; set; }
		public string? Website { get; set; }
		public string? Hightlight { get; set; }
		public TimeOnly OpenTime { get; set; }
		public TimeOnly CloseTime { get; set; }
		public double? Cost { get; set; }
		public float AvgRating { get; set; }
		public int TotalFeedback { get; set; }
		public DateTimeOffset ExpiredTime { get; set; }
		public string Status { get; set; }
		public Guid UserId { get; set; }
		public virtual User User { get; set; }
		public virtual Location Location { get; set; }
		public Guid PricingPlanId { get; set; }
		public virtual PricingPlan PricingPlan { get; set; }
		public virtual ICollection<BusinessImage> Images { get; set; }
		public virtual ICollection<BusinessService> BusinessServices { get; set; }
		public virtual ICollection<Event> Events { get; set; }
		public virtual ICollection<Service> Services { get; set; }
		public virtual ICollection<Feedback> Feedbacks { get; set; }
		public virtual ICollection<Bookmark> Bookmarks { get; set; }
		public virtual ICollection<Report> Reports { get; set; }
	}
}

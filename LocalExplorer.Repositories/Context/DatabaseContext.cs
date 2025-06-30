namespace LocalExplorer.Repositories.Context
{
	public class DatabaseContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>
	{
		public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options) { }

		#region Entities
		public virtual DbSet<Activity> Activities { get; set; }
		public virtual DbSet<ActivityType> ActivitiesType { get; set; }
		public virtual DbSet<Bookmark> Bookmarks { get; set; }
		public virtual DbSet<Business> Businesses { get; set; }
		public virtual DbSet<BusinessImage> BusinessImages { get; set; }
		public virtual DbSet<BusinessService> BusinessServices { get; set; }
		public virtual DbSet<Collection> Collections { get; set; }
		public virtual DbSet<Day> Days { get; set; }
		public virtual DbSet<Event> Events { get; set; }
		public virtual DbSet<Feedback> Feedbacks { get; set; }
		public virtual DbSet<FeedbackImage> FeedbackImages { get; set; }
		public virtual DbSet<Location> Locations { get; set; }
		public virtual DbSet<Notification> Notifications { get; set; }
		public virtual DbSet<Report> Reports { get; set; }
		public virtual DbSet<PricingPlan> PricingPlans { get; set; }
		public virtual DbSet<Schedule> Schedules { get; set; }
		public virtual DbSet<Service> Services { get; set; }
		public virtual DbSet<ServiceType> ServiceTypes { get; set; }
		public virtual DbSet<Transaction> Transactions { get; set; }
		public virtual DbSet<User> Users { get; set; }
		#endregion

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);

			#region Remove the AspNet prefix
			foreach (var entityType in modelBuilder.Model.GetEntityTypes())
			{
				var tableName = entityType.GetTableName();
				if (tableName.StartsWith("AspNet"))
				{
					entityType.SetTableName(tableName.Substring(6));
				}
			}
			#endregion

			#region Entity configuration
			modelBuilder.ApplyConfiguration(new ActivityConfig());
			modelBuilder.ApplyConfiguration(new ActivityTypeConfig());
			modelBuilder.ApplyConfiguration(new BookmarkConfig());
			modelBuilder.ApplyConfiguration(new BusinessConfig());
			modelBuilder.ApplyConfiguration(new BusinessImageConfig());
			modelBuilder.ApplyConfiguration(new BusinessServiceConfig());
			modelBuilder.ApplyConfiguration(new CollectionConfig());
			modelBuilder.ApplyConfiguration(new DayConfig());
			modelBuilder.ApplyConfiguration(new EventConfig());
			modelBuilder.ApplyConfiguration(new FeedbackConfig());
			modelBuilder.ApplyConfiguration(new FeedbackImageConfig());
			modelBuilder.ApplyConfiguration(new LocationConfig());
			modelBuilder.ApplyConfiguration(new NotificationConfig());
			modelBuilder.ApplyConfiguration(new ReportConfig());
			modelBuilder.ApplyConfiguration(new PricingPlanConfig());
			modelBuilder.ApplyConfiguration(new ScheduleConfig());
			modelBuilder.ApplyConfiguration(new ServiceConfig());
			modelBuilder.ApplyConfiguration(new ServiceTypeConfig());
			modelBuilder.ApplyConfiguration(new TransactionConfig());
			modelBuilder.ApplyConfiguration(new UserConfig());
			modelBuilder.Entity<IdentityRole<Guid>>().ToTable("Roles");
			#endregion

			#region Seed Data
			ActivityTypeSeed.Seed(modelBuilder);
			AdminAccountSeed.Seed(modelBuilder);
			BusinessSeed.Seed(modelBuilder);
			PricingPlanSeed.Seed(modelBuilder);
			RoleSeed.Seed(modelBuilder);
			ScheduleSeed.Seed(modelBuilder);
			ServiceTypeSeed.Seed(modelBuilder);
			BigDataSeed.Seed(modelBuilder);
			#endregion
		}
	}
}

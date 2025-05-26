using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalExplorer.Core.Base
{
	public abstract class BaseEntity
	{
		protected BaseEntity()
		{
			Id = Guid.NewGuid();
			var vietnamTimeZone = TimeSpan.FromHours(7);

			CreatedTime = DateTimeOffset.UtcNow.ToOffset(vietnamTimeZone);
			LastUpdatedTime = DateTimeOffset.UtcNow.ToOffset(vietnamTimeZone);
		}

		public Guid Id { get; set; }
		public string? LastUpdatedBy { get; set; }
		public string? DeletedBy { get; set; }
		public DateTimeOffset CreatedTime { get; set; }
		public DateTimeOffset LastUpdatedTime { get; set; }
		public DateTimeOffset? DeletedTime { get; set; }
	}
}

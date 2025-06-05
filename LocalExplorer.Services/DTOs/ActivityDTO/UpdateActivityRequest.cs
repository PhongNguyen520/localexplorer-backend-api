using LocalExplorer.Core.Utils;
using System.Text.Json.Serialization;

namespace LocalExplorer.Services.DTOs.ActivityDTO
{
	public class UpdateActivityRequest
	{
		public Guid Id { get; set; }
		public TimeOnly Timeline { get; set; }
		public string Description { get; set; } = string.Empty;
		public string Note { get; set; } = string.Empty;
		public Guid? BusinessId { get; set; }
		public Guid ActivityTypeId { get; set; }
	}
}

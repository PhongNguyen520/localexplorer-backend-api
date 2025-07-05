using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalExplorer.Services.DTOs.DashboardDTO.UserManageDTO
{
	public class UserInfoDTO
	{
		public Guid Id { get; set; }
		public string? Avatar { get; set; }
		public string FullName { get; set; }
		public string Email { get; set; }
		public bool EmailConfirmed { get; set; }
		public string PhoneNumber { get; set; }
		public bool IsVerify { get; set; }
		public int? Age { get; set; }
		public string Gender { get; set; }
		public bool TwoFactorEnabled { get; set; }
		public int AccessFailedCount { get; set; }
		public int ScheduleCount { get; set; }
		public DateTimeOffset? LastUpdated { get; set; }
		public string Status { get; set; }
	}
}

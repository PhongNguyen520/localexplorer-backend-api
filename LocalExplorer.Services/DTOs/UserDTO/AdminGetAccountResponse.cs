using System;
using System.Collections.Generic;
namespace LocalExplorer.Services.DTOs.UserDTO
{
	public class AdminGetAccountResponse
	{
		public Guid Id { get; set; }
		public string FullName { get; set; } = string.Empty;
		public string? Avatar { get; set; }
		public string PhoneNumber { get; set; }
		public string Email { get; set; }
		public string Role { get; set; }
		public string Status { get; set; }
		public string CreateDate { get; set; }
	}
}

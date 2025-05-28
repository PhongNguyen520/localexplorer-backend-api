using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalExplorer.Services.DTOs.AuthenDTO
{
	public class ResetPasswordRequest
	{
		public required string Token { get; set; }

		public required string Email { get; set; }

		public required string NewPassword { get; set; }
	}
}

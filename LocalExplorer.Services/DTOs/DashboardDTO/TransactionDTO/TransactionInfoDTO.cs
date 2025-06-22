using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalExplorer.Services.DTOs.DashboardDTO.TransactionDTO
{
	public class TransactionInfoDTO
	{
		public Guid Id { get; set; }
		public long OrderCode { get; set; }
		public string? Type { get; set; }
		public string UserName { get; set; }
		public string Avatar { get; set; }
		public double Amount { get; set; }
		public string Description { get; set; }
		public string? CheckoutUrl { get; set; }
		public string? ReturnMessage { get; set; }
		public DateTimeOffset? PaidAt { get; set; }
		public string Status { get; set; }
		public string Currency { get; set; } 
	}
}

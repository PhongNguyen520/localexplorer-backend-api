using LocalExplorer.Services.DTOs.DashboardDTO.Base;
using LocalExplorer.Services.DTOs.DashboardDTO.TransactionDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalExplorer.Services.DTOs.DashboardDTO
{
	public class TransactionManageResponse
	{
		public StatsDTO Stats { get; set; }
		public BasePaginatedList<TransactionInfoDTO>? Transactions { get; set; }
		
	}
}

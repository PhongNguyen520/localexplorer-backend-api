using LocalExplorer.Core.Enums;
using LocalExplorer.Services.DTOs.DashboardDTO.Base;
using LocalExplorer.Services.DTOs.DashboardDTO.UserManageDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalExplorer.Services.DTOs.DashboardDTO
{
	public class UserMangeResponse
	{
		public StatsDTO Stats { get; set; }
		public BasePaginatedList<UserInfoDTO>? Users { get; set; }
	}
}

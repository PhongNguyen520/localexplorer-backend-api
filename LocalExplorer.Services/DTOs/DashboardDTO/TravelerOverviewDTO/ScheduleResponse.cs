using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalExplorer.Services.DTOs.DashboardDTO.TravelerOverviewDTO
{
    public class ScheduleResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public string Duration { get; set; }
        public string DayToGo { get; set; }
        public double Budget { get; set; }
        public string Vehicle { get; set; }
        public string Destination { get; set; }
        public int MemberNumber { get; set; }
        public string Accommodation { get; set; }
        public string Status { get; set; }
    }
}

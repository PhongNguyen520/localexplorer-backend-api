using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalExplorer.Services.DTOs.DashboardDTO.TravelerOverviewDTO
{
    public class EventResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Image { get; set; }
        public string Status { get; set; }
        public BusinessEventDTO Business { get; set; }
    }

    public class BusinessEventDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string? Logo { get; set; }
    }
}

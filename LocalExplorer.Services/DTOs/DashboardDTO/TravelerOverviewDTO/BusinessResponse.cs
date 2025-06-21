using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalExplorer.Services.DTOs.DashboardDTO.TravelerOverviewDTO
{
    public class BusinessResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Introduction { get; set; }
        public string Description { get; set; }
        public string? Logo { get; set; }
        public string? Background { get; set; }
        public int? FavoriteCount { get; set; }
        public TimeOnly OpenTime { get; set; }
        public TimeOnly CloseTime { get; set; }
        public float AvgRating { get; set; }
        public int TotalFeedback { get; set; }
        public string Status { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalExplorer.Services.DTOs.DashboardDTO.Base
{
    public class StatsDTO
    {
        public StatItemDTO CartOne { get; set; }
        public StatItemDTO CartTwo { get; set; }
        public StatItemDTO CartThree { get; set; }
        public StatItemDTO CartFour { get; set; }
    }
}

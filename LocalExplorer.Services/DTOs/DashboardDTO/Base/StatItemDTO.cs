using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalExplorer.Services.DTOs.DashboardDTO.Base
{
    public class StatItemDTO
    {
        public int Value { get; set; }
        public string Change { get; set; }
        public string Trend { get; set; }
        public int Difference { get; set; }
    }
}

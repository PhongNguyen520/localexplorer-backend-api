using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalExplorer.Services.DTOs.EventDTO
{
	public class CreateEventRequest
	{
		public string Name { get; set; }
		public string Description { get; set; }
		public DateTime StartDate { get; set; }
		public DateTime EndDate { get; set; }
		public IFormFile Image { get; set; }
		public Guid BusinessId { get; set; }
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalExplorer.Services.DTOs.BusinessServiceDTO
{
	public class UpdateServiceRequest
	{
		public Guid Id { get; set; }
		public string Name { get; set; }
		public string Description { get; set; }
		public double Price { get; set; }
		public float Discount { get; set; }
		public bool Availability { get; set; }
		public TimeOnly Duration { get; set; }
		public string Inclusions { get; set; }
		public string Exclustions { get; set; }
		public string Condition { get; set; }
		public string Status { get; set; }
	}
}

using LocalExplorer.Services.DTOs.ActivityDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalExplorer.Services.Services
{
	public class ActivityTypeService : IActivityTypeService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;

		public ActivityTypeService(IUnitOfWork unitOfWork, IMapper mapper)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
		}

		public async Task<List<GetActivityTypeResponse>> GetListActivityType()
		{
			var result = await _unitOfWork.GetRepository<ActivityType>().Entities.Where(s => s.Status == Status.Active.ToString()).ToListAsync();

			return _mapper.Map<List<GetActivityTypeResponse>>(result);
		}
	}
}

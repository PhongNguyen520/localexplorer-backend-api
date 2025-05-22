using LocalExplorer.Services.DTOs.ServiceTypeDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalExplorer.Services.Services
{
	public class ServiceTypeService : IServiceTypeService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;

		public ServiceTypeService(IUnitOfWork unitOfWork, IMapper mapper)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
		}

		public async Task<List<ServiceResponse>> GetServiceTypeList()
		{
			var result = await _unitOfWork.GetRepository<ServiceType>().Entities.Where(s => s.Status == Status.Active.ToString()).ToListAsync();
			return _mapper.Map<List<ServiceResponse>>(result);
		}

		public async Task<List<ServiceResponse>> AdminGetServiceTypeList()
		{
			var result = await _unitOfWork.GetRepository<ServiceType>().GetAllAsync();
			return _mapper.Map<List<ServiceResponse>>(result);
		}

		public async Task<ServiceResponse> CreateServiceType(CreateServiceRequest request)
		{
			_unitOfWork.BeginTransaction();
			try
			{
				var isExisted = await _unitOfWork.GetRepository<ServiceType>().Entities.AnyAsync(s => s.Name.ToLower() == request.Name.ToLower());

				if (isExisted)
				{
					throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageServiceTypeExisted);
				}

				var result = _mapper.Map<ServiceType>(request);
				result.Status = Status.Active.ToString();

				await _unitOfWork.GetRepository<ServiceType>().InsertAsync(result);
				await _unitOfWork.SaveAsync();
				_unitOfWork.CommitTransaction();
				return _mapper.Map<ServiceResponse>(result);
			}
			catch
			{
				_unitOfWork.RollBack();
				throw;
			}
		}
	}
}

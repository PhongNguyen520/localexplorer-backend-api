using LocalExplorer.Core.Base;
using LocalExplorer.Core.Store;
using LocalExplorer.Services.DTOs.ServiceTypeDTO;
using LocalExplorer.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace LocalExplorer.Api.Controllers
{
	[Route("api/service-type")]
	[ApiController]
	public class ServiceTypeController : ControllerBase
	{
		private readonly IServiceTypeService _serviceTypeService;
		private readonly ILogger<ServiceTypeController> _logger;

		public ServiceTypeController(IServiceTypeService serviceTypeService, ILogger<ServiceTypeController> logger)
		{
			_serviceTypeService = serviceTypeService;
			_logger = logger;
		}

		[HttpGet("get-all")]
		public async Task<ActionResult<BaseResponse<List<ServiceResponse>>>> GetAll()
		{
			var result = await _serviceTypeService.GetServiceTypeList();
			return BaseResponse<List<ServiceResponse>>.OkResponse(result, SuccessMessages.SuccessMessageTaskCompleted);
		}

		[HttpGet("admin-get-all")]
		[Authorize(Roles = "Admin")]
		public async Task<ActionResult<BaseResponse<List<ServiceResponse>>>> AdminGetAll()
		{
			var result = await _serviceTypeService.AdminGetServiceTypeList();
			return BaseResponse<List<ServiceResponse>>.OkResponse(result, SuccessMessages.SuccessMessageTaskCompleted);
		}

		[HttpPost("create")]
		[Authorize(Roles = "Admin")]
		public async Task<ActionResult<BaseResponse<ServiceResponse>>> CreateServiceType(CreateServiceRequest request)
		{
			try
			{
				var result = await _serviceTypeService.CreateServiceType(request);
				return BaseResponse<ServiceResponse>.OkResponse(result, SuccessMessages.SuccessMessageTaskCompleted);
			}
			catch (BaseException ex)
			{
				_logger.LogError(ex.ErrorCode, ex.ErrorMessage);
				return BadRequest(BaseResponse<ServiceResponse>.FailResponse(ex.ErrorMessage.ToString()));
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, ErrorMessages.ErrorMessageDataRetrievel);
				return StatusCode(500, BaseResponse<ServiceResponse>.FailResponse(ex.Message, HttpStatusCode.InternalServerError));
			}
		}
	}
}

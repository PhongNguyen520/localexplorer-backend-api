using LocalExplorer.Core.Base;
using LocalExplorer.Core.Store;
using LocalExplorer.Services.DTOs.BusinessServiceDTO;
using LocalExplorer.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace LocalExplorer.Api.Controllers
{
	[Authorize(Roles = "Business")]
	[Route("api/business-service")]
	[ApiController]
	public class BusinessServiceController : ControllerBase
	{
		private readonly IServiceBusinessService _serviceBusinessService;
		private readonly ILogger<BusinessServiceController> _logger;

		public BusinessServiceController(IServiceBusinessService serviceBusinessService, ILogger<BusinessServiceController> logger)
		{
			_serviceBusinessService = serviceBusinessService;
			_logger = logger;
		}

		[HttpPost("create")]
		public async Task<ActionResult<BaseResponse<string>>> CreateBusinessService(CreateServiceRequest request)
		{
			try
			{
				var result = await _serviceBusinessService.CreateBusinessService(request);
				return BaseResponse<string>.OkResponse(HttpStatusCode.Created, null, result);
			}
			catch (BaseException ex)
			{
				_logger.LogError(ex.ErrorCode, ex.ErrorMessage);
				return BadRequest(BaseResponse<string>.FailResponse(ex.ErrorMessage.ToString()));
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, ErrorMessages.ErrorMessageDataRetrievel);
				return StatusCode(500, BaseResponse<string>.FailResponse(ex.Message, HttpStatusCode.InternalServerError));
			}
		}

		[HttpPut("update")]
		public async Task<ActionResult<BaseResponse<string>>> UpdateBusinessService(UpdateServiceRequest request)
		{
			try
			{
				var result = await _serviceBusinessService.UpdateBusinessService(request);
				return BaseResponse<string>.OkResponse(result);
			}
			catch (BaseException ex)
			{
				_logger.LogError(ex.ErrorCode, ex.ErrorMessage);
				return BadRequest(BaseResponse<string>.FailResponse(ex.ErrorMessage.ToString()));
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, ErrorMessages.ErrorMessageDataRetrievel);
				return StatusCode(500, BaseResponse<string>.FailResponse(ex.Message, HttpStatusCode.InternalServerError));
			}
		}

		[HttpDelete("{id}")]
		public async Task<ActionResult<BaseResponse<string>>> DeleteBusinessService(Guid id)
		{
			try
			{
				var result = await _serviceBusinessService.DeleteBusinessService(id);
				return BaseResponse<string>.OkResponse(result);
			}
			catch (BaseException ex)
			{
				_logger.LogError(ex.ErrorCode, ex.ErrorMessage);
				return BadRequest(BaseResponse<string>.FailResponse(ex.ErrorMessage.ToString()));
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, ErrorMessages.ErrorMessageDataRetrievel);
				return StatusCode(500, BaseResponse<string>.FailResponse(ex.Message, HttpStatusCode.InternalServerError));
			}
		}
	}
}

using LocalExplorer.Core.Base;
using LocalExplorer.Core.Store;
using LocalExplorer.Services.DTOs.BusinessDTO;
using LocalExplorer.Services.DTOs.DashboardDTO;
using LocalExplorer.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace LocalExplorer.Api.Controllers
{
	[Route("api/dashboard")]
	[ApiController]
	public class DashboardController : ControllerBase
	{
		private readonly IDashboardService _dashboardService;
		private readonly ILogger<DashboardController> _logger;

		public DashboardController(IDashboardService dashboardService, ILogger<DashboardController> logger)
		{
			_dashboardService = dashboardService;
			_logger = logger;
		}

		[Authorize(Roles = "Business")]
		[HttpGet("business-overview")]
		public async Task<ActionResult<BaseResponse<BusinessDashboardResponse>>> GetBusinessDashboard()
		{
			try
			{
				var result = await _dashboardService.GetBusinessDashboard();
				return BaseResponse<BusinessDashboardResponse>.OkResponse(result, SuccessMessages.SuccessMessageTaskCompleted);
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


		[Authorize(Roles = "Traveler")]
		[HttpGet("traveler-overview")]
		public async Task<ActionResult<BaseResponse<TravelerOverviewResponse>>> GetTravelerOverviewData()
		{
			try
			{
				var result = await _dashboardService.GetTravelerOverview();
				return BaseResponse<TravelerOverviewResponse>.OkResponse(result, SuccessMessages.SuccessMessageTaskCompleted);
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



		[Authorize(Roles = "Admin")]
		[HttpGet("admin-overview")]
		public async Task<ActionResult<BaseResponse<AdminOverviewResponse>>> GetAdminOverviewData()
		{
			try
			{
				var result = await _dashboardService.GetAdminOverview();
				return BaseResponse<AdminOverviewResponse>.OkResponse(result, SuccessMessages.SuccessMessageTaskCompleted);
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

		[Authorize(Roles = "Admin")]
		[HttpGet("user-manage")]
		public async Task<ActionResult<BaseResponse<UserMangeResponse>>> GetUserManageData([FromQuery] GetUserManageRequest request)
		{
			try
			{
				var result = await _dashboardService.GetUserManageData(request);
				return BaseResponse<UserMangeResponse>.OkResponse(result, SuccessMessages.SuccessMessageTaskCompleted);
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



		[Authorize(Roles = "Admin")]
		[HttpGet("business-manage")]
		public async Task<ActionResult<BaseResponse<BusinessManageResponse>>> GetBusinessManageData([FromQuery] GetBusinessManageRequest request)
		{
			try
			{
				var result = await _dashboardService.GetBusinessManageData(request);
				return BaseResponse<BusinessManageResponse>.OkResponse(result, SuccessMessages.SuccessMessageTaskCompleted);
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


		[Authorize(Roles = "Admin")]
		[HttpGet("event-manage")]
		public async Task<ActionResult<BaseResponse<EventManageResponse>>> GetEventManageData([FromQuery] GetEventManageRequest request)
		{
			try
			{
				var result = await _dashboardService.GetEventManageData(request);
				return BaseResponse<EventManageResponse>.OkResponse(result, SuccessMessages.SuccessMessageTaskCompleted);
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

		[Authorize(Roles = "Admin")]
		[HttpGet("transaction-manage")]
		public async Task<ActionResult<BaseResponse<TransactionManageResponse>>> GetTransactionManageData([FromQuery] GetTransactionManageRequest request)
		{
			try
			{
				var result = await _dashboardService.GetTransactionManageData(request);
				return BaseResponse<TransactionManageResponse>.OkResponse(result, SuccessMessages.SuccessMessageTaskCompleted);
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

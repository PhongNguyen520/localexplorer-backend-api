using LocalExplorer.Core.Base;
using LocalExplorer.Core.Store;
using LocalExplorer.Services.DTOs.NotificationDTO;
using LocalExplorer.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace LocalExplorer.Api.Controllers
{
	[Authorize]
	[Route("api/notification")]
	[ApiController]
	public class NotificationController : ControllerBase
	{
		private readonly INotificationService _notificationService;
		private readonly ILogger<NotificationController> _logger;

		public NotificationController(INotificationService notificationService, ILogger<NotificationController> logger)
		{
			_notificationService = notificationService;
			_logger = logger;
		}

		[HttpPost("create")]
		public async Task<ActionResult<BaseResponse<string>>> CreateNotification(CreateNotificationRequest request)
		{
			try
			{
				var result = await _notificationService.CreateNotification(request);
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

		[HttpGet("get-list")]
		public async Task<ActionResult<BaseResponse<BasePaginatedList<GetNotificationResponse>>>> GetAllNotification(int intdex = 1, int pageSize = 10)
		{
			try
			{
				var result = await _notificationService.GetListNotification(intdex, pageSize);
				return BaseResponse<BasePaginatedList<GetNotificationResponse>>.OkResponse(result, SuccessMessages.SuccessMessageTaskCompleted);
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

		[HttpGet("{id}/detail")]
		public async Task<ActionResult<BaseResponse<GetNotificationResponse>>> GetNotificationDetail(Guid id)
		{
			try
			{
				var result = await _notificationService.GetNotificationDetail(id);
				return BaseResponse<GetNotificationResponse>.OkResponse(result, SuccessMessages.SuccessMessageTaskCompleted);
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
		public async Task<ActionResult<BaseResponse<string>>> DeleteNotification(Guid id)
		{
			try
			{
				var result = await _notificationService.DeleteNotification(id);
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

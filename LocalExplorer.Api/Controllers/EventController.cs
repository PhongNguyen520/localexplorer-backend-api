using LocalExplorer.Core.Base;
using LocalExplorer.Core.Store;
using LocalExplorer.Services.DTOs.EventDTO;
using LocalExplorer.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace LocalExplorer.Api.Controllers
{
	[Authorize(Roles = "Business")]
	[Route("api/event")]
	[ApiController]
	public class EventController : ControllerBase
	{
		private readonly IEventService _eventService;
		private readonly ILogger<EventController> _logger;

		public EventController(IEventService eventService, ILogger<EventController> logger)
		{
			_eventService = eventService;
			_logger = logger;
		}

		[HttpPost("create")]
		public async Task<ActionResult<BaseResponse<string>>> CreateEvent([FromForm] CreateEventRequest request)
		{
			try
			{
				var result = await _eventService.CreateEvent(request);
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
		public async Task<ActionResult<BaseResponse<string>>> UpdateEvent([FromForm] UpdateEventRequest request)
		{
			try
			{
				var result = await _eventService.UpdateEvent(request);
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
		public async Task<ActionResult<BaseResponse<string>>> DeleteEvent(Guid id)
		{
			try
			{
				var result = await _eventService.DeleteEvent(id);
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

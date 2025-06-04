using LocalExplorer.Core.Base;
using LocalExplorer.Core.Store;
using LocalExplorer.Services.DTOs.ScheduleDTO;
using LocalExplorer.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace LocalExplorer.Api.Controllers
{
	[Route("api/schedule")]
	[ApiController]
	public class ScheduleController : ControllerBase
	{
		private readonly IScheduleService _scheduleService;
		private readonly ILogger<ScheduleController> _logger;

		public ScheduleController(IScheduleService scheduleService, ILogger<ScheduleController> logger)
		{
			_scheduleService = scheduleService;
			_logger = logger;
		}

		[HttpPost("create")]
		public async Task<ActionResult<BaseResponse<string>>> CreateSchedule(CreateScheduleRequest request)
		{
			try
			{
				var result = await _scheduleService.CreateSchedule(request);
				return BaseResponse<string>.OkResponse(HttpStatusCode.Created.ToString(), SuccessMessages.SuccessMessageCreate);
			}
			catch (BaseException ex)
			{
				_logger.LogError(ex.ErrorCode, ex.ErrorMessage);
				return BadRequest(BaseResponse<string>.FailResponse(ex.ErrorMessage.ToString()));
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Lỗi xảy ra khi tạo lịch.");
				return StatusCode(500, BaseResponse<string>.FailResponse(ex.Message, HttpStatusCode.InternalServerError));
			}
		}

		/// <summary>
		/// Traveler get their's all schedules. FromQuery type.
		/// </summary>
		/// <returns></returns>
		[HttpGet("get-schedule-history")]
		public async Task<ActionResult<BaseResponse<BasePaginatedList<GetScheduleHistoryResponse>>>> GetListScheduleHistory([FromQuery] int index = 1, [FromQuery] int pageSize = 10)
		{
			try
			{
				var result = await _scheduleService.GetScheduleHistory(index, pageSize);
				return BaseResponse<BasePaginatedList<GetScheduleHistoryResponse>>.OkResponse(result, SuccessMessages.SuccessMessageTaskCompleted);
			}
			catch (BaseException ex)
			{
				_logger.LogError(ex.ErrorCode, ex.ErrorMessage);
				return BadRequest(BaseResponse<string>.FailResponse(ex.ErrorMessage.ToString()));
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Lỗi xảy ra khi tạo lịch.");
				return StatusCode(500, BaseResponse<string>.FailResponse(ex.Message, HttpStatusCode.InternalServerError));
			}
		}

		[HttpGet("{id}/detail")]
		public async Task<ActionResult<BaseResponse<GetScheduleDetailResponse>>> GetScheduleDetail(Guid id)
		{
			try
			{
				var result = await _scheduleService.GetScheduleDetail(id);
				return BaseResponse<GetScheduleDetailResponse>.OkResponse(result, SuccessMessages.SuccessMessageTaskCompleted);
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

		/// <summary>
		/// Hàm này chỉ update thông tin trong bảng Schedule/ nếu Traveler update StatrtDate và EndDate sẽ có khả năng 1 vài Day bị xóa hoặc 1 vài Day trống được tạo
		/// </summary>
		/// <param name="request"></param>
		/// <returns></returns>
		[HttpPut("update")]
		public async Task<ActionResult<BaseResponse<string>>> GetListScheduleHistory(UpdateScheduleRequest request)
		{
			try
			{
				var result = await _scheduleService.UpdateScheduleInformation(request);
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
		public async Task<ActionResult<BaseResponse<string>>> DeleteSchedule(Guid id)
		{
			try
			{
				var result = await _scheduleService.DeleteSchedule(id);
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

using LocalExplorer.Core.Base;
using LocalExplorer.Core.Store;
using LocalExplorer.Services.DTOs.DayDTO;
using LocalExplorer.Services.DTOs.ScheduleDTO;
using LocalExplorer.Services.Interfaces;
using LocalExplorer.Services.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace LocalExplorer.Api.Controllers
{
	[Authorize(Roles = "Traveler")]
	[Route("api/schedule")]
	[ApiController]
	public class ScheduleController : ControllerBase
	{
		private readonly IScheduleService _scheduleService;
		private readonly IAIPlanAnalyzerService _aiPlanAnalyzerService;
		private readonly ILogger<ScheduleController> _logger;

		public ScheduleController(IScheduleService scheduleService, ILogger<ScheduleController> logger, IAIPlanAnalyzerService aiPlanAnalyzerService)
		{
			_scheduleService = scheduleService;
			_logger = logger;
			_aiPlanAnalyzerService = aiPlanAnalyzerService;
		}

		[HttpPost("create")]
		public async Task<ActionResult<BaseResponse<string>>> CreateSchedule(CreateScheduleRequest request)
		{
			try
			{
				var result = await _scheduleService.CreateSchedule(request);
				return BaseResponse<string>.OkResponse(HttpStatusCode.Created, null, result);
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

		[HttpPost("generate-schedule")]
		public async Task<ActionResult<BaseResponse<CreateScheduleRequest>>> GenerateSchedule([FromBody] CreateScheduleByAIRequest request)
		{
			try
			{
				var days = await _aiPlanAnalyzerService.GenerateDaysFromScheduleAsync(request);

				var result = new CreateScheduleRequest
				{
					Name = request.Name,
					Description = request.Description,
					StartDate = request.StartDate,
					EndDate = request.EndDate,
					Budget = request.Budget,
					Vehicle = request.Vehicle,
					Destination = request.Destination,
					MemberNumber = request.MemberNumber,
					Accommodation = request.Accommodation,
					Days = days
				};
				return BaseResponse<CreateScheduleRequest>.OkResponse(result, SuccessMessages.SuccessMessageTaskCompleted);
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
		/// Cập nhật thông tin của bảng Schedule.
		/// </summary>
		/// <param name="request">
		/// Nếu thời gian cập nhật (StartDate/EndDate) thay đổi phạm vi ngày so với lịch trình cũ, một số Day có thể bị xóa hoặc Day trống mới có thể được tạo ra để phù hợp với khoảng thời gian mới.
		/// </param>
		/// <returns>
		/// Chuỗi thông báo thành công nếu cập nhật thành công.
		/// </returns>

		[HttpPut("update")]
		public async Task<ActionResult<BaseResponse<string>>> UpdateScheduleInfor(UpdateScheduleRequest request)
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

		/// <summary>
		/// Cập nhật thông tin của một ngày (Day) và danh sách hoạt động (Activities) trong ngày.
		/// </summary>
		/// <param name="request">
		/// Yêu cầu cập nhật bao gồm:
		/// - Thông tin của Day (Title, Note).
		/// - Danh sách hoạt động cần cập nhật hoặc thêm mới.
		///
		/// <remarks>
		/// Mỗi activity sẽ được xử lý như sau:
		/// - Nếu <c>Id</c> trùng với activity hiện tại => cập nhật.
		/// - Nếu <c>Id == Guid.Empty</c> => thêm mới.
		/// - Nếu activity cũ không nằm trong request => bị đánh dấu là xóa.
		/// </remarks>
		/// 
		/// Lưu ý:
		/// - New Activity: đặt <c>Id = "00000000-0000-0000-0000-000000000000"</c> (tương đương <c>Guid.Empty</c>).
		/// - Delete Activity: không đưa vào danh sách <c>request.Activities</c>.
		/// </param>
		/// <returns>
		/// Chuỗi thông báo thành công sau khi cập nhật.
		/// </returns>
		[HttpPut("update-activities")]
		public async Task<ActionResult<BaseResponse<string>>> UpdateActivitiesInDay(UpdateDayRequest request)
		{
			try
			{
				var result = await _scheduleService.UpdateDayAndActivityInSchedule(request);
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

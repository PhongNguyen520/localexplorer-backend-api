using LocalExplorer.Core.Base;
using LocalExplorer.Services.DTOs.ActivityDTO;
using LocalExplorer.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Net;

namespace LocalExplorer.Api.Controllers
{
	[Route("api/activity-type")]
	[ApiController]
	[EnableRateLimiting("fixed")]
	public class ActivityTypeController : ControllerBase
	{
		private readonly IActivityTypeService _activityTypeService;
		private readonly ILogger<ActivityTypeController> _logger;

		public ActivityTypeController(IActivityTypeService activityTypeService, ILogger<ActivityTypeController> logger)
		{
			_activityTypeService = activityTypeService;
			_logger = logger;
		}

		/// <summary>
		/// API cho Traveler
		/// </summary>
		/// <returns></returns>
		[HttpGet("get-list")]
		public async Task<ActionResult<BaseResponse<List<GetActivityTypeResponse>>>> GetListActivityType()
		{
			try
			{
				var result = await _activityTypeService.GetListActivityType();
				return BaseResponse<List<GetActivityTypeResponse>>.OkResponse(result, "Successful");
			}
			catch (BaseException ex)
			{
				_logger.LogError(ex.ErrorCode, ex.ErrorMessage);
				return BadRequest(BaseResponse<List<GetActivityTypeResponse>>.FailResponse(ex.ErrorMessage.ToString()));
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Lỗi xảy ra khi laáy dữ liệu.");
				return StatusCode(500, BaseResponse<List<GetActivityTypeResponse>>.FailResponse(ex.Message, HttpStatusCode.InternalServerError));
			}
		}
	}
}

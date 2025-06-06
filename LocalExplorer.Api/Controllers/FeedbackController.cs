using LocalExplorer.Core.Base;
using LocalExplorer.Core.Store;
using LocalExplorer.Services.DTOs.FeedbackDTO;
using LocalExplorer.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace LocalExplorer.Api.Controllers
{
	[Route("api/feedback")]
	[ApiController]
	public class FeedbackController : ControllerBase
	{
		private readonly IFeedbackService _feedbackService;
		private readonly ILogger<FeedbackController> _logger;

		public FeedbackController(IFeedbackService feedbackService, ILogger<FeedbackController> logger)
		{
			_feedbackService = feedbackService;
			_logger = logger;
		}

		[HttpGet("get-list")]
		public async Task<ActionResult<BaseResponse<BasePaginatedList<GetFeedbackResponse>>>> GetListFeedback([FromQuery] Guid id, int index = 1, int pageIndex = 10)
		{
			try
			{
				var result = await _feedbackService.GetListFeedback(id, index, pageIndex);
				return BaseResponse<BasePaginatedList<GetFeedbackResponse>>.OkResponse(result, SuccessMessages.SuccessMessageTaskCompleted);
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
		[HttpPost("create")]
		public async Task<ActionResult<BaseResponse<string>>> CreateFeedback([FromForm] CreateFeedbackRequest request)
		{
			try
			{
				var result = await _feedbackService.CreateFeedback(request);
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

		[Authorize(Roles = "Business")]
		[HttpPut("rely-feedback")]
		public async Task<ActionResult<BaseResponse<string>>> BusinessRelyFeedback(UpdateRelyFeedbackRequest request)
		{
			try
			{
				var result = await _feedbackService.BusinessRelyFeedback(request);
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
		public async Task<ActionResult<BaseResponse<string>>> DeleteFeedback(Guid id)
		{
			try
			{
				var result = await _feedbackService.DeleteFeedback(id);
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

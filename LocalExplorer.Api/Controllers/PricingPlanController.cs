using LocalExplorer.Core.Base;
using LocalExplorer.Core.Store;
using LocalExplorer.Repositories.Entities;
using LocalExplorer.Services.DTOs.BusinessDTO;
using LocalExplorer.Services.DTOs.PricingPlanDTO;
using LocalExplorer.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace LocalExplorer.Api.Controllers
{
	[Route("api/pricing-plan")]
	[ApiController]
	public class PricingPlanController : ControllerBase
	{
		private readonly IPricingPlanService _pricingPlanService;
		private readonly ILogger<PricingPlanController> _logger;

		public PricingPlanController(IPricingPlanService pricingPlanService, ILogger<PricingPlanController> logger)
		{
			_pricingPlanService = pricingPlanService;
			_logger = logger;
		}

		[Authorize(Roles = "Admin")]
		[HttpPost("create-plan")]
		public async Task<ActionResult<BaseResponse<string>>> CreatePlan(CreatePricingPlanRequest request)
		{
			try
			{
				var result = await _pricingPlanService.CreatePricingPlan(request);
				return BaseResponse<string>.OkResponse(HttpStatusCode.Created, result, SuccessMessages.SuccessMessageCreate);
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
		public async Task<ActionResult<BaseResponse<List<GetPricingPlanRequest>>>> GetListPlan()
		{
			try
			{
				var result = await _pricingPlanService.GetPricingPlanRequests();
				return BaseResponse<List<GetPricingPlanRequest>>.OkResponse(result, SuccessMessages.SuccessMessageTaskCompleted);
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



		[HttpGet("get-list-by-role")]
		[Authorize]
		public async Task<ActionResult<BaseResponse<List<GetPricingPlanRequest>>>> GetListByRole()
		{
			try
			{
				var result = await _pricingPlanService.GetPricingPlanByRole();
				return BaseResponse<List<GetPricingPlanRequest>>.OkResponse(result, SuccessMessages.SuccessMessageTaskCompleted);
			}
			catch (UnauthorizedAccessException ex)
			{
				return Unauthorized(new { Message = ex.Message }); 
			}
			catch (BaseException ex)
			{
				return BadRequest(BaseResponse<string>.FailResponse(ex.ErrorMessage.ToString()));
			}
			catch (Exception ex)
			{
				return StatusCode(500, BaseResponse<string>.FailResponse(ex.Message, HttpStatusCode.InternalServerError));
			}
		}
	}
}

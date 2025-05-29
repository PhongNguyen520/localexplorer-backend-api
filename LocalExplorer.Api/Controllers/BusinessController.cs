using LocalExplorer.Core.Base;
using LocalExplorer.Core.Enums;
using LocalExplorer.Core.Store;
using LocalExplorer.Services.DTOs.BusinessDTO;
using LocalExplorer.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace LocalExplorer.Api.Controllers
{
	[Route("api/business")]
	[ApiController]
	public class BusinessController : ControllerBase
	{
		private readonly IBusinessProfileService _businessService;
		private readonly ILogger<BusinessController> _logger;

		public BusinessController(IBusinessProfileService businessService, ILogger<BusinessController> logger) 
		{ 
			_businessService = businessService;
			_logger = logger;
		}

		[Authorize(Roles = "Business")]
		[HttpPost("create-business")]
		public async Task<ActionResult<BaseResponse<string>>> CreateBusinessProfile(CreateBusinessRequest request)
		{
			try
			{
				var result = await _businessService.CreateBusiness(request);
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

		[Authorize(Roles = "Business")]
		[HttpPost("upload-images")]
		public async Task<ActionResult<BaseResponse<string>>> UploadImages([FromForm] UpdateBusinessImageRequest request)
		{
			try
			{
				var result = await _businessService.UpdateBusinessImage(request);
				return BaseResponse<string>.OkResponse(result, SuccessMessages.SuccessMessageCreate);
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

		[HttpGet("{id}")]
		public async Task<ActionResult<BaseResponse<GetBusinessDetailResponse>>> GetBusinessDetail(Guid id)
		{
			try
			{
				var result = await _businessService.GetBusinessDetail(id);
				return BaseResponse<GetBusinessDetailResponse>.OkResponse(result, SuccessMessages.SuccessMessageTaskCompleted);
			}
			catch (BaseException ex)
			{
				_logger.LogError(ex.ErrorCode, ex.ErrorMessage);
				return BadRequest(BaseResponse<GetBusinessDetailResponse>.FailResponse(ex.ErrorMessage.ToString()));
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, ErrorMessages.ErrorMessageDataRetrievel);
				return StatusCode(500, BaseResponse<GetBusinessDetailResponse>.FailResponse(ex.Message, HttpStatusCode.InternalServerError));
			}
		}

		[HttpGet("filter-by-location")]
		public async Task<ActionResult<BaseResponse<BasePaginatedList<GetBusinessByLocationResponse>>>> FilterBusinessByLocation([FromQuery] GetBusinessByLocationRequest request)
		{
			try
			{
				var result = await _businessService.GetListBusinessByLocation(request);
				return BaseResponse<BasePaginatedList<GetBusinessByLocationResponse>>.OkResponse(result, SuccessMessages.SuccessMessageTaskCompleted);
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
		/// Business lấy list business profile của họ
		/// </summary>
		/// <param name="index"></param>
		/// <param name="pageSize"></param>
		/// <returns></returns>
		[Authorize(Roles = "Business")]
		[HttpGet("business-get-list-profile")]
		public async Task<ActionResult<BaseResponse<BasePaginatedList<GetBusinessOfUserResponse>>>> GetListBusinessOfUser([FromQuery] int index = 1, [FromQuery] int pageSize = 10)
		{
			try
			{
				var result = await _businessService.GetListBusinessByUserId(index, pageSize);
				return BaseResponse<BasePaginatedList<GetBusinessOfUserResponse>>.OkResponse(result, SuccessMessages.SuccessMessageTaskCompleted);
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

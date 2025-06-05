using LocalExplorer.Core.Base;
using LocalExplorer.Core.Store;
using LocalExplorer.Services.DTOs.CollectionDTO;
using LocalExplorer.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace LocalExplorer.Api.Controllers
{
	[Authorize(Roles = "Traveler")]
	[Route("api/collection")]
	[ApiController]
	public class CollectionController : ControllerBase
	{
		private readonly ICollectionService _collectionService;
		private readonly ILogger<CollectionController> _logger;

		public CollectionController(ICollectionService collecitonService, ILogger<CollectionController> logger)
		{
			_collectionService = collecitonService;
			_logger = logger;
		}

		[HttpGet("get-list")]
		public async Task<ActionResult<BaseResponse<BasePaginatedList<GetCollectionResponse>>>> GetListCollection([FromQuery] int index = 1, int pageIndex = 10)
		{
			try
			{
				var result = await _collectionService.GetCollections(index, pageIndex);
				return BaseResponse<BasePaginatedList<GetCollectionResponse>>.OkResponse(result, SuccessMessages.SuccessMessageTaskCompleted);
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
		/// Cho trường hợp chỉ tạo mỗi collection không thêm bookmark
		/// </summary>
		/// <param name="request"></param>
		/// <returns></returns>
		[HttpPost("create")]
		public async Task<ActionResult<BaseResponse<string>>> CreateCollection(CreateCollectionRequest request)
		{
			try
			{
				var result = await _collectionService.CreateCollection(request);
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

		[HttpDelete("{id}")]
		public async Task<ActionResult<BaseResponse<string>>> DeleteCollection(Guid id)
		{
			try
			{
				var result = await _collectionService.DeleteCollection(id);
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

using LocalExplorer.Core.Base;
using LocalExplorer.Core.Store;
using LocalExplorer.Services.DTOs.BookmarkDTO;
using LocalExplorer.Services.DTOs.BusinessDTO;
using LocalExplorer.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace LocalExplorer.Api.Controllers
{
	[Authorize(Roles = "Traveler")]
	[Route("api/bookmark")]
	[ApiController]
	public class BookmarkController : ControllerBase
	{
		private readonly IBookmarkService _bookmarkService;
		private readonly ILogger<BookmarkController> _logger;

		public BookmarkController(IBookmarkService bookmarkService, ILogger<BookmarkController> logger)
		{
			_bookmarkService = bookmarkService;
			_logger = logger;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="id">Là id của collection</param>
		/// <param name="index"></param>
		/// <param name="pageIndex"></param>
		/// <returns>
		/// Id là Id của bookmark
		/// </returns>
		[HttpGet("get-list")]
		public async Task<ActionResult<BaseResponse<BasePaginatedList<GetBookmarkResponse>>>> GetListBookmark([FromQuery] Guid id, int index = 1, int pageIndex = 10)
		{
			try
			{
				var result = await _bookmarkService.GetBookmarks(id, index, pageIndex);
				return BaseResponse<BasePaginatedList<GetBookmarkResponse>>.OkResponse(result, SuccessMessages.SuccessMessageTaskCompleted);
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
		/// Cho phép tạo collection nếu không chọn 1 collection có sẵn
		/// </summary>
		/// <param name="request">collectionId = null nếu tạo collection mới</param>
		/// <returns></returns>
		[HttpPost("create")]
		public async Task<ActionResult<BaseResponse<string>>> CreateBookmark(CreateBookmarkRequest request)
		{
			try
			{
				var result = await _bookmarkService.CreateBookmark(request);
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
		public async Task<ActionResult<BaseResponse<string>>> DeleteBookmark(Guid id)
		{
			try
			{
				var result = await _bookmarkService.DeleteBookmark(id);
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

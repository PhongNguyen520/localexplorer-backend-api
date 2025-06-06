using LocalExplorer.Core.Base;
using LocalExplorer.Core.Store;
using LocalExplorer.Services.DTOs.UserDTO;
using LocalExplorer.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace LocalExplorer.Api.Controllers
{
	[Route("api/user")]
	[ApiController]
	public class UserController : ControllerBase
	{
		private readonly IUserService _userService;
		private readonly ILogger<UserController> _logger;

		public UserController(IUserService userService, ILogger<UserController> logger)
		{
			_userService = userService;
			_logger = logger;
		}

		/// <summary>
		/// API cho Admin lấy danh sách Account
		/// </summary>
		/// <param name="index"></param>
		/// <param name="pageSize"></param>
		/// <returns></returns>
		[Authorize(Roles = "Admin")]
		[HttpGet("get-list")]
		public async Task<ActionResult<BaseResponse<BasePaginatedList<AdminGetAccountResponse>>>> AdminGetListAccount(int index = 1, int pageSize = 10)
		{
			try
			{
				var result = await _userService.AdminGetListAccount(index, pageSize);
				return BaseResponse<BasePaginatedList<AdminGetAccountResponse>>.OkResponse(result, SuccessMessages.SuccessMessageTaskCompleted);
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

		[Authorize]
		[HttpGet("profile")]
		public async Task<ActionResult<BaseResponse<GetProfileResponse>>> GetProfile()
		{
			try
			{
				var result = await _userService.GetProfile();
				return BaseResponse<GetProfileResponse>.OkResponse(result, SuccessMessages.SuccessMessageTaskCompleted);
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

		[Authorize]
		[HttpPut("update")]
		public async Task<ActionResult<BaseResponse<string>>> UpdateProfile([FromForm] UpdateProfileRequest request)
		{
			try
			{
				var result = await _userService.UpdateProfile(request);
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

		[Authorize(Roles = "Admin")]
		[HttpPatch("{id}/ban")]
		public async Task<ActionResult<BaseResponse<string>>> BanAccount(Guid id)
		{
			try
			{
				var result = await _userService.BanAccount(id);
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

		[Authorize(Roles = "Admin")]
		[HttpDelete("{id}")]
		public async Task<ActionResult<BaseResponse<string>>> DeleteAccount(Guid id)
		{
			try
			{
				var result = await _userService.DeleteAccount(id);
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

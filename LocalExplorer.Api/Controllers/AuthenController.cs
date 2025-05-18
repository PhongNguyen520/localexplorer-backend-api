using LocalExplorer.Core.Base;
using LocalExplorer.Services.DTOs.AuthenDTO;
using LocalExplorer.Services.Interfaces;
using LocalExplorer.Services.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
namespace LocalExplorer.Api.Controllers
{
	[Route("api/authen")]
	[ApiController]
	public class AuthenController : ControllerBase
	{
		private readonly IAuthenService _authenService;
		private readonly ILogger<AuthenController> _logger;

		public AuthenController(AuthenService authenService, ILogger<AuthenController> logger)
		{
			_authenService = authenService;
			_logger = logger;
		}

		[AllowAnonymous]
		[HttpPost("register/business")]
		public async Task<ActionResult<BaseResponse<string>>> RegisterWithBusinessRole(BusinessRegisterRequest request)
		{
			try
			{
				var result = await _authenService.RegisterBusiness(request);
				return BaseResponse<string>.OkResponse(result, "Successfull");
			}
			catch (BaseException.ErrorException ex)
			{
				return StatusCode((int)ex.StatusCode, new BaseResponse<string>
				{
					StatusCode = ex.StatusCode,
					Message = ex.ErrorDetail.ErrorMessage.ToString(),
					Code = (int)ex.StatusCode
				});
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Lỗi xảy ra khi đăng ký tài khoản.");
				return StatusCode(500, new BaseResponse<string>
				{
					StatusCode = HttpStatusCode.InternalServerError,
					Message = "Có lỗi xảy ra, vui lòng thử lại sau.",
					Code = (int)HttpStatusCode.InternalServerError
				});
			}
		}

		[HttpPost("login")]
		public async Task<ActionResult<BaseResponse<AuthenResponse>>> Login(LoginRequest model)
		{
			try
			{
				var result = await _authenService.Login(model);
				return BaseResponse<AuthenResponse>.OkResponse(result, "Successfull");
			}
			catch (BaseException.ErrorException ex)
			{
				return StatusCode((int)ex.StatusCode, new BaseResponse<string>
				{
					StatusCode = ex.StatusCode,
					Message = ex.ErrorDetail.ErrorMessage.ToString(),
					Code = (int)ex.StatusCode
				});
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Lỗi xảy ra khi đăng ký tài khoản.");
				return StatusCode(500, new BaseResponse<string>
				{
					StatusCode = HttpStatusCode.InternalServerError,
					Message = "Có lỗi xảy ra, vui lòng thử lại sau.",
					Code = (int)HttpStatusCode.InternalServerError
				});
			}
		}
	}
}

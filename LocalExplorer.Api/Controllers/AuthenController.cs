using LocalExplorer.Core.Base;
using LocalExplorer.Core.Store;
using LocalExplorer.Services.DTOs.AuthenDTO;
using LocalExplorer.Services.Interfaces;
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

		public AuthenController(IAuthenService authenService, ILogger<AuthenController> logger)
		{
			_authenService = authenService;
			_logger = logger;
		}

		/// <summary>
		/// Đăng ký tài khoản người dùng mới.
		/// </summary>
		/// <param name="request">
		/// Thông tin người dùng bao gồm Gender (Male, Female, Other) và Role (Business, Traveler, Admin)
		/// </param>
		/// <returns>Trả về kết quả đăng ký</returns>
		[AllowAnonymous]
		[HttpPost("register")]
		public async Task<ActionResult<BaseResponse<string>>> RegisterAccount(RegisterRequest request)
		{
			try
			{
				var result = await _authenService.Register(request);
				return BaseResponse<string>.OkResponse(result, SuccessMessages.SuccessMessageRegister);
			}
			catch (BaseException ex)
			{
				_logger.LogError(ex.ErrorCode, ex.ErrorMessage);
				return BadRequest(BaseResponse<string>.FailResponse(ex.ErrorMessage.ToString()));
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Lỗi xảy ra khi đăng ký tài khoản.");
				return StatusCode(500, BaseResponse<string>.FailResponse(ex.Message, HttpStatusCode.InternalServerError));
			}
		}

		/// <summary>
		/// Đăng nhập hệ thống bằng tài khoản admin mẫu: admin@gmail.com | Admin@123
		/// </summary>
		/// <param name="model">Thông tin đăng nhập gồm email và mật khẩu</param>
		/// <returns>Trả về token nếu đăng nhập thành công</returns>
		[HttpPost("login")]
		public async Task<ActionResult<BaseResponse<AuthenResponse>>> Login(LoginRequest model)
		{
			try
			{
				var result = await _authenService.Login(model);
				return BaseResponse<AuthenResponse>.OkResponse(result, SuccessMessages.SuccessMessageLogin);
			}
			catch (BaseException ex)
			{
				_logger.LogError(ex.ErrorCode, ex.ErrorMessage);
				return BadRequest(BaseResponse<AuthenResponse>.FailResponse(ex.ErrorMessage.ToString()));
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Lỗi xảy ra khi đăng nhập tài khoản.");
				return StatusCode(500, BaseResponse<AuthenResponse>.FailResponse(ex.Message, HttpStatusCode.InternalServerError));
			}
		}

		[AllowAnonymous]
		[HttpGet("confirm-email")]
		public async Task<ActionResult<BaseResponse<string>>> ConfirmEmail([FromQuery]ConfirmEmailRequest request)
		{
			var result = await _authenService.ConfirmEmailAsync(request);
			return BaseResponse<string>.OkResponse(result, SuccessMessages.SuccessMessageConfirmEmail);
		}
	}
}

using LocalExplorer.Core.Base;
using LocalExplorer.Core.Store;
using LocalExplorer.Services.DTOs.AuthenDTO;
using LocalExplorer.Services.Interfaces;
using Microsoft.AspNetCore.Authentication;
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
		/// Thông tin đăng nhập gồm email và mật khẩu
		/// </summary>
		/// <param name="model">
		/// Account có sẵn: 
		/// - Admin: admin@gmail.com | Admin@123
		/// - Business: business@gmail.com | Business@123
		/// - Traveler: traveler@gmail.com | Traveler@123
		/// </param>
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

        [HttpPost("refresh-token")]
        public async Task<ActionResult<BaseResponse<AuthenResponse>>> RefreshToken(TokenRequest request)
        {
            try
            {
                var result = await _authenService.RefreshToken(request);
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
        public async Task<IActionResult> ConfirmEmail([FromQuery] ConfirmEmailRequest request)
        {
            try
            {
                var result = await _authenService.ConfirmEmailAsync(request);

                var redirectUrl = $"https://local-explorer-website.vercel.app/email-confirmed?status=success";

                return Redirect(redirectUrl);
            }
            catch (BaseException ex)
            {
                _logger.LogError(ex.ErrorCode, ex.ErrorMessage);

                var redirectUrl = $"https://local-explorer-website.vercel.app/email-confirmed?status=fail";
                return Redirect(redirectUrl);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ErrorMessages.ErrorMessageEmailConfirmationError);

                var redirectUrl = $"https://local-explorer-website.vercel.app/email-confirmed?status=error";
                return Redirect(redirectUrl);
            }
        }

        /// <summary>
        /// Link reset password sent to client email: $"{FE_URL}?Email={email}&Token={token}";
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        [AllowAnonymous]
		[HttpPost("forgot-password")]
		public async Task<ActionResult<BaseResponse<string>>> ForgotPassword(string email)
		{
			try
			{
				var result = await _authenService.ForgotPasswordAsync(email);
				return BaseResponse<string>.OkResponse(result);
			}
			catch (BaseException ex)
			{
				_logger.LogError(ex.ErrorCode, ex.ErrorMessage);
				return BadRequest(BaseResponse<string>.FailResponse(ex.ErrorMessage.ToString()));
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, ErrorMessages.ErrorMessageResetPasswordError);
				return StatusCode(500, BaseResponse<string>.FailResponse(ex.Message, HttpStatusCode.InternalServerError));
			}
		}

		[Authorize]
		[HttpPost("change-password")]
		public async Task<ActionResult<BaseResponse<string>>> ChangePassword(ChangePasswordRequest request)
		{
			try
			{
				var result = await _authenService.ChangePasswordAsync(request);
				return BaseResponse<string>.OkResponse(result);
			}
			catch (BaseException ex)
			{
				_logger.LogError(ex.ErrorCode, ex.ErrorMessage);
				return BadRequest(BaseResponse<string>.FailResponse(ex.ErrorMessage.ToString()));
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, ErrorMessages.ErrorMessageResetPasswordError);
				return StatusCode(500, BaseResponse<string>.FailResponse(ex.Message, HttpStatusCode.InternalServerError));
			}
		}

		/// <summary>
		/// Get token and email in return url from mail reset password
		/// </summary>
		/// <param name="request"></param>
		/// <returns></returns>
		[AllowAnonymous]
		[HttpPost("reset-password")]
		public async Task<ActionResult<BaseResponse<string>>> ResetPassword(ResetPasswordRequest request)
		{
			try
			{
				var result = await _authenService.ResetPasswordAsync(request);
				return BaseResponse<string>.OkResponse(result);
			}
			catch (BaseException ex)
			{
				_logger.LogError(ex.ErrorCode, ex.ErrorMessage);
				return BadRequest(BaseResponse<string>.FailResponse(ex.ErrorMessage.ToString()));
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, ErrorMessages.ErrorMessageResetPasswordError);
				return StatusCode(500, BaseResponse<string>.FailResponse(ex.Message, HttpStatusCode.InternalServerError));
			}
		}

		/// <summary>
		/// API Redirect qua URL login của Google.
		/// </summary>
		/// <param name="returnUrl">Là URL return về FE</param>
		/// <returns></returns>
		[HttpGet("google-login-url")]
		public IActionResult GetGoogleLoginUrl(string returnUrl = "/")
		{
			var redirectUrl = Url.Action("GoogleCallback", "Authen", new { returnUrl }, Request.Scheme);
			var properties = new AuthenticationProperties
			{
				RedirectUri = redirectUrl
			};

			var authScheme = "Google";

			var authenticationHandler = HttpContext.RequestServices
				.GetRequiredService<IAuthenticationSchemeProvider>()
				.GetSchemeAsync(authScheme)
				.Result;

			if (authenticationHandler == null)
				return BadRequest("Invalid Google authentication scheme");

			var authUrl = Url.Action("ExternalLogin", "Authen", new
			{
				provider = authScheme,
				returnUrl
			}, Request.Scheme);

			return Ok(new { loginUrl = authUrl });
		}

		[HttpGet("ExternalLogin")]
		public IActionResult ExternalLogin(string provider, string returnUrl = "/")
		{
			var redirectUrl = Url.Action("GoogleCallback", "Authen", new { returnUrl }, Request.Scheme);
			var properties = new AuthenticationProperties { RedirectUri = redirectUrl };

			return Challenge(properties, provider);
		}

		/// <summary>
		/// isFirstLogin = true thì có thể redirect người dùng qua trang bổ sung profile nếu có. URL return: "{returnUrl}?accessToken={token}&refreshToken={refreshToken}&isFirstLogin={isFirstLogin}"
		/// </summary>
		/// <param name="returnUrl"></param>
		/// <returns></returns>
		[HttpGet("google-callback")]
		public async Task<IActionResult> GoogleCallback(string returnUrl = "/")
		{
			try
			{
				var result = await _authenService.HandleGoogleLoginCallback(returnUrl);
				return Redirect(result);
			}
			catch (BaseException ex)
			{
				_logger.LogError(ex.ErrorCode, ex.ErrorMessage);
				return BadRequest(BaseResponse<AuthenResponse>.FailResponse(ex.ErrorMessage.ToString()));
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, ErrorMessages.ErrorMessageDataRetrievel);
				return StatusCode(500, BaseResponse<AuthenResponse>.FailResponse(ex.Message, HttpStatusCode.InternalServerError));
			}
		}
	}
}

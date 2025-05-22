namespace LocalExplorer.Services.Services
{
	public class AuthenService : IAuthenService
	{
		private readonly UserManager<User> _userManager;
		private readonly RoleManager<IdentityRole<Guid>> _roleManager;
		private readonly SignInManager<User> _signInManager;
		private readonly IEmailService _emailService;
		private readonly IJwtTokenService _jwtTokenService;
		private readonly IMapper _mapper;
		private readonly IUnitOfWork _unitOfWork;

		public AuthenService(UserManager<User> userManager, RoleManager<IdentityRole<Guid>> roleManager, SignInManager<User> signInManager, IEmailService emailService, IJwtTokenService jwtTokenService, IMapper mapper, IUnitOfWork unitOfWork)
		{
			_userManager = userManager;
			_roleManager = roleManager;
			_signInManager = signInManager;
			_emailService = emailService;
			_jwtTokenService = jwtTokenService;
			_mapper = mapper;
			_unitOfWork = unitOfWork;
		}

		public async Task<string> Register(RegisterRequest request)
		{
			_unitOfWork.BeginTransaction();
			try
			{
				#region Duplicate Check

				User? user = await _userManager.FindByEmailAsync(request.Email);

				if (user != null)
				{
					throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageEmailTaken);
				}

				if (await _userManager.Users.AnyAsync(u => u.PhoneNumber == request.PhoneNumber))
				{
					throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessagePhoneTaken);
				}
				#endregion

				User? newUser = _mapper.Map<User>(request);

				newUser.Status = UserStatus.Active.ToString();
				newUser.CreatedTime = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(7));
				newUser.LastUpdatedTime = newUser.CreatedTime;
				newUser.UserName = request.Email;
				newUser.Avatar = null;

				IdentityResult? result = await _userManager.CreateAsync(newUser, request.Password);
				if (result.Succeeded)
				{
					bool roleExist = await _roleManager.RoleExistsAsync(request.Role.ToString());
					if (!roleExist)
					{
						throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageRoleAssignmentFailed);
					}

					if (request.Role.ToString() == RoleEnum.Traveler.ToString())
					{
						newUser.ScheduleCount = 3;
					}
					await _emailService.SendEmailConfirmationAsync(newUser.Email!);
					await _userManager.AddToRoleAsync(newUser, request.Role.ToString());
				}
				else
				{
					var errors = string.Join(", ", result.Errors.Select(e => e.Description));
					throw new BaseException(HttpStatusCode.BadRequest.ToString(), errors);
				}
				await _unitOfWork.SaveAsync();
				_unitOfWork.CommitTransaction();
				return newUser.Id.ToString();
			}
			catch
			{
				_unitOfWork.RollBack();
				throw;
			}

		}

		public async Task<AuthenResponse> Login(LoginRequest loginModel)
		{
			try
			{
				User? user = await _userManager.FindByEmailAsync(loginModel.Email)
			 ?? throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageIncorrectEmail);

				if (user.DeletedTime.HasValue)
				{
					throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageUserDeleted);
				}

				if (user.Status != UserStatus.Active.ToString())
				{
					throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageUserIsUnactive);
				}

				SignInResult result = await _signInManager.PasswordSignInAsync(loginModel.Email, loginModel.Password, false, false);
				if (!result.Succeeded)
				{
					throw new BaseException(HttpStatusCode.Unauthorized.ToString(), ErrorMessages.ErrorMessageIncorrectPassword);
				}

				string token = await _jwtTokenService.GenerateJwtToken(user);
				string refreshToken = await _jwtTokenService.GenerateRefreshToken(user);

				return new AuthenResponse
				{
					AccessToken = token,
					RefreshToken = refreshToken,
				};
			}
			catch
			{
				throw;
			}
		}

		public async Task<string> ConfirmEmailAsync(ConfirmEmailRequest request)
		{
			if (string.IsNullOrWhiteSpace(request.Email))
			{
				throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageInvalidEmail);
			}

			var user = await _userManager.FindByEmailAsync(request.Email)
						?? throw new BaseException(HttpStatusCode.NotFound.ToString(), ErrorMessages.ErrorMessageUserNotFound);
			if (user.EmailConfirmed == true)
			{
				throw new BaseException(HttpStatusCode.NotFound.ToString(), ErrorMessages.ErrorMessageEmailConfirmedSuccess);
			}

			var result = await _userManager.ConfirmEmailAsync(user, request.Token);

			if (result.Succeeded)
			{
				user.EmailConfirmed = true;
				await _userManager.UpdateAsync(user);
				return "Sucessful";
			}
			else
			{
				var errorMessages = result.Errors
					.Select(e => e.Description)
					.ToList();

				throw new BaseException(HttpStatusCode.BadRequest.ToString(),
					$"{ErrorMessages.ErrorMessageEmailConfirmationError}: {string.Join("; ", errorMessages)}");
			}
		}

		//public async Task<AuthenResponse> LoginGoogle(TokenGoogleModel googleModel)
		//{
		//	GoogleJsonWebSignature.Payload payload = await GoogleJsonWebSignature.ValidateAsync(googleModel.token);
		//	string email = payload.Email;
		//	string providerKey = payload.Subject;
		//	ApplicationUser? user = await userManager.FindByEmailAsync(email);
		//	if (user is not null)
		//	{
		//		if (user.DeletedTime.HasValue)
		//		{
		//			throw new BaseException.ErrorException(MilkStore.Core.Constants.StatusCodes.BadRequest, ErrorCode.BadRequest, "Tài khoản đã bị xóa");
		//		}
		//	}
		//	else
		//	{
		//		user = mapper.Map<ApplicationUser>(new { email });
		//		user.UserName = email;
		//		IdentityResult? result = await userManager.CreateAsync(user);
		//		if (result.Succeeded)
		//		{
		//			string roleName = "Member";
		//			bool roleExist = await roleManager.RoleExistsAsync(roleName);
		//			if (!roleExist)
		//			{
		//				await roleManager.CreateAsync(new ApplicationRole { Name = roleName });
		//			}
		//			await userManager.AddToRoleAsync(user, roleName);
		//			UserLoginInfo? userInfoLogin = new("Google", providerKey, "Google");
		//			IdentityResult loginResult = await userManager.AddLoginAsync(user, userInfoLogin);
		//			if (!loginResult.Succeeded)
		//			{
		//				throw new BaseException.ErrorException(MilkStore.Core.Constants.StatusCodes.ServerError, ErrorCode.ServerError, $"Error when created user {loginResult.Errors.FirstOrDefault()?.Description}");
		//			}
		//		}
		//		else
		//		{
		//			throw new BaseException.ErrorException(MilkStore.Core.Constants.StatusCodes.ServerError, ErrorCode.ServerError, $"Error when created user {result.Errors.FirstOrDefault()?.Description}");
		//		}
		//	}
		//	(string token, IEnumerable<string> roles) = GenerateJwtToken(user);
		//	string refreshToken = await GenerateRefreshToken(user);
		//	return new AuthenResponse
		//	{
		//		AccessToken = token,
		//		RefreshToken = refreshToken
		//	};
		//}
	}
}

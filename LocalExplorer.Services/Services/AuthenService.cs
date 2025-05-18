using AutoMapper;
using Google.Apis.Auth;
using LocalExplorer.Services.DTOs.AuthenDTO;
using Microsoft.AspNetCore.Identity;

namespace LocalExplorer.Services.Services
{
	public class AuthenService : IAuthenService
	{
		private readonly UserManager<User> _userManager;
		private readonly RoleManager<IdentityRole<Guid>> _roleManager;
		private readonly SignInManager<User> _signInManager;
		private readonly IJwtTokenService _jwtTokenService;
		private readonly IMapper _mapper;
		private readonly IUnitOfWork _unitOfWork;

		public AuthenService(UserManager<User> userManager, RoleManager<IdentityRole<Guid>> roleManager, SignInManager<User> signInManager, IJwtTokenService jwtTokenService, IMapper mapper, IUnitOfWork unitOfWork)
		{
			_userManager = userManager;
			_roleManager = roleManager;
			_signInManager = signInManager;
			_jwtTokenService = jwtTokenService;
			_mapper = mapper;
			_unitOfWork = unitOfWork;
		}

		public async Task<string> RegisterBusiness(BusinessRegisterRequest request)
		{
			_unitOfWork.BeginTransaction();
			try
			{
				#region Duplicate Check

				User? user = await _userManager.FindByEmailAsync(request.Email);

				if (user != null)
				{
					throw new BaseException.ErrorException(HttpStatusCode.BadRequest, HttpStatusCode.BadRequest.ToString(), "Email is existed!");
				}

				if (await _userManager.Users.AnyAsync(u => u.PhoneNumber == request.PhoneNumber))
				{
					throw new BaseException.ErrorException(HttpStatusCode.BadRequest,
						HttpStatusCode.BadRequest.ToString(), "PhoneNumber is existed!");
				}
				#endregion

				User? newUser = _mapper.Map<User>(request);

				newUser.Status = UserStatus.Active;
				newUser.CreatedTime = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(7));
				newUser.LastUpdatedTime = newUser.CreatedTime;

				IdentityResult? result = await _userManager.CreateAsync(newUser, request.Password);
				if (result.Succeeded)
				{
					bool roleExist = await _roleManager.RoleExistsAsync("Publisher");
					if (!roleExist)
					{
						await _roleManager.CreateAsync(new IdentityRole<Guid> { Name = "Publisher" });
					}
					await _userManager.AddToRoleAsync(newUser, "Publisher");

				}
				else
				{
					var errors = string.Join(", ", result.Errors.Select(e => e.Description));
					throw new BaseException.ErrorException(HttpStatusCode.BadRequest, HttpStatusCode.BadRequest.ToString(), errors);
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

		//public async Task<string> RegisterTraveler(PublisherRegisterRequest registerModelView)
		//{
		//	_unitOfWork.BeginTransaction();
		//	try
		//	{
		//		#region Duplicate Check

		//		User? user = await _userManager.FindByEmailAsync(registerModelView.Email);

		//		if (user != null)
		//		{
		//			throw new BaseException.ErrorException(StatusCodes.BadRequest, StatusCodes.BadRequest.Name(), "Email is existed!");
		//		}

		//		if (await _userManager.Users.AnyAsync(u => u.PhoneNumber == registerModelView.PhoneNumber))
		//		{
		//			throw new BaseException.ErrorException(StatusCodes.BadRequest,
		//				StatusCodes.BadRequest.Name(), "PhoneNumber is existed!");
		//		}
		//		#endregion

		//		User? newUser = _mapper.Map<User>(registerModelView);

		//		newUser.Status = UserStatus.Active.ToString();
		//		newUser.CreatedTime = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(7));
		//		newUser.LastUpdatedTime = newUser.CreatedTime;
		//		newUser.Publisher.LastUpdatedTime = newUser.CreatedTime;
		//		newUser.Publisher.CreatedTime = newUser.CreatedTime;

		//		IdentityResult? result = await _userManager.CreateAsync(newUser, registerModelView.Password);
		//		if (result.Succeeded)
		//		{
		//			bool roleExist = await _roleManager.RoleExistsAsync("Publisher");
		//			if (!roleExist)
		//			{
		//				await _roleManager.CreateAsync(new IdentityRole<Guid> { Name = "Publisher" });
		//			}
		//			await _userManager.AddToRoleAsync(newUser, "Publisher");

		//		}
		//		else
		//		{
		//			var errors = string.Join(", ", result.Errors.Select(e => e.Description));
		//			throw new BaseException.ErrorException(StatusCodes.BadRequest, StatusCodes.BadRequest.Name(), errors);
		//		}
		//		await _unitOfWork.SaveAsync();
		//		_unitOfWork.CommitTransaction();
		//		return newUser.Id.ToString();
		//	}
		//	catch
		//	{
		//		_unitOfWork.RollBack();
		//		throw;
		//	}
		//}


		//public async Task<string> RegisterAdmin(RegisterRequest registerModelView)
		//{
		//	_unitOfWork.BeginTransaction();
		//	try
		//	{
		//		#region Duplicate Check

		//		User? user = await _userManager.FindByEmailAsync(registerModelView.Email);

		//		if (user != null)
		//		{
		//			throw new BaseException.ErrorException(StatusCodes.BadRequest, StatusCodes.BadRequest.Name(), "Email is existed!");
		//		}

		//		user = await _userManager.FindByNameAsync(registerModelView.UserName);

		//		if (user != null)
		//		{
		//			throw new BaseException.ErrorException(StatusCodes.BadRequest, StatusCodes.BadRequest.Name(), "UserName is existed!");
		//		}

		//		if (await _userManager.Users.AnyAsync(u => u.PhoneNumber == registerModelView.PhoneNumber))
		//		{
		//			throw new BaseException.ErrorException(StatusCodes.BadRequest,
		//				StatusCodes.BadRequest.Name(), "PhoneNumber is existed!");
		//		}
		//		#endregion

		//		var newUser = _mapper.Map<User>(registerModelView);

		//		newUser.Status = UserStatus.Active.ToString();
		//		newUser.CreatedTime = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(7));
		//		newUser.LastUpdatedTime = newUser.CreatedTime;

		//		var result = await _userManager.CreateAsync(newUser, registerModelView.Password);
		//		if (result.Succeeded)
		//		{
		//			bool roleExist = await _roleManager.RoleExistsAsync("Admin");
		//			if (!roleExist)
		//			{
		//				await _roleManager.CreateAsync(new IdentityRole<Guid> { Name = "Admin" });
		//			}
		//			await _userManager.AddToRoleAsync(newUser, "Admin");

		//		}
		//		else
		//		{
		//			var errors = string.Join(", ", result.Errors.Select(e => e.Description));
		//			throw new BaseException.ErrorException(StatusCodes.BadRequest, StatusCodes.BadRequest.Name(), errors);
		//		}

		//		await _unitOfWork.SaveAsync();
		//		_unitOfWork.CommitTransaction();
		//		return newUser.Id.ToString();

		//	}
		//	catch (Exception ex)
		//	{
		//		_unitOfWork.RollBack();
		//		throw;
		//	}
		//}


		public async Task<AuthenResponse> Login(LoginRequest loginModel)
		{
			try
			{
				User? user = await _userManager.FindByEmailAsync(loginModel.Email)
			 ?? throw new BaseException.ErrorException(HttpStatusCode.BadRequest, HttpStatusCode.BadRequest.ToString(), "User not exist!!!"); // 404

				if (user.DeletedTime.HasValue)
				{
					throw new BaseException.ErrorException(HttpStatusCode.BadRequest, HttpStatusCode.BadRequest.ToString(), "User is deleted!!!");
				}

				if (user.Status != UserStatus.Active)
				{
					throw new BaseException.ErrorException(HttpStatusCode.BadRequest, HttpStatusCode.BadRequest.ToString(), "Account not activated!!!");
				}

				SignInResult result = await _signInManager.PasswordSignInAsync(loginModel.Email, loginModel.Password, false, false);
				if (!result.Succeeded)
				{
					throw new BaseException.ErrorException(HttpStatusCode.Unauthorized, HttpStatusCode.Unauthorized.ToString(), "Password is wrong!!!");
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

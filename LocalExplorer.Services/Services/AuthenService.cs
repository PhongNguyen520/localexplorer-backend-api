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
        private readonly IUserContextService _userContextService;
        private readonly IHttpContextAccessor _HttpContextAccessor;

        public AuthenService(UserManager<User> userManager, RoleManager<IdentityRole<Guid>> roleManager, SignInManager<User> signInManager, IEmailService emailService, IJwtTokenService jwtTokenService, IMapper mapper, IUnitOfWork unitOfWork, IUserContextService userContextService, IHttpContextAccessor httpContextAccessor)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _signInManager = signInManager;
            _emailService = emailService;
            _jwtTokenService = jwtTokenService;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _userContextService = userContextService;
            _HttpContextAccessor = httpContextAccessor;
        }

        public async Task<string> Register(RegisterRequest request)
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

            _unitOfWork.BeginTransaction();
            try
            {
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
                        newUser.ScheduleCount = 1;
                    }
                    await _emailService.SendEmailConfirmationAsync(newUser.Email!);
                    await _userManager.AddToRoleAsync(newUser, request.Role.ToString());
                }
                else
                {
                    var errors = string.Join(" | ", result.Errors.Select(e => e.Description));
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

                if (!user.EmailConfirmed)
                {
                    throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageInvalidEmail);
                }

                SignInResult result = await _signInManager.PasswordSignInAsync(loginModel.Email, loginModel.Password, false, false);
                if (!result.Succeeded)
                {
                    throw new BaseException(HttpStatusCode.Unauthorized.ToString(), ErrorMessages.ErrorMessageIncorrectPassword);
                }

                string token = await _jwtTokenService.GenerateJwtToken(user);
                string refreshToken = await _jwtTokenService.GenerateRefreshToken(user);
                await _userManager.UpdateAsync(user);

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

        public async Task<AuthenResponse> RefreshToken(TokenRequest request)
        {
            var principal = _jwtTokenService.GetPrincipalFromExpiredToken(request.AccessToken);
            var username = principal.FindFirst(ClaimTypes.Email)?.Value ?? throw new BaseException(HttpStatusCode.Unauthorized.ToString(), ErrorMessages.ErrorMessageUnauthorized); ;

            var user = await _userManager.FindByNameAsync(username!);
            if (user == null)
            {
                throw new BaseException(HttpStatusCode.Unauthorized.ToString(), ErrorMessages.ErrorMessageUnauthorized);
            }

            var savedRefreshToken = await _userManager.GetAuthenticationTokenAsync(user, "Default", "RefreshToken");
            var expiryTimeStr = await _userManager.GetAuthenticationTokenAsync(user, "Default", "RefreshTokenExpiryTime");

            if (string.IsNullOrEmpty(savedRefreshToken) || string.IsNullOrEmpty(expiryTimeStr))
            {
                throw new BaseException(HttpStatusCode.Unauthorized.ToString(), ErrorMessages.ErrorMessageInvalidToken);
            }

            if (savedRefreshToken != request.RefreshToken || DateTime.Parse(expiryTimeStr) <= DateTime.UtcNow)
            {
                throw new BaseException(HttpStatusCode.Unauthorized.ToString(), ErrorMessages.ErrorMessageUnauthorized);
            }

            var newAccessToken = await _jwtTokenService.GenerateJwtToken(user);

            return new AuthenResponse
            {
                AccessToken = newAccessToken,
                RefreshToken = request.RefreshToken,
            };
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
                throw new BaseException(HttpStatusCode.NotFound.ToString(), ErrorMessages.ErrorMessageEmailConfirmed);
            }

            var result = await _userManager.ConfirmEmailAsync(user, request.Token);

            if (result.Succeeded)
            {
                user.EmailConfirmed = true;
                await _userManager.UpdateAsync(user);
                return SuccessMessages.SuccessMessageConfirmEmail;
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

        public async Task<string> ForgotPasswordAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null || !user.EmailConfirmed)
            {
                throw new BaseException(HttpStatusCode.BadRequest.ToString(),
                    ErrorMessages.ErrorMessageInvalidEmail);
            }

            await _emailService.SendPasswordRecoveryEmailAsync(user.Email!);

            return SuccessMessages.SuccessMessagePasswordResetLinkSent;
        }

        public async Task<string> ChangePasswordAsync(ChangePasswordRequest request)
        {
            var email = _userContextService.GetUserEmail();
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null || !user.EmailConfirmed)
            {
                throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageInvalidEmail);
            }

            var isPasswordValid = await _userManager.CheckPasswordAsync(user, request.CurrentPassword);
            if (!isPasswordValid)
            {
                throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageIncorrectPassword);
            }

            var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);

            if (result.Succeeded)
            {
                return SuccessMessages.SuccessMessageResetPassword;
            }

            throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageResetPasswordError);
        }

        public async Task<string> ResetPasswordAsync(ResetPasswordRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email)
                        ?? throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageInvalidEmail);

            var decodedToken = HttpUtility.UrlDecode(request.Token);
            var result = await _userManager.ResetPasswordAsync(user, decodedToken, request.NewPassword);

            if (result.Succeeded)
            {
                return SuccessMessages.SuccessMessageResetPassword;
            }

            throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageResetPasswordError);
        }

        public async Task<string> HandleGoogleLoginCallback(string returnUrl)
        {
            var context = _HttpContextAccessor.HttpContext;
            if (context == null) throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageValidationFailed);

            var result = await context.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            if (!result.Succeeded) throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageValidationFailed);

            var claims = result.Principal.Identities.FirstOrDefault()?.Claims;

            var email = claims?.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
            var name = claims?.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value;
            var avatar = claims?.FirstOrDefault(c => c.Type == "picture")?.Value;

            if (email == null) throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageMissingClaims);

            bool isFirstLogin = false;

            User? user = await _userManager.FindByEmailAsync(email);

            _unitOfWork.BeginTransaction();
            try
            {
                if (user == null)
                {
                    isFirstLogin = true;
                    User newUser = new User
                    {
                        Email = email,
                        UserName = email,
                        DOB = DateTime.UtcNow,
                        Gender = GenderEnum.Other.ToString(),
                        PhoneNumber = "",
                        ScheduleCount = 1,
                        EmailConfirmed = true,
                        Status = UserStatus.Active.ToString(),
                        CreatedTime = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(7)),
                        LastUpdatedTime = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(7)),
                        FirstName = name?.Trim().Split(' ').FirstOrDefault(),
                        LastName = name?.Trim().Split(' ').Skip(1).FirstOrDefault(),
                        Avatar = avatar
                    };

                    user = newUser;

                    IdentityResult? identityResult = await _userManager.CreateAsync(newUser);
                    if (identityResult.Succeeded)
                    {
                        await _userManager.AddToRoleAsync(newUser, RoleEnum.Traveler.ToString());
                    }
                    else
                    {
                        var errors = string.Join(", ", identityResult.Errors.Select(e => e.Description));
                        throw new BaseException(HttpStatusCode.BadRequest.ToString(), errors);
                    }

                    await _emailService.SendEmailWelcomeUserAsync(user.Email);
                }
                else
                {
                    if (!user.EmailConfirmed)
                    {
                        user.EmailConfirmed = true;
                    }
                }

                await _unitOfWork.SaveAsync();
                _unitOfWork.CommitTransaction();
            }
            catch
            {
                _unitOfWork.RollBack();
                throw;
            }
            string token = await _jwtTokenService.GenerateJwtToken(user);
            string refreshToken = await _jwtTokenService.GenerateRefreshToken(user);

            return $"{returnUrl}?accessToken={token}&refreshToken={refreshToken}&isFirstLogin={isFirstLogin}";
        }
    }
}

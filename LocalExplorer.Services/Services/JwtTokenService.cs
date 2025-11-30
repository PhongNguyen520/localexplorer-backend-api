namespace LocalExplorer.Services.Services
{
	public class JwtTokenService : IJwtTokenService
	{
		private readonly IConfiguration _configuration;
		private readonly UserManager<User> _userManager;

		public JwtTokenService(IConfiguration configuration, UserManager<User> userManager)
		{
			_configuration = configuration;
			_userManager = userManager;
		}
		public async Task<string> GenerateJwtToken(User user)
		{
			var key = Encoding.UTF8.GetBytes(Environment.GetEnvironmentVariable("JWT_SECRET")) ?? throw new Exception("JWT_KEY is not set");

			var fullName = user.FirstName + " " + user.LastName;

			var claims = new List<Claim>
			{
				new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
				new Claim(ClaimTypes.Email, user.Email),
				new Claim(ClaimTypes.Name, user.FirstName + " " + user.LastName),
				new Claim("Avatar", user.Avatar ?? ""),
				new Claim("ScheduleCount", user.ScheduleCount.ToString() ?? "0"),
				new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
			};

			IEnumerable<string> roles = await _userManager.GetRolesAsync(user);
			foreach (string role in roles)
			{
				claims.Add(new Claim(ClaimTypes.Role, role));
			}

			var tokenDescriptor = new SecurityTokenDescriptor
			{
				Subject = new ClaimsIdentity(claims),
				Expires = DateTime.UtcNow.AddMinutes(15),
				Issuer = Environment.GetEnvironmentVariable("JWT_VALID_ISSUER") ?? throw new Exception("JWT_ISSUER is not set"),
				Audience = Environment.GetEnvironmentVariable("JWT_VALID_AUDIENCE") ?? throw new Exception("JWT_AUDIENCE is not set"),
				SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha512Signature)
			};
			JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();
			SecurityToken token = tokenHandler.CreateToken(tokenDescriptor);
			return (tokenHandler.WriteToken(token));
		}

		public async Task<string> GenerateRefreshToken(User user)
		{
            string refreshToken = Guid.NewGuid().ToString();

            string? initToken = await _userManager.GetAuthenticationTokenAsync(user, "Default", "RefreshToken");
            if (initToken != null)
            {
                await _userManager.RemoveAuthenticationTokenAsync(user, "Default", "RefreshToken");
                await _userManager.RemoveAuthenticationTokenAsync(user, "Default", "RefreshTokenExpiryTime");
            }

            await _userManager.SetAuthenticationTokenAsync(user, "Default", "RefreshToken", refreshToken);
            await _userManager.SetAuthenticationTokenAsync(user, "Default", "RefreshTokenExpiryTime", DateTime.UtcNow.AddDays(7).ToString("O"));

            return refreshToken;
        }

        public ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
        {
            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateAudience = false,
                ValidateIssuer = false,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Environment.GetEnvironmentVariable("JWT_SECRET")!)),
                ValidateLifetime = false
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out var securityToken);

            if (securityToken is not JwtSecurityToken jwtSecurityToken ||
                !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha512, StringComparison.InvariantCultureIgnoreCase))
            {
                throw new SecurityTokenException("Invalid token");
            }

            return principal;
        }
    }
}

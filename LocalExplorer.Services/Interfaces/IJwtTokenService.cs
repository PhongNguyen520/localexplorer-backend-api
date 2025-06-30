namespace LocalExplorer.Services.Interfaces
{
	public interface IJwtTokenService
	{
		Task<string> GenerateJwtToken(User user);
		Task<string> GenerateRefreshToken(User user);
		ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
    }
}

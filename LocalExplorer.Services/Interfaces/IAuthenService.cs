namespace LocalExplorer.Services.Interfaces
{
	public interface IAuthenService
	{
		Task<string> Register(RegisterRequest request);
		Task<AuthenResponse> Login(LoginRequest loginModel);
		Task<string> ConfirmEmailAsync(ConfirmEmailRequest request);
	}
}

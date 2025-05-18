namespace LocalExplorer.Services.Interfaces
{
	public interface IAuthenService
	{
		Task<string> RegisterBusiness(BusinessRegisterRequest request);
		Task<AuthenResponse> Login(LoginRequest loginModel);
	}
}

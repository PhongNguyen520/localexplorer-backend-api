namespace LocalExplorer.Services.Interfaces
{
	public interface IUserService
	{
		Task<BasePaginatedList<AdminGetAccountResponse>> AdminGetListAccount(int index, int pageSize);
		Task<GetProfileResponse> GetProfile();
		Task<string> UpdateProfile(UpdateProfileRequest request);
		Task<string> BanAccount(Guid id);
		Task<string> DeleteAccount(Guid id);
	}
}

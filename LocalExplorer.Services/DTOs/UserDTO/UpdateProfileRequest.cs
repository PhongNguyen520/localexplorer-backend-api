namespace LocalExplorer.Services.DTOs.UserDTO
{
	public class UpdateProfileRequest
	{
		public string FirstName { get; set; }
		public string LastName { get; set; }
		public DateTime DOB { get; set; }
		public string Gender { get; set; }
		public IFormFile? Avatar { get; set; }
	}
}

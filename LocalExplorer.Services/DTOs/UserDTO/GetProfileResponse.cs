namespace LocalExplorer.Services.DTOs.UserDTO
{
	public class GetProfileResponse
	{
		public string FirstName { get; set; }
		public string LastName { get; set; }
		public DateTime DOB { get; set; }
		public string Gender { get; set; }
		public string? Avatar { get; set; }
		public string PhoneNumber { get; set; }
		public string Email { get; set; }
	}
}

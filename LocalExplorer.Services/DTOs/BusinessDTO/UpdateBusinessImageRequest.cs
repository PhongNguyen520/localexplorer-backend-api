namespace LocalExplorer.Services.DTOs.BusinessDTO
{
	public class UpdateBusinessImageRequest
	{
		public Guid BusinessId { get; set; }
		public List<IFormFile>? BusinessImages { get; set; }
		public IFormFile? Logo { get; set; } 
		public IFormFile? Background { get; set; }
	}
}

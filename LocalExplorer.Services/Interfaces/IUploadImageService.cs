namespace LocalExplorer.Services.Interfaces
{
	public interface IUploadImageService
	{
		Task<string> UploadImageAsync(IFormFile file);
		Task<List<string>> UploadListImageAsync(List<IFormFile> files);
	}
}

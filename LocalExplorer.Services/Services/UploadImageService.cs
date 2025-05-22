using CloudinaryDotNet.Actions;

namespace LocalExplorer.Services.Services
{
	public class UploadImageService : IUploadImageService
	{
		private readonly Cloudinary _cloudinary;

		public UploadImageService(Cloudinary cloudinary)
		{
			_cloudinary = cloudinary;
		}

		public async Task<string> UploadImageAsync(IFormFile file)
		{
			using var stream = file.OpenReadStream();
			if (stream == null || stream.Length == 0)
			{
				throw new ArgumentException("File stream is empty or invalid");
			}

			try
			{
				var uploadParams = new ImageUploadParams()
				{
					File = new FileDescription(file.FileName, stream),
					PublicId = $"uploads/{Guid.NewGuid()}",
					Folder = "products"
				};

				var uploadResult = await _cloudinary.UploadAsync(uploadParams);

				if (uploadResult?.SecureUrl == null)
				{
					throw new Exception("Failed to upload image to Cloudinary");
				}

				return uploadResult.SecureUrl.ToString();
			}
			catch (Exception ex)
			{
				throw new Exception($"Image upload failed: {ex.Message}", ex);
			}
		}

		public async Task<List<string>> UploadListImageAsync(List<IFormFile> files)
		{
			if (files == null || !files.Any())
			{
				throw new ArgumentException("No files provided");
			}

			var uploadedUrls = new List<string>();

			foreach (var file in files)
			{
				using var stream = file.OpenReadStream();

				if (stream == null || stream.Length == 0)
				{
					throw new ArgumentException($"File {file.FileName} is empty or invalid");
				}

				var uploadParams = new ImageUploadParams()
				{
					File = new FileDescription(file.FileName, stream),
					PublicId = $"uploads/{Guid.NewGuid()}",
					Folder = "products"
				};

				var uploadResult = await _cloudinary.UploadAsync(uploadParams);

				if (uploadResult?.SecureUrl == null)
				{
					throw new Exception($"Failed to upload image {file.FileName} to Cloudinary");
				}

				uploadedUrls.Add(uploadResult.SecureUrl.ToString());
			}

			return uploadedUrls;
		}
	}
}

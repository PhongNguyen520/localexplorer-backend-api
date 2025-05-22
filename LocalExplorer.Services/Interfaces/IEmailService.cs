namespace LocalExplorer.Services.Interfaces
{
	public interface IEmailService
	{
		Task SendEmailConfirmationAsync(string destMail);
	}
}

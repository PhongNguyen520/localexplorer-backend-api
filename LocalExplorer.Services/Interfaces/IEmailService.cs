namespace LocalExplorer.Services.Interfaces
{
	public interface IEmailService
	{
		Task SendEmailConfirmationAsync(string destMail);
		Task SendPasswordRecoveryEmailAsync(string destMail);
		Task SendEmailWelcomeUserAsync(string destMail);
	}
}

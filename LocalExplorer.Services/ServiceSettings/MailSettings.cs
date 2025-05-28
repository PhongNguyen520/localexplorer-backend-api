namespace LocalExplorer.Services.ServiceSettings
{ 
	public class MailSettings
	{
		public string SmtpServer { get; set; } = string.Empty;
		public int Port { get; set; }
		public string SenderName { get; set; } = string.Empty;
		public string SenderEmail { get; set; } = string.Empty;
		public string Username { get; set; } = string.Empty;
		public string Password { get; set; } = string.Empty;
		public string ConfirmLink { get; set; } = string.Empty;
		public string ResetPasswordLink { get; set; } = string.Empty;
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalExplorer.Services.Interfaces
{
	public interface IEmailService
	{
		Task SendEmailConfirmationAsync(string destMail);
	}
}

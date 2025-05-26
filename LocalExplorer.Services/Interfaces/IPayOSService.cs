using LocalExplorer.Services.DTOs.PayOSDTO;
using Net.payOS.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Transaction = LocalExplorer.Repositories.Entities.Transaction;

namespace LocalExplorer.Services.Interfaces
{
	public interface IPayOSService
	{
		Task<string> CreatePaymentLink(Guid pricingPlanId, Guid? businessId);
		Task<Transaction> HandlePaymentWebhook(WebhookType webhookData);
		Task<string> ConfirmWebhook(WebhookURL body);

	}
}

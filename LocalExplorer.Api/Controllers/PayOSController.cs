using Azure;
using LocalExplorer.Services.DTOs.PayOSDTO;
using LocalExplorer.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Net.payOS.Types;
using Net.payOS;
using Microsoft.AspNetCore.Authorization;

namespace LocalExplorer.Api.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class PayOSController : ControllerBase
	{
		private readonly IPayOSService _payOSService;

		public PayOSController(IPayOSService payOSService)
		{
			_payOSService = payOSService;
		}

		[HttpPost("create-link/{pricingPlanId}")]
		[Authorize]
		public async Task<IActionResult> CreatePaymentLink([FromRoute] Guid pricingPlanId, [FromQuery] Guid? businessId = null)
		{
			var paymentLink = await _payOSService.CreatePaymentLink(pricingPlanId, businessId);
			return Ok(paymentLink);
		}

		[HttpPost("confirm-webhook")]
		public async Task<IActionResult> ConfirmWebhook(WebhookURL body)
		{
			return Ok(await _payOSService.ConfirmWebhook(body));
		}

		[HttpPost("webhook")]
		public async Task<IActionResult> HandleWebhook([FromBody] WebhookType webhookData)
		{
			try
			{
				var transaction = await _payOSService.HandlePaymentWebhook(webhookData);
				return Ok(transaction);
			}
			catch (Exception ex)
			{
				return BadRequest(new { error = ex.Message });
			}
		}

	}
}

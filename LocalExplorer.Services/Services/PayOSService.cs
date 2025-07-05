using Net.payOS.Types;
using Net.payOS;
using Transaction = LocalExplorer.Repositories.Entities.Transaction;
using System.Globalization;
using LocalExplorer.Core.Enums.PricingPlan;

namespace LocalExplorer.Services.Services
{
	public class PayOSService : IPayOSService
	{
		private readonly PayOS _payOS;
		private readonly IUnitOfWork _unitOfWork;
		private readonly IHttpContextAccessor _httpContextAccessor;
		private readonly IConfiguration _configuration;

		public PayOSService(PayOS payOS, IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor, IConfiguration configuration)
		{
			_payOS = payOS;
			_unitOfWork = unitOfWork;
			_httpContextAccessor = httpContextAccessor;
			_configuration = configuration;
		}

		public async Task<string> CreatePaymentLink(Guid pricingPlanId, Guid? businessId)
		{
			_unitOfWork.BeginTransaction();
			try
			{
				var userId = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

				var role = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.Role)?.Value;

				Enum.TryParse(role, out PricingPlanType planType);

				var description =
					 planType switch
					 {
						 PricingPlanType.Traveler => "Pay for Traveler Service",
						 PricingPlanType.Business => "Pay for Business Service",
						 _ => "Payment for services"
					 };
				
				var PricingPlan = await _unitOfWork.GetRepository<PricingPlan>()
					.FirstOrDefaultAsync(x => x.Id == pricingPlanId);

				long orderCode = long.Parse(DateTimeOffset.Now.ToString("ffffff"));
				ItemData item = new ItemData(PricingPlan.Name, 1, (int)PricingPlan.Fee);
				List<ItemData> items = new List<ItemData> { item };

				var baseUrl = _configuration["Frontend:BaseUrl"];

				var returnSuccessUrl = $"{baseUrl}/success";
				var returnCancelledUrl = $"{baseUrl}/cancel";
				if (businessId == null)
				{
					returnSuccessUrl = "localexplorer://payment-success";
					returnCancelledUrl = "localexplorer://payment-cancelled";

					//returnSuccessUrl = $"exp://192.168.1.159:8081/--/payment-success";
					//returnCancelledUrl = $"exp://192.168.1.159:8081/--/payment-cancelled";
				}

				PaymentData paymentData = new PaymentData(
					orderCode,
					(int)PricingPlan.Fee,
					description,
					items,
					 returnCancelledUrl,
					 returnSuccessUrl
				);

				CreatePaymentResult createPayment = await _payOS.createPaymentLink(paymentData);

				Transaction transaction = new Transaction
				{
					OrderCode = createPayment.orderCode,
					Type = planType.ToString(),
					Amount = createPayment.amount,
					AccountNumber = createPayment.accountNumber,
					Description = description,
					Currency = createPayment.currency,
					PaymentLinkId = createPayment.paymentLinkId,
					ExpiredAt = DateTimeOffset.FromUnixTimeSeconds(createPayment.expiredAt ?? 0),
					CheckoutUrl = createPayment.checkoutUrl,
					QRCode = createPayment.qrCode,
					UserId = Guid.Parse(userId),
					BusinessId = businessId,
					PricingPlanId = pricingPlanId,
				};

				await _unitOfWork.GetRepository<Transaction>().InsertAsync(transaction);

				await _unitOfWork.SaveAsync();
				_unitOfWork.CommitTransaction();

				return createPayment.checkoutUrl;
			}
			catch (Exception exception)
			{
				_unitOfWork.RollBack();
				throw exception;
			}
		}

		public async Task<string> ConfirmWebhook(WebhookURL body)
		{
			try
			{
				return await _payOS.confirmWebhook(body.webhook_url);

			}
			catch (System.Exception exception)
			{

				Console.WriteLine(exception);
				return exception.Message;
			}
		}

		public async Task<Transaction> HandlePaymentWebhook(WebhookType webhookData)
		{
			_unitOfWork.BeginTransaction();
			try
			{
				WebhookData data = _payOS.verifyPaymentWebhookData(webhookData);

				var transaction = await _unitOfWork.GetRepository<Transaction>()
					.FirstOrDefaultAsync(x => x.OrderCode == data.orderCode);

				if (transaction != null)
				{
					transaction.PaidAt = DateTimeOffset.ParseExact(
									data.transactionDateTime,
									"yyyy-MM-dd HH:mm:ss",
									CultureInfo.InvariantCulture);
					transaction.ReturnCode = int.Parse(data.code);
					transaction.ReturnMessage = data.desc;
					transaction.Status = data.code != "00" ? PaymentStatus.Failed.ToString() : PaymentStatus.Completed.ToString();

					var pricingPlan = await _unitOfWork.GetRepository<PricingPlan>().FirstOrDefaultAsync(t => t.Id == transaction.PricingPlanId);

                    if (data.code == "00")
                    {
						if (transaction.BusinessId != null)
						{
							var business = await _unitOfWork.GetRepository<Business>().FirstOrDefaultAsync(b => b.Id == transaction.BusinessId);

							business.ExpiredTime = DateTimeOffset.Now.AddDays(30);
							business.Status = BusinessStatus.Active.ToString();

							await _unitOfWork.GetRepository<Business>().UpdateAsync(business);
						}
						else
						{
							var traveler = await _unitOfWork.GetRepository<User>().FirstOrDefaultAsync(t => t.Id == transaction.UserId);

							traveler.ScheduleCount += pricingPlan.Schedule;

							await _unitOfWork.GetRepository<User>().UpdateAsync(traveler);

						}
					}

                    await _unitOfWork.GetRepository<Transaction>().UpdateAsync(transaction);
					await _unitOfWork.SaveAsync();
				}

				_unitOfWork.CommitTransaction();

				return transaction;
			}
			catch (Exception e)
			{
				_unitOfWork.RollBack();
				throw e;
			}
		}
	}
}

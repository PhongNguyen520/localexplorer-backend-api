
namespace LocalExplorer.Services.Services
{
	public class TransactionService : ITransactionService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;
		private readonly IHttpContextAccessor _httpContextAccessor;

		public TransactionService(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
			_httpContextAccessor = httpContextAccessor;
		}

		//public async Task<string> CreateTransaction(CreateTransactionRequest createTransactionRequest)
		//{
		//	try
		//	{
		//		_unitOfWork.BeginTransaction();
		//		var userID = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
		//		if (userID == null)
		//		{
		//			throw new UnauthorizedAccessException("User not found");
		//		}

		//		createTransactionRequest.UserId = Guid.Parse(userID);
		//		var transaction = _mapper.Map<Transaction>(createTransactionRequest);
		//		transaction.Status = Status.Done.ToString();

		//	}
		//	catch (Exception ex)
		//	{
		//		_unitOfWork.RollBack();
		//		throw new Exception("An error occurred while creating the transaction", ex);
		//	}
			
		//}
	}
}

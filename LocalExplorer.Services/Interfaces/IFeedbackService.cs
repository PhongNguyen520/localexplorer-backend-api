using LocalExplorer.Services.DTOs.FeedbackDTO;

namespace LocalExplorer.Services.Interfaces
{
	public interface IFeedbackService
	{
		Task<BasePaginatedList<GetFeedbackResponse>> GetListFeedback(Guid id, int index, int pageSize);
		Task<string> CreateFeedback(CreateFeedbackRequest request);
		Task<string> DeleteFeedback(Guid id);
	}
}

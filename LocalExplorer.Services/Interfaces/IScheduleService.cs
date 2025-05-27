using LocalExplorer.Services.DTOs.ScheduleDTO;

namespace LocalExplorer.Services.Interfaces
{
	public interface IScheduleService
	{
		Task<string> CreateSchedule(CreateScheduleRequest request);
		Task<BasePaginatedList<GetScheduleHistoryResponse>> GetScheduleHistory(int index, int pageSize);
	}
}

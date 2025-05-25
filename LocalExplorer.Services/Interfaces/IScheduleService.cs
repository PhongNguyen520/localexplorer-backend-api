using LocalExplorer.Services.DTOs.ScheduleDTO;

namespace LocalExplorer.Services.Interfaces
{
	public interface IScheduleService
	{
		Task<string> CreateSchedule(CreateScheduleRequest request);
		Task<List<GetScheduleHistoryResponse>> GetScheduleHistory();
	}
}

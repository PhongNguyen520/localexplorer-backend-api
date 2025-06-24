namespace LocalExplorer.Services.Interfaces
{
	public interface IScheduleService
	{
		Task<string> CreateSchedule(CreateScheduleRequest request);
		Task<GetScheduleDetailResponse> CreateScheduleByAI(CreateScheduleByAIRequest request);
        Task<BasePaginatedList<GetScheduleHistoryResponse>> GetScheduleHistory(int index, int pageSize);
		Task<GetScheduleDetailResponse> GetScheduleDetail(Guid id);
		Task<string> UpdateScheduleInformation(UpdateScheduleRequest request);
		Task<string> UpdateDayAndActivityInSchedule(UpdateDayRequest request);
		Task<string> DeleteSchedule(Guid id);
	}
}

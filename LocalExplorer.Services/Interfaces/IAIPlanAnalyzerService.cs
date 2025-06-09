namespace LocalExplorer.Services.Interfaces
{
	public interface IAIPlanAnalyzerService
	{
		Task<List<CreateDayRequest>> GenerateDaysFromScheduleAsync(CreateScheduleByAIRequest request);
	}
}

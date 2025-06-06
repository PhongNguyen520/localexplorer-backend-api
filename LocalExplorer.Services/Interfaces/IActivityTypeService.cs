namespace LocalExplorer.Services.Interfaces
{
	public interface IActivityTypeService
	{
		Task<List<GetActivityTypeResponse>> GetListActivityType();
	}
}

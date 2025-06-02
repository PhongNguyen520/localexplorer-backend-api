using LocalExplorer.Services.DTOs.EventDTO;

namespace LocalExplorer.Services.Interfaces
{
	public interface IEventService
	{
		Task<string> CreateEvent(CreateEventRequest request);
		Task<string> UpdateEvent(UpdateEventRequest request);
		Task<string> DeleteEvent(Guid id);
	}
}

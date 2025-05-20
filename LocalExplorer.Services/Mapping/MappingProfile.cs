using LocalExplorer.Services.DTOs.AuthenDTO;

namespace LocalExplorer.Services.Mapping
{
	public class MappingProfile : Profile
	{
		public MappingProfile() 
		{ 
			CreateMap<RegisterRequest, User>().ReverseMap();
		}
	}
}

using LocalExplorer.Services.DTOs.ActivityDTO;
using LocalExplorer.Services.DTOs.BusinessDTO;
using LocalExplorer.Services.DTOs.DayDTO;
using LocalExplorer.Services.DTOs.EventDTO;
using LocalExplorer.Services.DTOs.FeedbackDTO;
using LocalExplorer.Services.DTOs.LocationDTO;
using LocalExplorer.Services.DTOs.PricingPlanDTO;
using LocalExplorer.Services.DTOs.ScheduleDTO;
using LocalExplorer.Services.DTOs.ServiceTypeDTO;

namespace LocalExplorer.Services.Mapping
{
	public class MappingProfile : Profile
	{
		public MappingProfile() 
		{ 
			CreateMap<RegisterRequest, User>().ReverseMap();
			CreateMap(typeof(BasePaginatedList<>), typeof(BasePaginatedList<>));

			#region ServiceType Map
			CreateMap<ServiceResponse, ServiceType>().ReverseMap();
			CreateMap<CreateServiceRequest, ServiceType>().ReverseMap();
			CreateMap<BusinessService, ServiceResponse>()
				.ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ServiceType.Id))
				.ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.ServiceType.Name))
				.ForMember(dest => dest.Icon, opt => opt.MapFrom(src => src.ServiceType.Icon))
				.ForMember(dest => dest.Icon, opt => opt.MapFrom(src => src.ServiceType.Description));
			#endregion

			#region Business Map
			CreateMap<CreateBusinessRequest, Business>().ReverseMap();
			CreateMap<BusinessImage, string>().ConvertUsing(src => src.ImageUrl);
			CreateMap<Business, GetBusinessDetailResponse>()
				.ForMember(dest => dest.Images, opt => opt.MapFrom(src => src.Images))
				.ReverseMap();
			CreateMap<GetEventResponse, Event>().ReverseMap();
			CreateMap<Feedback, GetFeedbackResponse>()
				.ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.FirstName + " " + src.User.LastName))
				.ForMember(dest => dest.UserAvatar, opt => opt.MapFrom(src => src.User.Avatar))
				.ForMember(dest => dest.Images, opt => opt.MapFrom(src => src.Images.Select(img => img.ImageUrl).ToList()))
				.ReverseMap();
			#endregion

			#region Location Map
			CreateMap<CreateLocationRequest, Location>().ReverseMap();
			CreateMap<Location, string>()
						.ConvertUsing(loc => loc.AddressDetail + ", "
					   + loc.WardName + ", "
					   + loc.DistrictName + ", "
					   + loc.ProvinceName + ", "
					   + loc.CountryName);

			CreateMap<Business, GetBusinessDetailResponse>()
				.ForMember(dest => dest.Location, opt => opt.MapFrom(src => src.Location));
			#endregion

			#region Pricing Plan Map
			CreateMap<CreatePricingPlanRequest, PricingPlan>().ReverseMap();
			CreateMap<GetPricingPlanRequest, PricingPlan>().ReverseMap();
			#endregion



			#region Schedule Map
			CreateMap<Schedule, CreateBusinessRequest>().ReverseMap();
			CreateMap<CreateDayRequest, Day>()
				.ForMember(dest => dest.Activities, opt => opt.MapFrom(src => src.Activities))
				.ReverseMap();
			CreateMap<Activity, CreateActivityRequest>().ReverseMap();
			CreateMap<Schedule, GetScheduleHistoryResponse>() .ReverseMap();
			#endregion

			#region Activity Map
			CreateMap<ActivityType, GetActivityTypeResponse>().ReverseMap();
			#endregion
		}
	}
}

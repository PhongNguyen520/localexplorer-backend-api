using LocalExplorer.Services.DTOs.ActivityDTO;
using LocalExplorer.Services.DTOs.BookmarkDTO;
using LocalExplorer.Services.DTOs.BusinessDTO;
using LocalExplorer.Services.DTOs.BusinessServiceDTO;
using LocalExplorer.Services.DTOs.BusinessTypeDTO;
using LocalExplorer.Services.DTOs.CollectionDTO;
using LocalExplorer.Services.DTOs.DayDTO;
using LocalExplorer.Services.DTOs.EventDTO;
using LocalExplorer.Services.DTOs.FeedbackDTO;
using LocalExplorer.Services.DTOs.LocationDTO;
using LocalExplorer.Services.DTOs.NotificationDTO;
using LocalExplorer.Services.DTOs.PricingPlanDTO;
using LocalExplorer.Services.DTOs.ScheduleDTO;

namespace LocalExplorer.Services.Mapping
{
	public class MappingProfile : Profile
	{
		public MappingProfile() 
		{ 
			CreateMap<RegisterRequest, User>().ReverseMap();
			CreateMap(typeof(BasePaginatedList<>), typeof(BasePaginatedList<>));

			#region ServiceType Map
			CreateMap<BusinessTypeResponse, ServiceType>().ReverseMap();
			CreateMap<CreateBusinessTypeRequest, ServiceType>().ReverseMap();
			CreateMap<BusinessService, BusinessTypeResponse>()
				.ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ServiceType.Id))
				.ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.ServiceType.Name))
				.ForMember(dest => dest.Icon, opt => opt.MapFrom(src => src.ServiceType.Icon))
				.ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.ServiceType.Description));
			#endregion

			#region Business Map
			CreateMap<CreateBusinessRequest, Business>().ReverseMap();
			CreateMap<BusinessImage, string>().ConvertUsing(src => src.ImageUrl);
			CreateMap<Business, GetBusinessDetailResponse>()
				.ForMember(dest => dest.Images, opt => opt.MapFrom(src => src.Images))
				.ForMember(dest => dest.Hightlight, opt => opt.MapFrom(src =>
				string.IsNullOrEmpty(src.Hightlight)
					? new List<string>()
					: src.Hightlight.Split("@trimposition@", StringSplitOptions.RemoveEmptyEntries).ToList()
				))
				.ReverseMap();
			CreateMap<GetEventResponse, Event>().ReverseMap();
			CreateMap<GetServiceResponse, Service>().ReverseMap();
			CreateMap<Business, GetBusinessOfUserResponse>()
				.ForMember(dest => dest.PricingPlan, opt =>  opt.MapFrom(src => src.PricingPlan.Name))
				.ForMember(dest => dest.Location, opt => opt.MapFrom(src => src.Location.AddressDetail + ", "
					   + src.Location.WardName + ", "
					   + src.Location.DistrictName + ", "
					   + src.Location.ProvinceName + ", "
					   + src.Location.CountryName))
				.ForMember(dest => dest.ExpiredTime, opt => opt.MapFrom(src => src.ExpiredTime.ToString("dd-MM-yyyy")))
				.ReverseMap();

			CreateMap<Business, GetBusinessByLocationResponse>()
				.ForMember(dest => dest.Location, opt => opt.MapFrom(src => src.Location.AddressDetail + ", "
					   + src.Location.WardName + ", "
					   + src.Location.DistrictName + ", "
					   + src.Location.ProvinceName + ", "
					   + src.Location.CountryName))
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
			#endregion

			#region Pricing Plan Map
			CreateMap<CreatePricingPlanRequest, PricingPlan>().ReverseMap();
			CreateMap<GetPricingPlanRequest, PricingPlan>().ReverseMap();
			#endregion

			#region Schedule Map
			CreateMap<Schedule, CreateBusinessRequest>().ReverseMap();
			CreateMap<Activity, CreateActivityRequest>().ReverseMap();
			CreateMap<Schedule, GetScheduleHistoryResponse>()
				.ForMember(dest => dest.CreatedTime, opt => opt.MapFrom(src => src.CreatedTime.ToString("dd-MM-yyyy")))
				.ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => src.StartDate.ToString("dd-MM-yyyy")))
				.ForMember(dest => dest.EndDate, opt => opt.MapFrom(src => src.EndDate.ToString("dd-MM-yyyy")));
			CreateMap<Business, GetBusinessInActivityResponse>();
			#endregion

			#region Day Map
			CreateMap<CreateDayRequest, Day>()
				.ForMember(dest => dest.Activities, opt => opt.MapFrom(src => src.Activities))
				.ReverseMap();
			CreateMap<Day, GetDayResponse>();
			#endregion

			#region Activity Map
			CreateMap<ActivityType, GetActivityTypeResponse>().ReverseMap();
			#endregion

			#region Notification Map
			CreateMap<Notification, GetNotificationResponse>() .ReverseMap();
			#endregion

			#region Feedback Map
			CreateMap<Feedback, GetFeedbackResponse>()
				.ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.FirstName + " " + src.User.LastName))
				.ForMember(dest => dest.UserAvatar, opt => opt.MapFrom(src => src.User.Avatar))
				.ForMember(dest => dest.Images, opt => opt.MapFrom(src => src.Images.Select(img => img.ImageUrl).ToList()))
				.ReverseMap();
			#endregion

			#region Event Map
			CreateMap<CreateEventRequest, Event>()
				.ForMember(dest => dest.Image, opt => opt.Ignore());
			CreateMap<UpdateEventRequest, Event>()
				.ForMember(dest => dest.Image, opt => opt.Ignore());
			#endregion

			#region Service Map
			CreateMap<CreateServiceRequest, Service>().ReverseMap();
			CreateMap<UpdateServiceRequest, Service>().ReverseMap();
			#endregion

			#region Schedule Detail Map
			CreateMap<Activity, GetActivityResponse>();
			CreateMap<Day, GetDayResponse>()
				.ForMember(dest => dest.DateTime, opt => opt.MapFrom(src => src.DateTime.ToString("dd 'TH'MM")));
			CreateMap<Schedule, GetScheduleDetailResponse>()
				.ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => src.StartDate.ToString("dd-MM-yyyy")))
				.ForMember(dest => dest.EndDate, opt => opt.MapFrom(src => src.EndDate.ToString("dd-MM-yyyy")));
			#endregion

			#region Collection Map
			CreateMap<Collection, GetCollectionResponse>();
			#endregion

			#region Bookmark Map
			CreateMap<Bookmark, GetBookmarkResponse>();
			#endregion
		}
	}
}

using LocalExplorer.Services.DTOs.DashboardDTO.AdminOverviewDTO;
using LocalExplorer.Services.DTOs.DashboardDTO.BusinessManageDTO;
using LocalExplorer.Services.DTOs.DashboardDTO.ServiceManageDTO;
using LocalExplorer.Services.DTOs.DashboardDTO.TransactionDTO;
using LocalExplorer.Services.DTOs.DashboardDTO.TravelerOverviewDTO;
using LocalExplorer.Services.DTOs.DashboardDTO.UserManageDTO;

namespace LocalExplorer.Services.Mapping
{
	public class MappingProfile : Profile
	{
		public MappingProfile() 
		{ 
			CreateMap<RegisterRequest, User>().ReverseMap();
			CreateMap<UpdateProfileRequest, User>()
				.ForMember(dest => dest.Avatar, opt => opt.Ignore());
			CreateMap<User, GetProfileResponse>();
			CreateMap<User, AdminGetAccountResponse>()
				.ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FirstName + " " + src.LastName))
				.ForMember(dest => dest.CreateDate, opt => opt.MapFrom(s => s.CreatedTime.ToString("dd-MM-yyyy")));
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
			CreateMap<UpdateBusinessProfileRequest, Business>()
				.ForMember(dest => dest.Location, opt => opt.Ignore())
				.ForMember(dest => dest.Hightlight, opt => opt.Ignore());
			CreateMap<Business, GetBusinessDashboardRequest>()
				.ForMember(dest => dest.Types, opt => opt.MapFrom(s => s.BusinessServices.Select(s => s.ServiceType)))
				.ForMember(dest => dest.Location, opt => opt.MapFrom(src => src.Location.DistrictName + ", "
																		   + src.Location.ProvinceName + ", "
																		   + src.Location.CountryName));
			CreateMap<BusinessImage, string>().ConvertUsing(src => src.ImageUrl);
			CreateMap<Business, GetBusinessDetailResponse>()
				.ForMember(dest => dest.AvgRating, opt => opt.MapFrom(src => (float)Math.Round(src.AvgRating, 1)))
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
				.ForMember(dest => dest.AvgRating, opt => opt.MapFrom(src => (float)Math.Round(src.AvgRating, 1)))
				.ForMember(dest => dest.PricingPlan, opt =>  opt.MapFrom(src => src.PricingPlan.Name))
				.ForMember(dest => dest.Location, opt => opt.MapFrom(src => src.Location.AddressDetail + ", "
					   + src.Location.WardName + ", "
					   + src.Location.DistrictName + ", "
					   + src.Location.ProvinceName + ", "
					   + src.Location.CountryName))
				.ForMember(dest => dest.ExpiredTime, opt => opt.MapFrom(src => src.ExpiredTime.ToString("dd-MM-yyyy")))
				.ReverseMap();

			CreateMap<Business, GetBusinessByLocationResponse>()
				.ForMember(dest => dest.AvgRating, opt => opt.MapFrom(src => (float)Math.Round(src.AvgRating, 1)))
				.ForMember(dest => dest.Location, opt => opt.MapFrom(src => src.Location.AddressDetail + ", "
					   + src.Location.WardName + ", "
					   + src.Location.DistrictName + ", "
					   + src.Location.ProvinceName + ", "
					   + src.Location.CountryName))
				.ReverseMap();
            #endregion

            #region Location Map
            CreateMap<Location, GetLocationResponse>();
            CreateMap<CreateLocationRequest, Location>().ReverseMap();
			CreateMap<UpdateLocationRequest, Location>();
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
			CreateMap<Notification, GetNotificationResponse>()
				.ForMember(dest => dest.CreateAt, opt => opt.MapFrom(src => src.CreatedTime.ToString("HH:mm, dd-MM-yyyy")));
			CreateMap<CreateNotificationRequest, Notification>();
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
				.ForMember(dest => dest.Image, opt => opt.Ignore())
				.ForMember(dest => dest.StartDate, opt => opt.Ignore())
				.ForMember(dest => dest.EndDate, opt => opt.Ignore());
            #endregion

            #region Service Map
            CreateMap<CreateServiceRequest, Service>().ReverseMap();
			CreateMap<UpdateServiceRequest, Service>()
				.ForMember(dest => dest.BusinessId, opt => opt.Ignore());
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
			CreateMap<Collection, GetCollectionResponse>()
				.ForMember(dest => dest.BookmarkCount, opt => opt.MapFrom(src => src.Bookmarks.Count(b => b.Status != Status.Delete.ToString())));
			#endregion

			#region Bookmark Map
			CreateMap<Bookmark, GetBookmarkResponse>();
			#endregion


			#region Traveler Overview
			CreateMap<ServiceType, ServiceTypeResponse>();
			CreateMap<Schedule, ScheduleResponse>().ForMember(dest => dest.Duration, opt => opt.MapFrom(src => $"{(src.EndDate - src.StartDate).TotalDays} ngày")).ForMember(dest => dest.DayToGo, opt => opt.MapFrom(src => $"{(int)(src.StartDate - DateTime.Now).TotalDays} ngày"));
			CreateMap<Business, BusinessResponse>();

			CreateMap<Business, BusinessEventDTO>();
			CreateMap<Event, EventResponse>().ForMember(dest => dest.Business, opt => opt.MapFrom(src => src.Business != null ? src.Business : null));
			#endregion


			#region Admin Overview
			CreateMap<Notification, NotificationsDTO>()
				.ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.FirstName + " " + src.User.LastName))
				.ForMember(dest => dest.Avatar, opt => opt.MapFrom(src => src.User.Avatar));

			CreateMap<Transaction, ChartDataDTO>().ReverseMap();
			CreateMap<Business, TopBusinessDTO>().ForMember(dest => dest.Location, opt => opt.MapFrom(src => src.Location.DistrictName + ", " + src.Location.ProvinceName));

			CreateMap<Notification, NotificationsDTO>()
				.ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.FirstName + " " + src.User.LastName))
				.ForMember(dest => dest.Avatar, opt => opt.MapFrom(src => src.User.Avatar));
			#endregion


			#region User Management
			CreateMap<User, UserInfoDTO>()
				.ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FirstName + " " + src.LastName))
				.ForMember(dest => dest.Age, opt => opt.MapFrom(src => (DateTime.Now - src.DOB).Days / 365))
				.ForMember(dest => dest.IsVerify, opt => opt.MapFrom(src => src.EmailConfirmed))
				.ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status))
				.ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(src => src.LastUpdatedTime));
			#endregion

			#region Business Management
			CreateMap<Business, BusinessInfoDTO>()
				.ForMember(dest => dest.Location, opt => opt
				.MapFrom(src => src.Location.ProvinceName))
				.ForMember(dest => dest.PricingPlan, opt => opt.MapFrom(src => src.PricingPlan.Name))
				.ForMember(dest => dest.AvgRating, opt => opt.MapFrom(src => (float)Math.Round(src.AvgRating, 1)));
			#endregion

			#region Event Management
			CreateMap<Event, EventInfoDTO>()
				.ForMember(dest => dest.BusinessLogo, opt => opt.MapFrom(src => src.Business.Logo))
				.ForMember(dest => dest.BusinessName, opt => opt.MapFrom(src => src.Business.Name));
			#endregion

			#region Transaction Management
			CreateMap<Transaction, TransactionInfoDTO>()
				.ForMember(dest => dest.Avatar, opt => opt.MapFrom(src => src.User.Avatar))
				.ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.FirstName + " " + src.User.LastName));
			#endregion


		}
	}
}

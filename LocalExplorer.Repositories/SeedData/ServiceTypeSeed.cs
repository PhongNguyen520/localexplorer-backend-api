namespace LocalExplorer.Repositories.SeedData
{
	public class ServiceTypeSeed
	{
		public static void Seed(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<ServiceType>().HasData(
				new ServiceType
				{
					Id = Guid.Parse("11111111-1111-1111-1111-111111111112"),
					Name = "Ăn uống",
					Icon = "fa-utensils",
					Description = "Nhà hàng, quán ăn đặc sản, quán ăn truyền thống và hiện đại",
					Status = Status.Active.ToString()
				},
				new ServiceType
				{
					Id = Guid.Parse("11111111-1111-1111-1111-111111111113"),
					Name = "Đồ uống",
					Icon = "fa-mug-hot",
					Description = "Quán cà phê, trà sữa, nước ép, sinh tố, quán nước giải khát",
					Status = Status.Active.ToString()
				},
				new ServiceType
				{
					Id = Guid.Parse("11111111-1111-1111-1111-111111111114"),
					Name = "Bar/Pub",
					Icon = "fa-glass-cheers",
					Description = "Bar, pub, quán rượu, club giải trí về đêm",
					Status = Status.Active.ToString()
				},
				new ServiceType
				{
					Id = Guid.Parse("11111111-1111-1111-1111-111111111115"),
					Name = "Khách sạn",
					Icon = "fa-hotel",
					Description = "Dịch vụ lưu trú khách sạn từ 1 đến 5 sao",
					Status = Status.Active.ToString()
				},
				new ServiceType
				{
					Id = Guid.Parse("11111111-1111-1111-1111-111111111116"),
					Name = "Homestay",
					Icon = "fa-house-user",
					Description = "Lưu trú kiểu gia đình, trải nghiệm văn hóa bản địa",
					Status = Status.Active.ToString()
				},
				new ServiceType
				{
					Id = Guid.Parse("11111111-1111-1111-1111-111111111117"),
					Name = "Nhà nghỉ",
					Icon = "fa-bed",
					Description = "Lưu trú giá rẻ, tiện lợi cho khách du lịch tự túc",
					Status = Status.Active.ToString()
				},
				new ServiceType
				{
					Id = Guid.Parse("11111111-1111-1111-1111-111111111118"),
					Name = "Di tích lịch sử",
					Icon = "fa-landmark",
					Description = "Đền, chùa, thành cổ, địa điểm gắn với lịch sử văn hóa",
					Status = Status.Active.ToString()
				},
				new ServiceType
				{
					Id = Guid.Parse("11111111-1111-1111-1111-111111111119"),
					Name = "Danh lam thắng cảnh",
					Icon = "fa-mountain",
					Description = "Núi non, bãi biển, hồ nước, thác, phong cảnh tự nhiên",
					Status = Status.Active.ToString()
				},
				new ServiceType
				{
					Id = Guid.Parse("11111111-1111-1111-1111-111111111120"),
					Name = "Thuê xe máy",
					Icon = "fa-motorcycle",
					Description = "Cho thuê xe máy cho khách du lịch tự do di chuyển",
					Status = Status.Active.ToString()
				},
				new ServiceType
				{
					Id = Guid.Parse("11111111-1111-1111-1111-111111111121"),
					Name = "Thuê ô tô",
					Icon = "fa-car",
					Description = "Dịch vụ thuê xe ô tô có/không có tài xế",
					Status = Status.Active.ToString()
				},
				new ServiceType
				{
					Id = Guid.Parse("11111111-1111-1111-1111-111111111122"),
					Name = "Tour du lịch",
					Icon = "fa-route",
					Description = "Tour trọn gói có hướng dẫn viên du lịch",
					Status = Status.Active.ToString()
				},
				new ServiceType
				{
					Id = Guid.Parse("11111111-1111-1111-1111-111111111123"),
					Name = "Mua sắm",
					Icon = "fa-shopping-bag",
					Description = "Chợ địa phương, cửa hàng đặc sản, trung tâm thương mại",
					Status = Status.Active.ToString()
				},
				new ServiceType
				{
					Id = Guid.Parse("11111111-1111-1111-1111-111111111124"),
					Name = "Spa/Thẩm mỹ",
					Icon = "fa-spa",
					Description = "Massage, spa, làm đẹp, chăm sóc sức khỏe",
					Status = Status.Active.ToString()
				},
				new ServiceType
				{
					Id = Guid.Parse("11111111-1111-1111-1111-111111111125"),
					Name = "Giải trí",
					Icon = "fa-gamepad",
					Description = "Rạp chiếu phim, khu trò chơi, karaoke, trung tâm giải trí",
					Status = Status.Active.ToString()
				},
				new ServiceType
				{
					Id = Guid.Parse("11111111-1111-1111-1111-111111111126"),
					Name = "Dịch vụ y tế",
					Icon = "fa-briefcase-medical",
					Description = "Hiệu thuốc, phòng khám, trạm y tế gần điểm du lịch",
					Status = Status.Active.ToString()
				},
				new ServiceType
				{
					Id = Guid.Parse("11111111-1111-1111-1111-111111111127"),
					Name = "ATM/Ngân hàng",
					Icon = "fa-piggy-bank",
					Description = "Cây ATM, chi nhánh ngân hàng phục vụ khách du lịch",
					Status = Status.Active.ToString()
				},
				new ServiceType
				{
					Id = Guid.Parse("11111111-1111-1111-1111-111111111128"),
					Name = "Sửa xe máy",
					Icon = "fa-tools",
					Description = "Dịch vụ sửa xe máy, vá lốp, thay nhớt, cứu hộ xe máy",
					Status = Status.Active.ToString()
				},
				new ServiceType
				{
					Id = Guid.Parse("11111111-1111-1111-1111-111111111129"),
					Name = "Sửa ô tô",
					Icon = "fa-car",
					Description = "Garage sửa ô tô, thay lốp, bảo trì, sửa chữa khẩn cấp",
					Status = Status.Active.ToString()
				},
				new ServiceType
				{
					Id = Guid.Parse("11111111-1111-1111-1111-111111111130"),
					Name = "Cứu hộ giao thông",
					Icon = "fa-triangle-exclamation",
					Description = "Dịch vụ kéo xe, cứu hộ xe hỏng giữa đường",
					Status = Status.Active.ToString()
				},
				new ServiceType
				{
					Id = Guid.Parse("11111111-1111-1111-1111-111111111131"),
					Name = "Sửa điện thoại",
					Icon = "fa-mobile-alt",
					Description = "Thay màn hình, pin, sửa chữa phần mềm điện thoại",
					Status = Status.Active.ToString()		
				},
				new ServiceType
				{
					Id = Guid.Parse("11111111-1111-1111-1111-111111111132"),
					Name = "Sửa laptop/máy tính",
					Icon = "fa-laptop",
					Description = "Khắc phục lỗi laptop, cài đặt phần mềm, sửa phần cứng",
					Status = Status.Active.ToString()
				},
				new ServiceType
				{
					Id = Guid.Parse("11111111-1111-1111-1111-111111111133"),
					Name = "Sửa đồ điện gia dụng",
					Icon = "fa-plug",
					Description = "Dịch vụ sửa tủ lạnh, máy giặt, điều hòa, các thiết bị điện",
					Status = Status.Active.ToString()
				},
				new ServiceType
				{
					Id = Guid.Parse("11111111-1111-1111-1111-111111111134"),
					Name = "Thợ sửa khóa",
					Icon = "fa-key",
					Description = "Mở khóa khẩn cấp, làm lại chìa khóa, thay khóa cửa",
					Status = Status.Active.ToString()
				},
				new ServiceType
				{
					Id = Guid.Parse("11111111-1111-1111-1111-111111111135"),
					Name = "Sửa điện nước",
					Icon = "fa-bolt",
					Description = "Sửa chập cháy điện, sửa ống nước, vòi sen, lavabo",
					Status = Status.Active.ToString()
				}, new ServiceType
				{
					Id = Guid.Parse("11111111-1111-1111-1111-111111111136"),
					Name = "Siêu thị",
					Icon = "fa-store",
					Description = "Siêu thị tổng hợp bán đa dạng hàng hóa: thực phẩm, đồ gia dụng, quần áo",
					Status = Status.Active.ToString()
				},
				new ServiceType
				{
					Id = Guid.Parse("11111111-1111-1111-1111-111111111137"),
					Name = "Cửa hàng tiện lợi",
					Icon = "fa-shopping-basket",
					Description = "Cửa hàng 24/7 cung cấp đồ ăn nhanh, nước uống, vật dụng cá nhân",
					Status = Status.Active.ToString()
				},
				new ServiceType
				{
					Id = Guid.Parse("11111111-1111-1111-1111-111111111138"),
					Name = "Tạp hóa địa phương",
					Icon = "fa-store-alt",
					Description = "Cửa hàng tạp hóa quy mô nhỏ tại khu dân cư hoặc gần điểm du lịch",
					Status = Status.Active.ToString()
				},
				new ServiceType
				{
					Id = Guid.Parse("11111111-1111-1111-1111-111111111139"),
					Name = "Cửa hàng đặc sản",
					Icon = "fa-gift",
					Description = "Cửa hàng bán đặc sản vùng miền, quà tặng lưu niệm cho khách du lịch",
					Status = Status.Active.ToString()
				},
				new ServiceType
				{
					Id = Guid.Parse("11111111-1111-1111-1111-111111111140"),
					Name = "Cửa hàng mỹ phẩm",
					Icon = "fa-pump-soap",
					Description = "Bán mỹ phẩm, đồ skincare, sản phẩm làm đẹp, chăm sóc cá nhân",
					Status = Status.Active.ToString()
				},
				new ServiceType
				{
					Id = Guid.Parse("11111111-1111-1111-1111-111111111141"),
					Name = "Cửa hàng du lịch",
					Icon = "fa-suitcase-rolling",
					Description = "Vật dụng du lịch: bản đồ, nón, túi chống nước, pin sạc, áo mưa, balo",
					Status = Status.Active.ToString()
				});
		}
	}
}

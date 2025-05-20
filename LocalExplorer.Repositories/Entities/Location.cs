 namespace LocalExplorer.Repositories.Entities
{
	public class Location : BaseEntity
	{
		public string CountryName{ get; set; }
		public string CountryCode { get; set; }
		public string ProvinceName { get; set; }
		public string ProvinceCode { get; set; }
		public string DistrictName { get; set; }
		public string DistrictCode { get; set; }
		public string WardName { get; set; }
		public string WardCode { get; set; }
		public string AddressDetail { get; set; }
		public double? Latitude { get; set; }
		public double? Longitude { get; set; }
		public string Status { get; set; }
		public Guid BusinessId { get; set; }
		public virtual Business Business { get; set; }
	}
}

using System.Runtime.Serialization;

namespace LocalExplorer.Core.Enums
{
	public enum RoleEnum
	{
		[EnumMember(Value = "Business")]
		Business,

		[EnumMember(Value = "Traveler")]
		Traveler,

		[EnumMember(Value = "Admin")]
		Admin,
	}
}

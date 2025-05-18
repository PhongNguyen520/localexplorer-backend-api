using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalExplorer.Services.DTOs.AuthenDTO
{
	public class BusinessRegisterRequest
	{
		[Required(ErrorMessage = "First Name is required")]
		[MinLength(2, ErrorMessage = "First Name must be at least 2 characters long")]
		[MaxLength(50, ErrorMessage = "First Name cannot exceed 50 characters")]
		public string FirstName { get; set; } = null!;

		[Required(ErrorMessage = "Last Name is required")]
		[MinLength(2, ErrorMessage = "Last Name must be at least 2 characters long")]
		[MaxLength(50, ErrorMessage = "Last Name cannot exceed 50 characters")]
		public string LastName { get; set; } = null!;

		[Required(ErrorMessage = "Email is required")]
		[EmailAddress(ErrorMessage = "Invalid email format")]
		public string Email { get; set; } = null!;

		[Required(ErrorMessage = "Phone number is required!")]
		[Phone(ErrorMessage = "Invalid Phone Number!")]
		[RegularExpression(@"^0([0-9]{9})$", ErrorMessage = "Invalid Phone Number! Must be 10 digits and start with 0")]
		public string PhoneNumber { get; set; } = null!;

		[Required(ErrorMessage = "Password is required")]
		[MinLength(6, ErrorMessage = "Password must be at least 6 characters long")]
		[MaxLength(100, ErrorMessage = "Password cannot exceed 100 characters")]
		public string Password { get; set; } = null!;

		[Required(ErrorMessage = "Date of Birth is required")]
		[DataType(DataType.Date, ErrorMessage = "Invalid date format!")]
		public DateTime DOB { get; set; }
		[Required(ErrorMessage = "First Name is required")]
		[MinLength(2, ErrorMessage = "First Name must be at least 2 characters long")]
		[MaxLength(50, ErrorMessage = "First Name cannot exceed 50 characters")]
		public string Name { get; set; }
		[Required(ErrorMessage = "First Name is required")]
		[MinLength(2, ErrorMessage = "First Name must be at least 2 characters long")]
		[MaxLength(50, ErrorMessage = "First Name cannot exceed 50 characters")]
		public string Introduction { get; set; }
		[Required(ErrorMessage = "First Name is required")]
		[MinLength(2, ErrorMessage = "First Name must be at least 2 characters long")]
		[MaxLength(50, ErrorMessage = "First Name cannot exceed 50 characters")]
		public string Description { get; set; }
		[Required(ErrorMessage = "First Name is required")]
		[MinLength(2, ErrorMessage = "First Name must be at least 2 characters long")]
		[MaxLength(50, ErrorMessage = "First Name cannot exceed 50 characters")]
		public string Logo { get; set; }
		[Required(ErrorMessage = "First Name is required")]
		[MinLength(2, ErrorMessage = "First Name must be at least 2 characters long")]
		[MaxLength(50, ErrorMessage = "First Name cannot exceed 50 characters")]
		public string Website { get; set; }
		[Required(ErrorMessage = "First Name is required")]
		[MinLength(2, ErrorMessage = "First Name must be at least 2 characters long")]
		[MaxLength(50, ErrorMessage = "First Name cannot exceed 50 characters")]
		public TimeOnly OpenTime { get; set; }
		[Required(ErrorMessage = "First Name is required")]
		[MinLength(2, ErrorMessage = "First Name must be at least 2 characters long")]
		[MaxLength(50, ErrorMessage = "First Name cannot exceed 50 characters")]
		public TimeOnly CloseTime { get; set; }
	}
}

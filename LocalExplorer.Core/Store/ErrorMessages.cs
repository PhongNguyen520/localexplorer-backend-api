using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalExplorer.Core.Store
{
	public static class ErrorMessages
	{
		#region Login Error
		public const string ErrorMessageIncorrectEmail = "The email you entered is incorrect.";
		public const string ErrorMessageIncorrectPassword = "The password you entered is incorrect.";
		public const string ErrorMessageUserDeleted = "This user was deleted.";
		public const string ErrorMessageUserIsUnactive = "This user is unactive.";
		#endregion

		#region Create Object Error
		public const string ErrorMessageServiceTypeExisted = "This service type is existed.";
		#endregion

		#region Business Error
		public const string ErrorMessageBusinessNotFound = "This business is not found.";
		#endregion

		public const string ErrorMessageNothingChange = "Nothings change.";
		public const string ErrorMessageNoPermission = "You do not have permission to access this resource.";
		public const string ErrorMessageInvalidAddressFormat = "The address cannot contain special characters except for commas and periods.";
		public const string ErrorMessageInvalidPhoneFormat = "The phone number must start with 0 and be 10 or 11 digits long.";
		public const string ErrorMessageUserNotFound = "The user could not be found.";
		public const string ErrorMessageInvalidAddress = "The address cannot be empty.";
		public const string ErrorMessageInvalidEmailFormat = "The email address format is invalid.";
		public const string ErrorMessageInvalidUsernameFormat = "The username cannot contain special characters.";
		public const string ErrorMessageAccountDisabled = "This account has been disabled.";
		public const string ErrorMessageUnauthorized = "The login credentials provided are incorrect.";
		public const string ErrorMessageUsernameTaken = "This username is already taken.";
		public const string ErrorMessageEmailTaken = "This email address is already in use.";
		public const string ErrorMessagePhoneTaken = "This phone number is already in use.";
		public const string ErrorMessageUserCreationFailed = "There was an error while creating the user.";
		public const string ErrorMessageWeakPassword = "The password is too weak. It must be at least 8 characters long and contain uppercase, lowercase letters, a special character, and a number.";
		public const string ErrorMessageInvalidEmail = "The email is invalid or not confirmed.";
		public const string ErrorMessagePasswordResetLinkSent = "A password reset link has been sent to your email.";
		public const string ErrorMessagePasswordResetSuccess = "Your password has been reset successfully.";
		public const string ErrorMessageResetPasswordError = "There was an error resetting the password.";
		public const string ErrorMessageEmailConfirmedSuccess = "Your email has been successfully confirmed.";
		public const string ErrorMessageEmailConfirmationError = "There was an error confirming your email.";
		public const string ErrorMessageInvalidToken = "The token provided is invalid.";
		public const string ErrorMessageMissingClaims = "The token is missing necessary claims.";
		public const string ErrorMessageRoleAssignmentFailed = "There was an error assigning a role to the user.";
		public const string ErrorMessageInvalidDateRange = "The end date must be after the start date.";
		public const string ErrorMessageValidationFailed = "Validation failed. Please check your inputs.";
		public const string ErrorMessageFileNotFound = "The file could not be found.";
		public const string ErrorMessageImageNotFound = "The image could not be found.";
		public const string ErrorMessageNameInUse = "This name is already in use.";
		public const string ErrorMessageSoftDeletedReply = "You cannot update a review that has been soft-deleted.";
		public const string ErrorMessageReviewAlreadyExists = "You have already reviewed this product.";
		public const string ErrorMessageInvalidRating = "The rating must be between 1 and 5.";
		public const string ErrorMessageReviewNotFoundSoftDeleted = "The review has been soft-deleted and cannot be updated.";
		public const string ErrorMessageInvalidBusinessName = "The Business name cannot be empty.";
		public const string ErrorMessageInvalidBusinessNameFormat = "The Business name contains invalid characters.";
		public const string ErrorMessageInvalidBusinessDescription = "The Business description cannot be empty.";
		public const string ErrorMessageInvalidFileType = "The file type is not supported.";
		public const string ErrorMessageUserAlreadyActive = "This user is already active.";
		public const string ErrorMessageTransactionNotFound = "No transactions found.";
	}
}

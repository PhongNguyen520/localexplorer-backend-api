using System.Net;

namespace LocalExplorer.Core.Base
{
	public class BaseException : Exception
	{
		public string? ErrorCode { get; set; }

		public object? ErrorMessage { get; set; }
		public BaseException(string errorCode, string message)
		{
			ErrorCode = errorCode;
			ErrorMessage = message;
		}
	}
}

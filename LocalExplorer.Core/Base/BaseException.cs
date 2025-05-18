using System.Net;

namespace LocalExplorer.Core.Base
{
	public class BaseException : Exception
	{
		public class ErrorException : Exception
		{
			public HttpStatusCode StatusCode { get; }

			public ErrorDetail ErrorDetail { get; }

			public ErrorException(HttpStatusCode statusCode, string errorCode, string message)
			{
				StatusCode = statusCode;
				ErrorDetail = new ErrorDetail
				{
					ErrorCode = errorCode,
					ErrorMessage = message
				};
			}
			public ErrorException(HttpStatusCode statusCode, ErrorDetail errorDetail)
			{
				StatusCode = statusCode;
				ErrorDetail = errorDetail;
			}
		}
		public class ErrorDetail
		{
			public string? ErrorCode { get; set; }

			public object? ErrorMessage { get; set; }
		}
	}
}

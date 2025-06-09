using LocalExplorer.Core.Utils;
using System.Net.Http.Json;
using System.Text.Json;

namespace LocalExplorer.Services.Services
{
	public class AIPlanAnalyzerService : IAIPlanAnalyzerService
	{
		private readonly HttpClient _httpClient;
		private readonly IConfiguration _configuration;
		private readonly IUnitOfWork _unitOfWork;

		public AIPlanAnalyzerService(HttpClient httpClient, IConfiguration configuration, IUnitOfWork unitOfWork)
		{
			_httpClient = httpClient;
			_configuration = configuration;
			_unitOfWork = unitOfWork;
		}

		public async Task<List<CreateDayRequest>> GenerateDaysFromScheduleAsync(CreateScheduleByAIRequest request)
		{
			var apiKey = _configuration["GoogleAI:ApiKey"];
			if (string.IsNullOrEmpty(apiKey))
			{
				throw new InvalidOperationException("GoogleAI:ApiKey không được tìm thấy trong cấu hình. Hãy đảm bảo bạn đã thiết lập User Secrets hoặc biến môi trường.");
			}

			var daysCount = (request.EndDate - request.StartDate).Days + 1;

			var listActivities = await _unitOfWork.GetRepository<ActivityType>().Entities.ToListAsync();
			var activityListText = string.Join("\n", listActivities.Select(x => $"- {x.Name}: {x.Id}"));
			// Prompt được thiết kế để Gemini trả về JSON
			var prompt = $@"
Bạn là trợ lý du lịch thông minh. Hãy tạo lịch trình chi tiết cho chuyến đi có các thông tin sau:

- Tên chuyến đi: {request.Name}
- Số ngày: {daysCount}
- Thời gian: từ ngày {request.StartDate:dd-MM-yyyy} đến ngày {request.EndDate:dd-MM-yyyy}
- Điểm đến: {request.Destination}
- Phương tiện: {request.Vehicle}
- Ngân sách: {request.Budget}$
- Số người tham gia: {request.MemberNumber}
- Nơi ở: {request.Accommodation}

Dưới đây là các loại hoạt động hợp lệ và `ActivityTypeId` tương ứng:
{activityListText}

Yêu cầu:
- Trả về **chuỗi JSON hợp lệ**, không thêm giải thích hay văn bản thừa, chỉ trả về JSON.
- Cấu trúc JSON phải là một mảng (List) của các đối tượng Ngày (Day).
- Mỗi đối tượng Ngày gồm:
    - Title (string)
    - DateTime (string, định dạng dd-MM-yyyy)
    - DayNumber (int)
    - Note (string)
    - Activities: danh sách các hoạt động
        - Timeline (string, **định dạng ""HH:mm"", ví dụ: ""08:00"", ""14:30""**)
        - Description (string)
        - Note (string)
        - ActivityTypeId (string)
        - District (string)
Ví dụ JSON bạn phải trả về:
[
    {{
        ""Title"": ""Ngày 1: Đến {request.Destination}"",
        ""DateTime"": ""{request.StartDate:dd-MM-yyyy}"",
        ""DayNumber"": 1,
        ""Note"": ""Khởi hành và check-in"",
        ""Activities"": [
            {{
                ""Timeline"": ""08:00"",
                ""Description"": ""Di chuyển đến sân bay"",
                ""Note"": ""Chuẩn bị giấy tờ"",
                ""ActivityTypeId"": ""00000000-0000-0000-0000-000000000000"",
                ""District"": ""Phường 1""
            }}
        ]
    }}
]
";

			// Tên mô hình Gemini (ví dụ: gemini-pro).
			// Kiểm tra các mô hình có sẵn và được phép sử dụng trong Google AI Studio.
			var modelName = "gemini-2.0-flash";

			// URL của Gemini API
			var apiUrl = $"https://generativelanguage.googleapis.com/v1beta/models/{modelName}:generateContent?key={apiKey}";

			// Cấu trúc request body cho Gemini API
			var requestBody = new
			{
				contents = new[]
				{
				new
				{
					parts = new[]
					{
						new { text = prompt }
					}
				}
			},
				generationConfig = new
				{
					// Điều chỉnh temperature để kiểm soát tính sáng tạo của AI
					// Giá trị thấp hơn (ví dụ: 0.2) sẽ làm cho phản hồi tập trung và ít ngẫu nhiên hơn
					// Giá trị cao hơn (ví dụ: 0.8) sẽ khuyến khích sự đa dạng hơn
					temperature = 0.5,
					maxOutputTokens = 2048 // Đảm bảo đủ token cho lịch trình dài
				}
				// Thêm safetySettings nếu cần, ví dụ:
				// safetySettings = new[]
				// {
				//     new { category = "HARM_CATEGORY_DANGEROUS_CONTENT", threshold = "BLOCK_NONE" },
				//     new { category = "HARM_CATEGORY_HARASSMENT", threshold = "BLOCK_NONE" },
				//     // ... các category khác
				// }
			};

			// Gửi yêu cầu POST đến Gemini API
			var response = await _httpClient.PostAsJsonAsync(apiUrl, requestBody);
			var json = await response.Content.ReadAsStringAsync();

			if (!response.IsSuccessStatusCode)
			{
				Console.WriteLine($"Lỗi từ Gemini API ({response.StatusCode}): {json}");
				throw new Exception($"Gemini API error {response.StatusCode}: {json}");
			}


			// Deserialize phản hồi từ Gemini
			var geminiApiResponse = JsonSerializer.Deserialize<GeminiResponseModel>(json, new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true // Cho phép khớp tên thuộc tính không phân biệt chữ hoa chữ thường
			});

			// Lấy chuỗi JSON lịch trình từ phản hồi của Gemini
			var generatedText = geminiApiResponse?.Candidates?.FirstOrDefault()?.Content?.Parts?.FirstOrDefault()?.Text;

			if (string.IsNullOrEmpty(generatedText))
			{
				throw new Exception("Không nhận được nội dung lịch trình hợp lệ từ Gemini API.");
			}

			// Debug text trả về
			Console.WriteLine("Nội dung AI (Gemini) trả về:\n" + generatedText);

			// Gemini đôi khi có thể thêm dấu `json` hoặc các ký tự khác vào đầu/cuối chuỗi JSON.
			// Cần loại bỏ chúng để đảm bảo chuỗi là JSON hợp lệ.
			if (generatedText.StartsWith("```json"))
			{
				generatedText = generatedText.Substring("```json".Length);
			}
			if (generatedText.EndsWith("```"))
			{
				generatedText = generatedText.Substring(0, generatedText.Length - "```".Length);
			}
			// Thêm các xử lý làm sạch khác nếu cần, ví dụ: cắt bỏ khoảng trắng thừa
			generatedText = generatedText.Trim();


			// Deserialize chuỗi JSON lịch trình sang List<GetDayResponse>
			try
			{
				// Sử dụng JsonSerializerOptions để cấu hình quá trình deserialize nếu cần
				var options = new JsonSerializerOptions
				{
					Converters = 
					{ 
						new DateTimeJsonConverter(),
						new TimeOnlyJsonConverter(),
					},
					PropertyNameCaseInsensitive = true, // Phù hợp với C# conventions
					ReadCommentHandling = JsonCommentHandling.Skip // Bỏ qua comment nếu có
				};
				return JsonSerializer.Deserialize<List<CreateDayRequest>>(generatedText, options)
					   ?? new List<CreateDayRequest>();
			}
			catch (JsonException ex)
			{
				Console.WriteLine($"Lỗi JSON deserialize: {ex.Message}");
				Console.WriteLine($"Chuỗi JSON gây lỗi: {generatedText}");
				throw new Exception("Lỗi khi deserialize kết quả AI (Gemini) sang List<CreateDayRequest>. Chuỗi JSON không hợp lệ: " + ex.Message, ex);
			}
			catch (Exception ex)
			{

				throw new Exception("Lỗi không mong muốn khi xử lý kết quả từ Gemini: " + ex.Message, ex);
			}
		}


		// Định nghĩa các lớp để parse phản hồi từ Gemini API
		// Đây là cấu trúc cơ bản, bạn có thể cần điều chỉnh nếu phản hồi phức tạp hơn
		public class GeminiResponseModel
		{
			public List<Candidate>? Candidates { get; set; }
		}

		public class Candidate
		{
			public Content? Content { get; set; }
			public string? FinishReason { get; set; }
			public int Index { get; set; }
			public List<SafetyRating>? SafetyRatings { get; set; }
		}

		public class Content
		{
			public string? Role { get; set; }
			public List<Part>? Parts { get; set; }
		}

		public class Part
		{
			public string? Text { get; set; }
		}

		public class SafetyRating
		{
			public string? Category { get; set; }
			public string? Probability { get; set; }
		}
	}
}

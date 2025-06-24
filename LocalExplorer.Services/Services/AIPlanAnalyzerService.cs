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

			var generatedText = await CallGeminiApiAsync(prompt);

			// Debug text trả về
			Console.WriteLine("Nội dung AI (Gemini) trả về:\n" + generatedText);

            generatedText = CleanJsonFromGemini(generatedText);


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

        private async Task<string> CallGeminiApiAsync(string prompt)
        {
            var apiKey = _configuration["GoogleAI:ApiKey"];
            var modelName = "gemini-2.0-flash";
            var apiUrl = $"https://generativelanguage.googleapis.com/v1beta/models/{modelName}:generateContent?key={apiKey}";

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
                    temperature = 0.5,
                    maxOutputTokens = 4096
                }
            };

            var response = await _httpClient.PostAsJsonAsync(apiUrl, requestBody);
            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Gemini API error {response.StatusCode}: {json}");

            var geminiResponse = JsonSerializer.Deserialize<GeminiResponseModel>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return geminiResponse?.Candidates?.FirstOrDefault()?.Content?.Parts?.FirstOrDefault()?.Text
                   ?? throw new Exception("Gemini API không trả về nội dung.");
        }

        private string CleanJsonFromGemini(string rawText)
        {
            if (rawText.StartsWith("```json"))
                rawText = rawText.Substring("```json".Length);
            if (rawText.EndsWith("```"))
                rawText = rawText.Substring(0, rawText.Length - "```".Length);

            return rawText.Trim();
        }
    }
}

namespace LocalExplorer.Services.DTOs.GeminiDTO
{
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

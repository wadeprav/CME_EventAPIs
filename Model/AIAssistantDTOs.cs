using System;
using System.Collections.Generic;

namespace CME.Model
{
    public class AIChatRequestDto
    {
        public string Message { get; set; } = string.Empty;
        public string? EmailId { get; set; }
        public string? UserRole { get; set; } // Doctor, Organizer, Admin
        public string? PreferredCity { get; set; }
        public string? Specialization { get; set; }
    }

    public class AIChatResponseDto
    {
        public int Status { get; set; } = 200;
        public string Reply { get; set; } = string.Empty;
        public List<string> SuggestedFollowUps { get; set; } = new List<string>();
        public object? ContextData { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }

    public class CMERecommendationRequestDto
    {
        public string? EmailId { get; set; }
        public string? Specialization { get; set; }
        public string? City { get; set; }
        public int MinCredits { get; set; } = 0;
    }

    public class DraftAgendaRequestDto
    {
        public string Title { get; set; } = string.Empty;
        public string Speciality { get; set; } = string.Empty;
        public int DurationDays { get; set; } = 1;
        public string TargetAudience { get; set; } = "Doctors & Consultants";
    }

    public class LogAnalysisResponseDto
    {
        public int Status { get; set; } = 200;
        public string LogFileName { get; set; } = string.Empty;
        public int TotalLogEntries { get; set; }
        public int ErrorCount { get; set; }
        public string Summary { get; set; } = string.Empty;
        public List<string> ExtractedErrors { get; set; } = new List<string>();
        public List<string> RecommendedFixes { get; set; } = new List<string>();
        public DateTime AnalyzedAt { get; set; } = DateTime.UtcNow;
    }
}

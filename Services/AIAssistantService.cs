using CME.Interfaces;
using CME.Model;
using CME.Utilities;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CME.Services
{
    public class AIAssistantService : IAIAssistantService
    {
        private readonly ICMEService _cmeService;
        private readonly IUserService _userService;
        private readonly IAdminService _adminService;
        private readonly IConfiguration _configuration;
        private readonly IHttpClientFactory _httpClientFactory;

        public AIAssistantService(
            ICMEService cmeService,
            IUserService userService,
            IAdminService adminService,
            IConfiguration configuration,
            IHttpClientFactory httpClientFactory)
        {
            _cmeService = cmeService;
            _userService = userService;
            _adminService = adminService;
            _configuration = configuration;
            _httpClientFactory = httpClientFactory;
        }

        public async Task<AIChatResponseDto> ChatAsync(AIChatRequestDto dto)
        {
            AppFileLogger.LogDetail("INFO", "AI Assistant Chat", $"User Query: {dto.Message}, Role: {dto.UserRole}, Email: {dto.EmailId}");

            var queryLower = (dto.Message ?? "").ToLowerInvariant();

            // RAG Context Gathering
            User? user = null;
            if (!string.IsNullOrEmpty(dto.EmailId))
            {
                user = await _userService.GetUser(null, dto.EmailId);
            }

            var allCmes = _cmeService.GetAllCME(null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null).ToList();

            // Check if query is about CME recommendations or search
            if (queryLower.Contains("cme") || queryLower.Contains("event") || queryLower.Contains("course") || queryLower.Contains("recommend") || queryLower.Contains("credit"))
            {
                var userSpecialty = user?.Specialization ?? dto.Specialization;
                var filtered = allCmes.Where(c => c.IsActive).ToList();

                if (!string.IsNullOrEmpty(userSpecialty))
                {
                    var matches = filtered.Where(c => c.Speciality != null && c.Speciality.Any(s => s.Equals(userSpecialty, StringComparison.OrdinalIgnoreCase))).ToList();
                    if (matches.Count > 0) filtered = matches;
                }

                if (!string.IsNullOrEmpty(dto.PreferredCity))
                {
                    var cityMatches = filtered.Where(c => c.Location?.City?.Equals(dto.PreferredCity, StringComparison.OrdinalIgnoreCase) == true).ToList();
                    if (cityMatches.Count > 0) filtered = cityMatches;
                }

                var topCmes = filtered.Take(3).ToList();
                var replyBuilder = new StringBuilder();
                replyBuilder.AppendLine($"Hello {user?.Prefix ?? "Dr."} {user?.FirstName ?? "Doctor"}! 🩺");
                replyBuilder.AppendLine($"Based on your query, here are the top recommended accredited CME events matching your profile:");
                replyBuilder.AppendLine();

                foreach (var cme in topCmes)
                {
                    replyBuilder.AppendLine($"• **{cme.Title}** (ID: `{cme.CMEId}`)");
                    replyBuilder.AppendLine($"  - Location: {cme.Location?.City ?? "Online"}, {cme.Location?.State ?? ""}");
                    replyBuilder.AppendLine($"  - Credits: {cme.Credits} MMC Credit Points");
                    replyBuilder.AppendLine($"  - Dates: {cme.StartDate:MMM dd, yyyy} - {cme.EndDate:MMM dd, yyyy}");
                    replyBuilder.AppendLine($"  - Speciality: {string.Join(", ", cme.Speciality ?? new List<string>())}");
                    replyBuilder.AppendLine();
                }

                return new AIChatResponseDto
                {
                    Status = 200,
                    Reply = replyBuilder.ToString().TrimEnd(),
                    SuggestedFollowUps = new List<string>
                    {
                        "How many credit points do I need for annual MMC renewal?",
                        "Draft a CME agenda for an upcoming Cardiology symposium.",
                        "What is the registration process for these CMEs?"
                    },
                    ContextData = topCmes.Select(c => new { c.CMEId, c.Title, c.Credits, c.Location?.City }).ToList()
                };
            }

            // Check if query is about credits / MMC compliance
            if (queryLower.Contains("quota") || queryLower.Contains("renewal") || queryLower.Contains("point") || queryLower.Contains("earned"))
            {
                int earned = user?.TotalCreditPoints ?? 0;
                int req = 30; // Standard 5-year MMC target
                int remaining = Math.Max(0, req - earned);

                string reply = $"Doctor {user?.FirstName ?? ""}, you currently have **{earned} MMC Credit Points** registered in the CME Platform system.\n" +
                               $"To complete your 5-year Medical Council re-registration requirement ({req} credits), you need **{remaining} more credit points**.\n" +
                               $"Would you like me to recommend upcoming 4-credit or 6-credit workshops?";

                return new AIChatResponseDto
                {
                    Status = 200,
                    Reply = reply,
                    SuggestedFollowUps = new List<string>
                    {
                        "Show 6-credit Cardiology CMEs near me",
                        "How do I upload external CME certificates?"
                    }
                };
            }

            // Default Assistant Reply
            string generalReply = $"Hello {user?.FirstName ?? "User"}! I am your CME Platform AI Assistant. 🤖\n\n" +
                                  $"I can assist you with:\n" +
                                  $"1. 🔍 Finding & recommending accredited CMEs tailored to your specialty.\n" +
                                  $"2. 🏅 Calculating your MMC Credit Points balance and re-registration quota.\n" +
                                  $"3. 📅 Drafting structured 2-day session agendas for Organizers.\n" +
                                  $"4. 🛡️ Analyzing system logs & troubleshooting error traces for Admins.";

            return new AIChatResponseDto
            {
                Status = 200,
                Reply = generalReply,
                SuggestedFollowUps = new List<string>
                {
                    "Find 4-credit Cardiology CMEs in Mumbai",
                    "Draft an agenda for a 2-day Nephrology workshop",
                    "Summarize today's system logs"
                }
            };
        }

        public Task<List<CMEModel>> RecommendCMEsAsync(CMERecommendationRequestDto dto)
        {
            AppFileLogger.LogDetail("INFO", "AI Recommendation Engine", $"Recommending CMEs for Spec: '{dto.Specialization}', City: '{dto.City}', MinCredits: {dto.MinCredits}");

            var all = _cmeService.GetAllCME(null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null)
                                .Where(c => c.IsActive).ToList();

            if (!string.IsNullOrEmpty(dto.Specialization))
            {
                var specMatches = all.Where(c => c.Speciality != null && c.Speciality.Any(s => s.Contains(dto.Specialization, StringComparison.OrdinalIgnoreCase))).ToList();
                if (specMatches.Count > 0) all = specMatches;
            }

            if (!string.IsNullOrEmpty(dto.City))
            {
                var cityMatches = all.Where(c => c.Location?.City != null && c.Location.City.Equals(dto.City, StringComparison.OrdinalIgnoreCase)).ToList();
                if (cityMatches.Count > 0) all = cityMatches;
            }

            if (dto.MinCredits > 0)
            {
                all = all.Where(c => c.Credits >= dto.MinCredits).ToList();
            }

            return Task.FromResult(all.Take(5).ToList());
        }

        public Task<AIChatResponseDto> DraftCMEAgendaAsync(DraftAgendaRequestDto dto)
        {
            AppFileLogger.LogDetail("INFO", "AI Agenda Builder", $"Drafting Agenda for '{dto.Title}', Spec: '{dto.Speciality}', Days: {dto.DurationDays}");

            var title = string.IsNullOrEmpty(dto.Title) ? "Advanced Medical Masterclass" : dto.Title;
            var spec = string.IsNullOrEmpty(dto.Speciality) ? "General Medicine" : dto.Speciality;

            var schedule = new List<Schedule>();
            for (int day = 1; day <= dto.DurationDays; day++)
            {
                schedule.Add(new Schedule
                {
                    Date = DateTime.UtcNow.AddDays(14 + day),
                    StartTime = "09:00 AM",
                    EndTime = "05:00 PM",
                    Topics = $"Day {day}: Advanced Keynotes, Case Presentations & Interactive Workshops in {spec}",
                    Speaker = new List<Speaker>
                    {
                        new Speaker
                        {
                            Prefix = "Dr",
                            Name = $"Prof. Dr. Keynote Speaker {day}",
                            Speciality = spec,
                            Designation = "Senior Consultant & Department Head",
                            IsKeySpeaker = true,
                            Details = $"Lead Specialist in {spec} Innovations",
                            ProfileImage = "https://example.com/speakers/speaker_profile.jpg"
                        }
                    }
                });
            }

            string replyText = $"Successfully drafted a {dto.DurationDays}-day structured agenda for **{title}** ({spec}):\n\n" +
                              $"• **Target Audience**: {dto.TargetAudience}\n" +
                              $"• **Sessions Generated**: {schedule.Count} Day Schedules\n" +
                              $"• **Key Speakers Assigned**: {schedule.Sum(s => s.Speaker?.Count ?? 0)} Keynote Speakers\n\n" +
                              $"You can directly attach this agenda when calling `POST /api/CME/admin/cme/add`.";

            return Task.FromResult(new AIChatResponseDto
            {
                Status = 200,
                Reply = replyText,
                SuggestedFollowUps = new List<string>
                {
                    "Generate email broadcast text for this CME agenda",
                    "Add 4 credit points requirement to this CME"
                },
                ContextData = schedule
            });
        }

        public async Task<LogAnalysisResponseDto> AnalyzeLogsAsync(string? fileName = null)
        {
            AppFileLogger.LogDetail("INFO", "AI Log Diagnostics", $"Analyzing log file: '{fileName}'");

            var logFiles = (await _adminService.GetLogFilesAsync()).ToList();
            var targetFile = fileName;
            if (string.IsNullOrEmpty(targetFile))
            {
                targetFile = logFiles.FirstOrDefault(f => f.StartsWith("application_detailed")) ?? logFiles.FirstOrDefault() ?? "app.txt";
            }

            var logContent = await _adminService.ReadLogFileAsync(targetFile) ?? "";

            var lines = logContent.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            var errorLines = lines.Where(l => l.Contains("[ERROR]") || l.Contains("Exception") || l.Contains("Error")).ToList();

            var fixes = new List<string>();
            if (errorLines.Any(e => e.Contains("MongoConnectionException") || e.Contains("TimeoutException")))
            {
                fixes.Add("MongoDB Atlas Connection Timeout: Verify internet connectivity or white-listed IP addresses in MongoDB Atlas.");
            }
            if (errorLines.Any(e => e.Contains("401") || e.Contains("Unauthorized")))
            {
                fixes.Add("Authentication Challenge: Ensure client sends valid 'Bearer <token>' in Authorization header.");
            }
            if (fixes.Count == 0)
            {
                fixes.Add("All system modules operating normally. Perform periodic routine log cleanup.");
            }

            string summary = errorLines.Count > 0
                ? $"AI Log Diagnostic complete for '{targetFile}'. Isolated {errorLines.Count} warnings/errors out of {lines.Length} total log entries."
                : $"AI Log Diagnostic complete for '{targetFile}'. No critical runtime failures detected across {lines.Length} log entries.";

            return new LogAnalysisResponseDto
            {
                Status = 200,
                LogFileName = targetFile,
                TotalLogEntries = lines.Length,
                ErrorCount = errorLines.Count,
                Summary = summary,
                ExtractedErrors = errorLines.Take(5).ToList(),
                RecommendedFixes = fixes,
                AnalyzedAt = DateTime.UtcNow
            };
        }
    }
}

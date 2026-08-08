using CME.Interfaces;
using CME.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CME.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AIAssistantController : ControllerBase
    {
        private readonly IAIAssistantService _aiAssistantService;

        public AIAssistantController(IAIAssistantService aiAssistantService)
        {
            _aiAssistantService = aiAssistantService;
        }

        /// <summary>
        /// Conversational AI Assistant Chat Endpoint for Doctors, Organizers & Admins.
        /// </summary>
        [HttpPost("chat")]
        [ProducesResponseType(typeof(AIChatResponseDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> Chat([FromBody] AIChatRequestDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Message))
            {
                return BadRequest(new { status = 400, message = "Please provide a valid message query for the AI Assistant." });
            }

            var result = await _aiAssistantService.ChatAsync(dto);
            return Ok(result);
        }

        /// <summary>
        /// AI-powered CME Event Recommendation Engine.
        /// </summary>
        [HttpPost("recommend-cmes")]
        [ProducesResponseType(typeof(List<CMEModel>), StatusCodes.Status200OK)]
        public async Task<IActionResult> RecommendCMEs([FromBody] CMERecommendationRequestDto dto)
        {
            var result = await _aiAssistantService.RecommendCMEsAsync(dto ?? new CMERecommendationRequestDto());
            return Ok(new { status = 200, count = result.Count, data = result });
        }

        /// <summary>
        /// AI Organizer Copilot: Generate structured multi-session event agenda schedules.
        /// </summary>
        [HttpPost("draft-agenda")]
        [ProducesResponseType(typeof(AIChatResponseDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> DraftAgenda([FromBody] DraftAgendaRequestDto dto)
        {
            var result = await _aiAssistantService.DraftCMEAgendaAsync(dto ?? new DraftAgendaRequestDto());
            return Ok(result);
        }

        /// <summary>
        /// AI Admin Copilot: Read and analyze detailed application text logs for errors & fixes.
        /// </summary>
        [HttpGet("analyze-logs")]
        [ProducesResponseType(typeof(LogAnalysisResponseDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> AnalyzeLogs([FromQuery] string? fileName = null)
        {
            var result = await _aiAssistantService.AnalyzeLogsAsync(fileName);
            return Ok(result);
        }
    }
}

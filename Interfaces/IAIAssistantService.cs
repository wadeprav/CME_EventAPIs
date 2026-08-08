using CME.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CME.Interfaces
{
    public interface IAIAssistantService
    {
        Task<AIChatResponseDto> ChatAsync(AIChatRequestDto dto);
        Task<List<CMEModel>> RecommendCMEsAsync(CMERecommendationRequestDto dto);
        Task<AIChatResponseDto> DraftCMEAgendaAsync(DraftAgendaRequestDto dto);
        Task<LogAnalysisResponseDto> AnalyzeLogsAsync(string? fileName = null);
    }
}

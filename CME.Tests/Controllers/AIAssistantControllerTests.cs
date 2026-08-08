using CME.Controllers;
using CME.Interfaces;
using CME.Model;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace CME.Tests.Controllers
{
    public class AIAssistantControllerTests
    {
        private readonly Mock<IAIAssistantService> _aiServiceMock;
        private readonly AIAssistantController _controller;

        public AIAssistantControllerTests()
        {
            _aiServiceMock = new Mock<IAIAssistantService>();
            _controller = new AIAssistantController(_aiServiceMock.Object);
        }

        [Fact]
        public async Task Chat_ReturnsBadRequest_WhenMessageIsEmpty()
        {
            // Act
            var result = await _controller.Chat(new AIChatRequestDto { Message = "" });

            // Assert
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.NotNull(badRequest.Value);
        }

        [Fact]
        public async Task Chat_ReturnsOkWithResponse_WhenQueryIsValid()
        {
            // Arrange
            var responseDto = new AIChatResponseDto
            {
                Status = 200,
                Reply = "Recommended 4-credit Cardiology CMEs."
            };
            _aiServiceMock.Setup(s => s.ChatAsync(It.IsAny<AIChatRequestDto>())).ReturnsAsync(responseDto);

            // Act
            var result = await _controller.Chat(new AIChatRequestDto { Message = "Find Cardiology CMEs" });

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<AIChatResponseDto>(okResult.Value);
            Assert.Equal(200, response.Status);
            Assert.Contains("Cardiology", response.Reply);
        }

        [Fact]
        public async Task RecommendCMEs_ReturnsOkWithList()
        {
            // Arrange
            var cmeList = new List<CMEModel>
            {
                new CMEModel { CMEId = "CME_TEST_001", Title = "Cardiology Masterclass", Credits = 6 }
            };
            _aiServiceMock.Setup(s => s.RecommendCMEsAsync(It.IsAny<CMERecommendationRequestDto>())).ReturnsAsync(cmeList);

            // Act
            var result = await _controller.RecommendCMEs(new CMERecommendationRequestDto { Specialization = "Cardiology" });

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }

        [Fact]
        public async Task DraftAgenda_ReturnsOkWithAgenda()
        {
            // Arrange
            var responseDto = new AIChatResponseDto
            {
                Status = 200,
                Reply = "Drafted 2-day agenda schedule."
            };
            _aiServiceMock.Setup(s => s.DraftCMEAgendaAsync(It.IsAny<DraftAgendaRequestDto>())).ReturnsAsync(responseDto);

            // Act
            var result = await _controller.DraftAgenda(new DraftAgendaRequestDto { Title = "Nephrology Workshop", DurationDays = 2 });

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<AIChatResponseDto>(okResult.Value);
            Assert.Equal(200, response.Status);
        }

        [Fact]
        public async Task AnalyzeLogs_ReturnsOkWithLogSummary()
        {
            // Arrange
            var logSummary = new LogAnalysisResponseDto
            {
                Status = 200,
                LogFileName = "application_detailed_2026-08-08.txt",
                ErrorCount = 0,
                Summary = "Log analysis complete."
            };
            _aiServiceMock.Setup(s => s.AnalyzeLogsAsync(It.IsAny<string>())).ReturnsAsync(logSummary);

            // Act
            var result = await _controller.AnalyzeLogs("application_detailed_2026-08-08.txt");

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<LogAnalysisResponseDto>(okResult.Value);
            Assert.Equal("application_detailed_2026-08-08.txt", response.LogFileName);
        }
    }
}

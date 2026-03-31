using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

// Adjust namespace if needed
namespace GoalsApi.Tests
{
    public class GoalsControllerTests
    {
        private readonly Mock<IGoalService> _mockGoalService;
        private readonly GoalsController _controller;

        public GoalsControllerTests()
        {
            _mockGoalService = new Mock<IGoalService>();
            _controller = new GoalsController(_mockGoalService.Object);
        }

        [Fact]
        public async Task GetGoalsForUser_ReturnsOk_WithGoals()
        {
            // Arrange
            var userId = "user123";

            var mockGoals = new List<Goal>
            {
                new Goal { Id = 1, Name = "Save Money" },
                new Goal { Id = 2, Name = "Buy House" }
            };

            _mockGoalService
                .Setup(service => service.GetGoalsForUser(userId))
                .ReturnsAsync(mockGoals);

            // Act
            var result = await _controller.GetGoalsForUser(userId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var goals = Assert.IsType<List<Goal>>(okResult.Value);

            Assert.Equal(2, goals.Count);
        }

        [Fact]
        public async Task GetGoalsForUser_ReturnsNotFound_WhenGoalsAreNull()
        {
            // Arrange
            var userId = "user123";

            _mockGoalService
                .Setup(service => service.GetGoalsForUser(userId))
                .ReturnsAsync((List<Goal>)null);

            // Act
            var result = await _controller.GetGoalsForUser(userId);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task GetGoalsForUser_ReturnsNotFound_WhenGoalsAreEmpty()
        {
            // Arrange
            var userId = "user123";

            _mockGoalService
                .Setup(service => service.GetGoalsForUser(userId))
                .ReturnsAsync(new List<Goal>());

            // Act
            var result = await _controller.GetGoalsForUser(userId);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }
    }

    // Dummy models/interfaces (only needed if portal compiles this file standalone)

    public interface IGoalService
    {
        Task<List<Goal>> GetGoalsForUser(string userId);
    }

    public class Goal
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class GoalsController : ControllerBase
    {
        private readonly IGoalService _goalService;

        public GoalsController(IGoalService goalService)
        {
            _goalService = goalService;
        }

        public async Task<IActionResult> GetGoalsForUser(string userId)
        {
            var goals = await _goalService.GetGoalsForUser(userId);

            if (goals == null || goals.Count == 0)
                return NotFound();

            return Ok(goals);
        }
    }
}
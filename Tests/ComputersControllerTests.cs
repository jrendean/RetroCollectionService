using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using VintageComputerCatalog.Api.Controllers;
using VintageComputerCatalog.Api.Data;
using VintageComputerCatalog.Api.Models;
using Xunit;

namespace VintageComputerCatalog.Api.Tests
{
    public class ComputersControllerTests
    {
        private readonly ComputersController _controller;
        private readonly Mock<IRepository<Computer>> _mockRepository;
        private readonly Mock<ILogger<ComputersController>> _mockLogger;

        public ComputersControllerTests()
        {
            _mockRepository = new Mock<IRepository<Computer>>();
            _mockLogger = new Mock<ILogger<ComputersController>>();
            _controller = new ComputersController(_mockRepository.Object, _mockLogger.Object);
        }

        [Fact]
        public async Task GetComputers_ReturnsOkResult()
        {
            // Arrange
            var computers = new List<Computer>
            {
                new Computer { Id = 1, Name = "Commodore 64", Year = 1982 },
                new Computer { Id = 2, Name = "Apple II", Year = 1977 }
            };
            _mockRepository.Setup(repo => repo.GetAllAsync()).ReturnsAsync(computers);

            // Act
            var result = await _controller.GetComputers();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnComputers = Assert.IsAssignableFrom<IEnumerable<Computer>>(okResult.Value);
            Assert.Equal(2, returnComputers.Count());
        }

        [Fact]
        public async Task GetComputer_ReturnsNotFound_WhenComputerDoesNotExist()
        {
            // Arrange
            _mockRepository.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync((Computer)null);

            // Act
            var result = await _controller.GetComputer(1);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task CreateComputer_ReturnsCreatedAtActionResult()
        {
            // Arrange
            var newComputer = new Computer { Name = "Atari ST", Year = 1985 };
            _mockRepository.Setup(repo => repo.AddAsync(newComputer)).ReturnsAsync(newComputer);

            // Act
            var result = await _controller.CreateComputer(newComputer);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal("GetComputer", createdResult.ActionName);
            Assert.IsType<Computer>(createdResult.Value);
        }

        [Fact]
        public async Task UpdateComputer_ReturnsNotFound_WhenComputerDoesNotExist()
        {
            // Arrange
            var updatedComputer = new Computer { Id = 1, Name = "Updated Computer", Year = 2020 };
            _mockRepository.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync((Computer)null);

            // Act
            var result = await _controller.UpdateComputer(1, updatedComputer);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task DeleteComputer_ReturnsOkResult_WhenComputerIsDeleted()
        {
            // Arrange
            var computerId = 1;
            _mockRepository.Setup(repo => repo.GetByIdAsync(computerId)).ReturnsAsync(new Computer { Id = computerId });
            _mockRepository.Setup(repo => repo.DeleteAsync(computerId)).Returns(Task.CompletedTask);

            // Act
            var result = await _controller.DeleteComputer(computerId);

            // Assert
            Assert.IsType<OkResult>(result);
        }
    }
}
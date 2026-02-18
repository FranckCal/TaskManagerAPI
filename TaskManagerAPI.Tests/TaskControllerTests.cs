using Moq;
using Xunit;
using Microsoft.AspNetCore.Mvc;
using TaskManagerAPI.Controllers;
using TaskManagerAPI.Models;
using TaskManagerAPI.Services;
using TaskManagerAPI.DTOs;

namespace TaskManagerAPI.Tests
{
    public class TasksControllerTests
    {
        private readonly Mock<ITaskService> _serviceMock;
        private readonly TasksController _controller;

        public TasksControllerTests()
        {
            // On crée un "faux" service
            _serviceMock = new Mock<ITaskService>();
            // On l'injecte dans le contrôleur
            _controller = new TasksController(_serviceMock.Object);
        }

        [Fact]
        public async Task GetById_ShouldReturnNotFound_WhenTaskDoesNotExist()
        {
            // Arrange : on configure le mock pour renvoyer null
            _serviceMock.Setup(s => s.GetByIdAsync(999)).ReturnsAsync((TodoTask)null!);

            // Act : on appelle la méthode
            var result = await _controller.GetById(999);

            // Assert : on vérifie que c'est bien un 404
            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public async Task Create_ShouldReturnCreatedAtAction()
        {
            // Arrange
            // 1. On crée le DTO que l'utilisateur envoie (ce qui entre dans le contrôleur)
            var taskDto = new TaskCreateDto { Title = "Test Unit", Description = "Test Desc", Urgency = Urgency.High }; //Hight

            // 2. On crée l'entité que le service est censé renvoyer (avec son ID généré)
            var createdTask = new TodoTask { Id = 1, Title = "Test Unit", Description = "Test Desc", Urgency = Urgency.High};

            // On mock le service pour qu'il accepte n'importe quelle TodoTask et renvoie notre entité complète
            _serviceMock.Setup(s => s.CreateAsync(It.IsAny<TodoTask>()))
                        .ReturnsAsync(createdTask);

            // Act
            // On passe le DTO au contrôleur
            var result = await _controller.Create(taskDto);

            // Assert
            var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(201, createdAtActionResult.StatusCode);

            // Optionnel : vérifier que l'objet renvoyé est bien le bon
            var returnValue = Assert.IsType<TaskReadDto>(createdAtActionResult.Value);
            Assert.Equal(createdTask.Id, returnValue.Id);
            Assert.Equal("High", returnValue.Urgency);
        }

        [Fact]
        public async Task Delete_ShouldReturnBadRequest_WhenIdIsZeroOrNegative()
        {
            // Arrange
            int invalidId = 0;

            // Act
            var result = await _controller.Delete(invalidId);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("L'identifiant doit être supérieur à 0.", badRequestResult.Value);

            // Vérification cruciale : on s'assure que le service n'a JAMAIS été appelé
            _serviceMock.Verify(s => s.DeleteAsync(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task Update_ShouldReturnBadRequest_WhenIdsDoNotMatch()
        {
            // Arrange
            int urlId = 1;
            var taskDto = new TaskUpdateDto { Id = 99 }; // L'ID est différent !

            // Act
            var result = await _controller.Update(urlId, taskDto);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }
    }
}
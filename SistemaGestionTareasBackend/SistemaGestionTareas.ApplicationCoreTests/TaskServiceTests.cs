using NSubstitute;
using SistemaGestionTareas.ApplicationCore.Abstractions.Interfaces;
using SistemaGestionTareas.ApplicationCore.Common.Contants;
using SistemaGestionTareas.ApplicationCore.Dtos.Queries;
using SistemaGestionTareas.ApplicationCore.Entities;
using SistemaGestionTareas.ApplicationCore.Exceptions;
using SistemaGestionTareas.ApplicationCore.Services;

namespace SistemaGestionTareas.ApplicationCoreTests
{
    public class TaskServiceTests
    {
        private readonly TaskItemService _taskItemService;
        private readonly ITaskItemRepository _taskItemRepositoryMock;
        private readonly IUnitOfWork _unitOfWorkMock;

        public TaskServiceTests()
        {
            _taskItemRepositoryMock = Substitute.For<ITaskItemRepository>();
            _unitOfWorkMock = Substitute.For<IUnitOfWork>();
            _taskItemService = new TaskItemService(_taskItemRepositoryMock,_unitOfWorkMock);
        }

     
        [Fact]
        public async Task GetTaskItemById_ShouldReturnTaskItemExpected_WhenFindTaskItem()
        {
            //Arrange
            var taskId = 1;
            var query = new GetByIdTaskItemQueryDto(taskId);
            string userId = Guid.NewGuid().ToString();
            var taskItem = new TaskItem("Tarea test", "Descripción test", userId)
            {
                Id = taskId
            };

            //Act
            _taskItemRepositoryMock.GetByIdAsync(query.Id,userId).Returns(taskItem);
            var response = await _taskItemService.GetByIdTaskItemAsync(query, userId);

            //Assert
            Assert.NotNull(response);
            Assert.Equal(StatusTaskItem.Pendiente, response.Task.Status);
            Assert.Equal(taskItem.Title, response.Task.Title);
            Assert.Equal(taskItem.Description, response.Task.Description);
        }

        [Fact]
        public async Task GetTaskItemById_ShouldThrowNoFoundException_WhenNotFindTaskItem()
        {
            //Arrange
            var taskId = 1;
            var query = new GetByIdTaskItemQueryDto(taskId);
            string userId = Guid.NewGuid().ToString();
            var taskItem = new TaskItem("Tarea test", "Descripción test", userId)
            {
                Id = taskId
            };

            //Act
            _taskItemRepositoryMock.GetByIdAsync(query.Id, userId).Returns((TaskItem?)null);

            //Assert
            await Assert.ThrowsAsync<NoFoundException>(() =>
           _taskItemService.GetByIdTaskItemAsync(query, userId)
          );
        }
    }
}

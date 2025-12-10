using SistemaGestionTareas.ApiTests.Utilities;
using SistemaGestionTareas.ApplicationCore.Dtos.Request;
using System.Net;
using System.Net.Http.Json;

namespace SistemaGestionTareas.ApiTests
{
    public class TaskApiTests(ApiApp<Program> factory) : IClassFixture<ApiApp<Program>>
    {
        private readonly HttpClient _client = factory.CreateClient();
        private const string _path = "/api/task";

        [Fact]
        public async Task CreateAsync_ShouldReturnStatus201_WhenRequestIsValid()
        {
            //Arrange
            var request = new TaskItemCreateRequestDto("Tarea Prueba","Descripción tarea prueba");
            TaskApiUtilitie.GenerateAutorization(_client);

            //Act
            var response = await _client.PostAsJsonAsync(_path, request);

            //Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        [Fact]
        public async Task CreateAsync_ShouldReturnStatus400_WhenRequestIsInValid()
        {
            //Arrange
            var request = new TaskItemCreateRequestDto("","Descripción tarea prueba");
            TaskApiUtilitie.GenerateAutorization(_client);

            //Act
            var response = await _client.PostAsJsonAsync(_path, request);

            //Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task CreateAsync_ShouldReturnStatus401_WhenIsNotAuthorized()
        {
            //Arrange
            var request = new TaskItemCreateRequestDto("Tarea Prueba", "Descripción tarea prueba");

            //Act
            var response = await _client.PostAsJsonAsync(_path, request);

            //Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }
}

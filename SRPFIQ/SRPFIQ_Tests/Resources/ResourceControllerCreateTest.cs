using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using SRPFIQ_Api.Controllers;
using SRPFIQ_ApplicationCore.Interfaces;
using SRPFIQ_ApplicationCore.DTO.Resources;

[TestClass]
public class ResourcesControllerCreateTests
{
    [TestMethod]
    public async Task Create_ValidDto_ReturnsCreatedAtAction()
    {
        // Arrange
        var mockService = new Mock<IResourcesService>();
        var dto = new ResourcesDTO { ID = 1, Name = "NewResource" };

        mockService
            .Setup(s => s.CreateAsync(It.IsAny<ResourcesDTO>()))
            .ReturnsAsync(dto);

        var controller = new ResourcesController(mockService.Object);

        // Act
        var result = await controller.Create(dto);

        // Assert
        var createdAt = result.Result as CreatedAtActionResult;
        Assert.IsNotNull(createdAt);
        Assert.AreEqual(nameof(ResourcesController.GetById), createdAt.ActionName);

        var created = createdAt.Value as ResourcesDTO;
        Assert.IsNotNull(created);
        Assert.AreEqual(dto.ID, created.ID);
        Assert.AreEqual(dto.Name, created.Name);
    }

    [TestMethod]
    public async Task Create_InvalidModelState_ReturnsBadRequest()
    {
        // Arrange
        var mockService = new Mock<IResourcesService>();
        var controller = new ResourcesController(mockService.Object);
        controller.ModelState.AddModelError("Name", "Required");

        var dto = new ResourcesDTO();

        // Act
        var result = await controller.Create(dto);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(BadRequestObjectResult));
    }

    [TestMethod]
    public async Task Create_ServiceThrowsException_ReturnsBadRequest()
    {
        // Arrange
        var mockService = new Mock<IResourcesService>();
        var dto = new ResourcesDTO { ID = 1, Name = "FailResource" };

        mockService
            .Setup(s => s.CreateAsync(It.IsAny<ResourcesDTO>()))
            .ThrowsAsync(new System.Exception("Erreur du service"));

        var controller = new ResourcesController(mockService.Object);

        // Act
        var result = await controller.Create(dto);

        // Assert
        var badRequest = result.Result as BadRequestObjectResult;
        Assert.IsNotNull(badRequest);
    }
}

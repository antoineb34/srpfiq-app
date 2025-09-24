using AutoMapper;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Interfaces;
using SRPFIQ_ApplicationCore.Services.Requests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_ApplicationCore.Services.Requests.Tests
{
    [TestClass()]
    public class RequestNoteServiceTests
    {
        [TestMethod]
        public async Task GetCountAsync_Role5_ReturnsAllNotes()
        {
            // Arrange
            var roles = new List<string> { "5" };
            var notes = new List<RequestNote>
            {
                new RequestNote { IdRequest = 1, User = new User
                    { UserRoles = new List<UserRole> { new UserRole { ID = 1 } } } },
                new RequestNote { IdRequest = 1, User = new User
                    { UserRoles = new List<UserRole> { new UserRole { ID = 2 } } } }
            }.AsQueryable();

            var mockRepo = new Mock<IRepositoryCRUD<RequestNote>>();
            mockRepo.Setup(r => r.GetByCondition(
                It.IsAny<Expression<Func<RequestNote, bool>>>(),
                It.IsAny<Expression<Func<RequestNote, object>>>(),
                It.IsAny<Expression<Func<RequestNote, object>>>()))
                .Returns(notes);

            var service = new RequestNoteService(mockRepo.Object, null);

            // Act
            var result = await service.GetCountAsync(1, roles);

            // Assert
            Assert.AreEqual(2, result);
        }

        [TestMethod]
        public async Task GetCountAsync_otherRoles_ReturnsAllNotes()
        {
            // Arrange
            var roles = new List<string> { "2" };
            var notes = new List<RequestNote>
            {
                new RequestNote { IdRequest = 1, User = new User
                    { UserRoles = new List<UserRole> { new UserRole { ID = 1 } } } },
                new RequestNote { IdRequest = 1, User = new User
                    { UserRoles = new List<UserRole> { new UserRole { ID = 2 } } } }
            }.AsQueryable();

            var mockRepo = new Mock<IRepositoryCRUD<RequestNote>>();
            mockRepo.Setup(r => r.GetByCondition(
                It.IsAny<Expression<Func<RequestNote, bool>>>(),
                It.IsAny<Expression<Func<RequestNote, object>>>(),
                It.IsAny<Expression<Func<RequestNote, object>>>()))
                .Returns(notes);

            var service = new RequestNoteService(mockRepo.Object, null);

            // Act
            var result = await service.GetCountAsync(1, roles);

            // Assert
            Assert.AreEqual(1, result);
        }

        [TestMethod]
        public async Task GetCountAsync_otherRoles_ReturnsNoNotes()
        {
            // Arrange
            var roles = new List<string> { "3" };
            var notes = new List<RequestNote>
            {
                new RequestNote { IdRequest = 1, User = new User
                    { UserRoles = new List<UserRole> { new UserRole { ID = 1 } } } },
                new RequestNote { IdRequest = 1, User = new User
                    { UserRoles = new List<UserRole> { new UserRole { ID = 2 } } } }
            }.AsQueryable();

            var mockRepo = new Mock<IRepositoryCRUD<RequestNote>>();
            mockRepo.Setup(r => r.GetByCondition(
                It.IsAny<Expression<Func<RequestNote, bool>>>(),
                It.IsAny<Expression<Func<RequestNote, object>>>(),
                It.IsAny<Expression<Func<RequestNote, object>>>()))
                .Returns(notes);

            var service = new RequestNoteService(mockRepo.Object, null);

            // Act
            var result = await service.GetCountAsync(1, roles);

            // Assert
            Assert.AreEqual(0, result);
        }

        [TestMethod]
        public async Task GetCountAsync_NoNotes_ReturnsZero()
        {
            // Arrange
            var roles = new List<string> { "5" };
            var notes = new List<RequestNote>().AsQueryable();

            var mockRepo = new Mock<IRepositoryCRUD<RequestNote>>();
            mockRepo.Setup(r => r.GetByCondition(
                It.IsAny<Expression<Func<RequestNote, bool>>>(),
                It.IsAny<Expression<Func<RequestNote, object>>>(),
                It.IsAny<Expression<Func<RequestNote, object>>>()))
                .Returns(notes);

            var mockMapper = new Mock<IMapper>();
            var service = new RequestNoteService(mockRepo.Object, mockMapper.Object);

            // Act
            var result = await service.GetCountAsync(1, roles);

            // Assert
            Assert.AreEqual(0, result);
        }
    }
}
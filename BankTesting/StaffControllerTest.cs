using Bank.Controllers;
using Bank.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace BankTesting
{
    [TestFixture]
    public class StaffControllerTests
    {
        private Mock<BankDbContext> _mockContext;
        private Mock<DbSet<User>> _mockUserSet;
        private StaffController _controller;

        [SetUp]
        public void Setup()
        {
            // Dummy in-memory user list
            var users = new List<User>
            {
                new User { UserId = 101, Uname = "John", Email = "john@example.com" },
                new User { UserId = 102, Uname = "Jane", Email = "jane@example.com" }
            }.AsQueryable();

            // Mock DbSet<User>
            _mockUserSet = new Mock<DbSet<User>>();
            _mockUserSet.As<IQueryable<User>>().Setup(m => m.Provider).Returns(users.Provider);
            _mockUserSet.As<IQueryable<User>>().Setup(m => m.Expression).Returns(users.Expression);
            _mockUserSet.As<IQueryable<User>>().Setup(m => m.ElementType).Returns(users.ElementType);
            _mockUserSet.As<IQueryable<User>>().Setup(m => m.GetEnumerator()).Returns(users.GetEnumerator());

            // Mock DbContext
            _mockContext = new Mock<BankDbContext>();
            _mockContext.Setup(c => c.Users).Returns(_mockUserSet.Object);

            // Initialize controller with mocked context
            _controller = new StaffController(_mockContext.Object);
        }

        [Test]
        public void AddNewUser_ShouldReturnOk_WhenValidUserProvided()
        {
            // Arrange
            var newUser = new UserCreationDto
            {
                UserName = "Mark",
                DoB = new System.DateOnly(1995, 5, 12),
                UAddress = "123 Street",
                Gender = "Male",
                Mobile = "9876543210",
                Email = "mark@example.com",
                PANCard = "ABCDE1234F",
                AadharCard = "123412341234"
            };

            // Mock DbSet Add behavior
            _mockUserSet.Setup(m => m.Add(It.IsAny<User>()));

            // Mock SaveChanges to not touch DB
            _mockContext.Setup(c => c.SaveChanges()).Returns(1);

            // Act
            var result = _controller.AddNewUser(newUser);

            // Assert
            Assert.That(result, Is.InstanceOf<OkObjectResult>(), "Expected Ok but got BadRequest");
            var okResult = result as OkObjectResult;
            Assert.That(okResult.Value, Is.EqualTo("User Added to the Bank"));
        }
    }
}

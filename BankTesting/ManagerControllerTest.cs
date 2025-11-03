using NUnit.Framework;
using Moq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using Bank.Controllers;
using Bank.Models;

namespace BankTesting
{
    [TestFixture]
    public class ManagerControllerTests
    {
        private Mock<BankDbContext> _mockContext;
        private Mock<DbSet<User>> _mockUserSet;
        private Mock<DbSet<Transaction>> _mockTransactionSet;
        private ManagerController _controller;

        [SetUp]
        public void Setup()
        {
            _mockContext = new Mock<BankDbContext>();
            _mockUserSet = new Mock<DbSet<User>>();
            _mockTransactionSet = new Mock<DbSet<Transaction>>();

            _mockContext.Setup(c => c.Users).Returns(_mockUserSet.Object);
            _mockContext.Setup(c => c.Transactions).Returns(_mockTransactionSet.Object);

            _controller = new ManagerController(_mockContext.Object);
        }

        // ✅ TEST 1: GetUserById (Valid User)
        [Test]
        public void GetUserById_WhenUserExists_ReturnsOkWithUser()
        {
            // Arrange
            var users = new List<User>
            {
                new User { UserId = 1, Uname = "Dhiv", DoB = new DateOnly(2000,1,1),
                           Uaddress = "Chennai", Gender = "Male", Mobile = "9999999999",
                           Email = "dhiv@example.com", PANCard = "ABCDE1234F", AadharCard = "123456789012" }
            }.AsQueryable();

            var mockSet = new Mock<DbSet<User>>();
            mockSet.As<IQueryable<User>>().Setup(m => m.Provider).Returns(users.Provider);
            mockSet.As<IQueryable<User>>().Setup(m => m.Expression).Returns(users.Expression);
            mockSet.As<IQueryable<User>>().Setup(m => m.ElementType).Returns(users.ElementType);
            mockSet.As<IQueryable<User>>().Setup(m => m.GetEnumerator()).Returns(users.GetEnumerator());

            _mockContext.Setup(c => c.Users).Returns(mockSet.Object);

            // Act
            var result = _controller.GetUserById(1) as OkObjectResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.That(result.StatusCode, Is.EqualTo(200));

            var user = result.Value as UserDto;
            Assert.That(user.UserName, Is.EqualTo("Dhiv"));
            Assert.That(user.Email, Is.EqualTo("dhiv@example.com"));
        }

        // ✅ TEST 2: AddNewUser (Valid Data)
        [Test]
        public void AddNewUser_WhenValidData_ReturnsOk()
        {
            // Arrange
            var newUser = new UserCreationDto
            {
                UserName = "John",
                DoB = new System.DateOnly(1998, 5, 10),
                UAddress = "Coimbatore",
                Gender = "Male",
                Mobile = "8888888888",
                Email = "john@example.com",
                PANCard = "XYZAB1234C",
                AadharCard = "987654321012"
            };

            _mockContext.Setup(c => c.Users.Add(It.IsAny<User>()));
            _mockContext.Setup(c => c.SaveChanges()).Returns(1);

            // Act
            var result = _controller.AddNewUser(newUser) as OkObjectResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.That(result.StatusCode, Is.EqualTo(200));
            Assert.That(result.Value.ToString(), Is.EqualTo("User added to the bank"));
        }

        // ❌ TEST 3 (optional): AddNewUser Null Check
        [Test]
        public void AddNewUser_WhenNull_ReturnsBadRequest()
        {
            // Act
            var result = _controller.AddNewUser(null) as BadRequestObjectResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.That(result.StatusCode, Is.EqualTo(400));
            Assert.That(result.Value.ToString(), Is.EqualTo("Invalid user data"));
        }
    }
}

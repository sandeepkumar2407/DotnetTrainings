using Bank.Controllers;
using Bank.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BankTesting
{
    [TestFixture]
    public class LoginControllerTest
    {
        private Mock<BankDbContext> _mockContext;
        private Mock<DbSet<Staff>> _mockStaffSet;
        private LoginController _controller;

        [SetUp]
        public void Setup()
        {
            // Fake in-memory data
            var staffData = new List<Staff>
            {
                new Staff { EmpId = 1, EmpPass = "1234", EmpRole = "Admin", BranchId = 10 },
                new Staff { EmpId = 2, EmpPass = "abcd", EmpRole = "Manager", BranchId = 20 }
            }.AsQueryable();

            // Mock DbSet
            _mockStaffSet = new Mock<DbSet<Staff>>();
            _mockStaffSet.As<IQueryable<Staff>>().Setup(m => m.Provider).Returns(staffData.Provider);
            _mockStaffSet.As<IQueryable<Staff>>().Setup(m => m.Expression).Returns(staffData.Expression);
            _mockStaffSet.As<IQueryable<Staff>>().Setup(m => m.ElementType).Returns(staffData.ElementType);
            _mockStaffSet.As<IQueryable<Staff>>().Setup(m => m.GetEnumerator()).Returns(staffData.GetEnumerator());

            // Mock Context
            _mockContext = new Mock<BankDbContext>();
            _mockContext.Setup(c => c.Staff).Returns(_mockStaffSet.Object);

            _controller = new LoginController(_mockContext.Object);
        }

        [Test]
        public void Login_ValidCredentials_ReturnsOk()
        {
            var login = new LoginDto { EmpId = 1, Password = "1234" };

            var result = _controller.Login(login) as OkObjectResult;

            Assert.IsNotNull(result);
            Assert.AreEqual(200, result.StatusCode);

            // Convert anonymous object to JSON, then to Dictionary
            var json = JsonSerializer.Serialize(result.Value);
            var dict = JsonSerializer.Deserialize<Dictionary<string, object>>(json);

            Assert.AreEqual("Login successful", dict["message"].ToString());
            Assert.AreEqual("Admin", dict["role"].ToString());
        }

        [Test]
        public void Login_InvalidPassword_ReturnsUnauthorized()
        {
            var login = new LoginDto { EmpId = 1, Password = "wrong" };

            var result = _controller.Login(login) as UnauthorizedObjectResult;

            Assert.IsNotNull(result);
            Assert.AreEqual(401, result.StatusCode);
        }

        [Test]
        public void Login_EmployeeNotFound_ReturnsNotFound()
        {
            var login = new LoginDto { EmpId = 99, Password = "none" };

            var result = _controller.Login(login) as NotFoundObjectResult;

            Assert.IsNotNull(result);
            Assert.AreEqual(404, result.StatusCode);
        }

        [Test]
        public void Login_NullLogin_ReturnsBadRequest()
        {
            var result = _controller.Login(null) as BadRequestObjectResult;

            Assert.IsNotNull(result);
            Assert.AreEqual(400, result.StatusCode);
        }
    }
}


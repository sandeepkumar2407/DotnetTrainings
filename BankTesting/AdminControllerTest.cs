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
    public class AdminControllerTest
    {
        private Mock<BankDbContext> _mockContext;
        private Mock<DbSet<Branch>> _mockBranchSet;
        private Mock<DbSet<Staff>> _mockStaffSet;
        private AdminController _controller;

        [SetUp]
        public void Setup()
        {
            // Initialize mocks
            _mockContext = new Mock<BankDbContext>();
            _mockBranchSet = new Mock<DbSet<Branch>>();
            _mockStaffSet = new Mock<DbSet<Staff>>();

            // Set up DbSets in the mocked context
            _mockContext.Setup(c => c.Branches).Returns(_mockBranchSet.Object);
            _mockContext.Setup(c => c.Staff).Returns(_mockStaffSet.Object);

            // Create controller with mocked context
            _controller = new AdminController(_mockContext.Object);
        }

        // ✅ TEST 1: GetBranchById
        [Test]
        public void GetBranchById_WhenBranchExists_ReturnsOkWithBranch()
        {
            // Arrange
            var testBranches = new List<Branch>
            {
                new Branch { BranchId = 1, BranchName = "Main", Baddress = "City", IfscCode = "BUGB00001000" }
            }.AsQueryable();

            var mockBranchSet = new Mock<DbSet<Branch>>();
            mockBranchSet.As<IQueryable<Branch>>().Setup(m => m.Provider).Returns(testBranches.Provider);
            mockBranchSet.As<IQueryable<Branch>>().Setup(m => m.Expression).Returns(testBranches.Expression);
            mockBranchSet.As<IQueryable<Branch>>().Setup(m => m.ElementType).Returns(testBranches.ElementType);
            mockBranchSet.As<IQueryable<Branch>>().Setup(m => m.GetEnumerator()).Returns(testBranches.GetEnumerator());

            _mockContext.Setup(c => c.Branches).Returns(mockBranchSet.Object);

            // Act
            var result = _controller.GetBranchById(1) as OkObjectResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.That(result.StatusCode, Is.EqualTo(200));
            var branchResponse = result.Value as BranchResponseDto;
            Assert.That(branchResponse.BranchId, Is.EqualTo(1));
            Assert.That(branchResponse.BranchName, Is.EqualTo("Main"));
        }

        // ✅ TEST 2: AddStaff (Branch exists)
        [Test]
        public void AddStaff_WhenBranchExists_ReturnsOk()
        {
            // Arrange
            var staffDto = new StaffDto
            {
                EmpName = "John",
                EmpEmail = "john@example.com",
                EmpMobile = "9999999999",
                EmpRole = "Cashier",
                BranchId = 1
            };

            var existingBranch = new Branch { BranchId = 1, BranchName = "Main" };

            _mockContext.Setup(c => c.Branches.Find(It.IsAny<int>())).Returns(existingBranch);
            _mockContext.Setup(c => c.Staff.Add(It.IsAny<Staff>()));
            _mockContext.Setup(c => c.SaveChanges()).Returns(1);

            // Act
            var result = _controller.AddStaff(staffDto) as OkObjectResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.That(result.StatusCode, Is.EqualTo(200));
            Assert.That(result.Value.ToString(), Does.Contain("Staff added successfully"));
        }

        // ❌ TEST 3: AddStaff (Branch not found)
        [Test]
        public void AddStaff_WhenBranchNotFound_ReturnsBadRequest()
        {
            // Arrange
            var staffDto = new StaffDto
            {
                EmpName = "Jane",
                EmpEmail = "jane@example.com",
                EmpMobile = "8888888888",
                EmpRole = "Manager",
                BranchId = 2
            };

            _mockContext.Setup(c => c.Branches.Find(It.IsAny<int>())).Returns((Branch)null);

            // Act
            var result = _controller.AddStaff(staffDto) as BadRequestObjectResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.That(result.StatusCode, Is.EqualTo(400));
            Assert.That(result.Value.ToString(), Is.EqualTo("Branch is not existing"));
        }
    }
}


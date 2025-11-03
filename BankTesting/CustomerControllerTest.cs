using Bank.Controllers;
using Bank.DTO;
using Bank.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BankTesting
{
    [TestFixture]
    public class CustomerControllerTests
    {
        private Mock<BankDbContext> _mockContext;
        private CustomerController _controller;
        private Mock<DbSet<Account>> _mockAccountSet;
        private Mock<DbSet<Transaction>> _mockTransactionSet;

        [SetUp]
        public void Setup()
        {
            _mockContext = new Mock<BankDbContext>();
            _mockAccountSet = new Mock<DbSet<Account>>();
            _mockTransactionSet = new Mock<DbSet<Transaction>>();

            _controller = new CustomerController(_mockContext.Object);
        }

        /////// TEST CASE 1 - GetAccountDetails ///////

        [Test]
        public void GetAccountDetails_ValidAccount_ReturnsOk()
        {
            // Arrange
            var accountList = new List<Account>
            {
                new Account
                {
                    AccNo = 1234567,
                    AccType = "Savings",
                    Balance = 5000,
                    AccountStatus = "Active",
                    DateOfJoining = DateTime.Now
                }
            }.AsQueryable();

            var mockSet = new Mock<DbSet<Account>>();
            mockSet.As<IQueryable<Account>>().Setup(m => m.Provider).Returns(accountList.Provider);
            mockSet.As<IQueryable<Account>>().Setup(m => m.Expression).Returns(accountList.Expression);
            mockSet.As<IQueryable<Account>>().Setup(m => m.ElementType).Returns(accountList.ElementType);
            mockSet.As<IQueryable<Account>>().Setup(m => m.GetEnumerator()).Returns(accountList.GetEnumerator());

            _mockContext.Setup(c => c.Accounts).Returns(mockSet.Object);

            // Act
            var result = _controller.GetAccountDetails(1234567) as OkObjectResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(200, result.StatusCode);
        }

        [Test]
        public void GetAccountDetails_InvalidAccount_ReturnsNotFound()
        {
            // Arrange
            var emptyList = new List<Account>().AsQueryable();
            var mockSet = new Mock<DbSet<Account>>();
            mockSet.As<IQueryable<Account>>().Setup(m => m.Provider).Returns(emptyList.Provider);
            mockSet.As<IQueryable<Account>>().Setup(m => m.Expression).Returns(emptyList.Expression);
            mockSet.As<IQueryable<Account>>().Setup(m => m.ElementType).Returns(emptyList.ElementType);
            mockSet.As<IQueryable<Account>>().Setup(m => m.GetEnumerator()).Returns(emptyList.GetEnumerator());

            _mockContext.Setup(c => c.Accounts).Returns(mockSet.Object);

            // Act
            var result = _controller.GetAccountDetails(9999999) as NotFoundObjectResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(404, result.StatusCode);
        }

        /////// TEST CASE 2 - Transfer ///////

        [Test]
        public void Transfer_ValidTransfer_ReturnsOk()
        {
            // Arrange
            var fromAccount = new Account { AccNo = 1001, Balance = 5000 };
            var toAccount = new Account { AccNo = 1002, Balance = 2000 };

            _mockContext.Setup(c => c.Accounts.Find(1001)).Returns(fromAccount);
            _mockContext.Setup(c => c.Accounts.Find(1002)).Returns(toAccount);
            _mockContext.Setup(c => c.Transactions.Add(It.IsAny<Transaction>()));

            var dto = new CustomerTransferDto
            {
                FromAcc = 1001,
                ToAcc = 1002,
                Amount = 1000
            };

            // Act
            var result = _controller.Transfer(dto) as OkObjectResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(200, result.StatusCode);
            Assert.AreEqual("Transfer of ₹1000 from 1001 to 1002 successful", result.Value);
        }

        [Test]
        public void Transfer_InsufficientBalance_ReturnsBadRequest()
        {
            // Arrange
            var fromAccount = new Account { AccNo = 1001, Balance = 500 };
            var toAccount = new Account { AccNo = 1002, Balance = 2000 };

            _mockContext.Setup(c => c.Accounts.Find(1001)).Returns(fromAccount);
            _mockContext.Setup(c => c.Accounts.Find(1002)).Returns(toAccount);

            var dto = new CustomerTransferDto
            {
                FromAcc = 1001,
                ToAcc = 1002,
                Amount = 1000
            };

            // Act
            var result = _controller.Transfer(dto) as BadRequestObjectResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(400, result.StatusCode);
            Assert.AreEqual("Insufficient balance", result.Value);
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Moq;
using Syndic.API.Controllers;
using Syndic.Domain.Entities;
using Syndic.Domain.Interfaces;
using Syndic.Shared.DTOs;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Xunit;

namespace Syndic.Tests;

public class PaymentsControllerTests
{
    private readonly Mock<IRepository<Payment>> _paymentRepoMock;
    private readonly Mock<IRepository<Donation>> _donationRepoMock;
    private readonly Mock<IRepository<Receipt>> _receiptRepoMock;
    private readonly Mock<IConfiguration> _configMock;
    private readonly PaymentsController _controller;

    public PaymentsControllerTests()
    {
        _paymentRepoMock = new Mock<IRepository<Payment>>();
        _donationRepoMock = new Mock<IRepository<Donation>>();
        _receiptRepoMock = new Mock<IRepository<Receipt>>();
        _configMock = new Mock<IConfiguration>();

        _controller = new PaymentsController(
            _paymentRepoMock.Object,
            _donationRepoMock.Object,
            _receiptRepoMock.Object,
            _configMock.Object);

        // Mock User inside HttpContext
        var user = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
        {
            new Claim(ClaimTypes.NameIdentifier, "1")
        }, "mock"));

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = user }
        };
    }

    [Fact]
    public async Task GetPaymentHistory_ReturnsUserPaymentsOnly()
    {
        // Arrange
        var payments = new List<Payment>
        {
            new Payment { Id = 1, UserId = 1, Amount = 100 },
            new Payment { Id = 2, UserId = 2, Amount = 200 } // Different user
        };
        _paymentRepoMock.Setup(repo => repo.GetAllAsync()).ReturnsAsync(payments);

        // Act
        var result = await _controller.GetPaymentHistory();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnPayments = Assert.IsAssignableFrom<IEnumerable<Payment>>(okResult.Value);
        
        Assert.Single(returnPayments);
        Assert.Equal(1, returnPayments.First().UserId);
    }

    [Fact]
    public async Task CreateCheckoutSession_WithMissingUserIdClaims_ReturnsUnauthorized()
    {
         // Arrange
         _controller.ControllerContext.HttpContext.User = new ClaimsPrincipal(); // Empty claims

         var req = new CheckoutSessionRequest
         {
             ResidenceFeeAmount = 50,
             Month = "12/2026"
         };

         // Act
         var result = await _controller.CreateCheckoutSession(req);

         // Assert
         Assert.IsType<UnauthorizedResult>(result);
    }
}

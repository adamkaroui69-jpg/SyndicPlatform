using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stripe;
using Stripe.Checkout;
using Syndic.Domain.Entities;
using Syndic.Domain.Interfaces;
using Syndic.Shared.DTOs;
using System.Security.Claims;

namespace Syndic.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly IRepository<Payment> _paymentRepository;
    private readonly IRepository<Donation> _donationRepository;
    private readonly IRepository<Receipt> _receiptRepository;
    private readonly IConfiguration _configuration;

    public PaymentsController(
        IRepository<Payment> paymentRepository,
        IRepository<Donation> donationRepository,
        IRepository<Receipt> receiptRepository,
        IConfiguration configuration)
    {
        _paymentRepository = paymentRepository;
        _donationRepository = donationRepository;
        _receiptRepository = receiptRepository;
        _configuration = configuration;
    }

    [Authorize]
    [HttpGet("history")]
    public async Task<IActionResult> GetPaymentHistory()
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdString, out int userId))
            return Unauthorized();

        var payments = await _paymentRepository.GetAllAsync();
        var userPayments = payments.Where(p => p.UserId == userId).ToList();

        return Ok(userPayments);
    }

    [Authorize]
    [HttpPost("checkout-session")]
    public async Task<IActionResult> CreateCheckoutSession([FromBody] CheckoutSessionRequest req)
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdString, out int userId))
            return Unauthorized();

        var domain = _configuration["AppDomain"] ?? "http://localhost:5000";

        var options = new SessionCreateOptions
        {
            PaymentMethodTypes = new List<string> { "card" },
            LineItems = new List<SessionLineItemOptions>(),
            Mode = "payment",
            SuccessUrl = req.SuccessUrl,
            CancelUrl = req.CancelUrl,
            ClientReferenceId = userId.ToString(),
            Metadata = new Dictionary<string, string>
            {
                { "Month", req.Month }
            }
        };

        // Add Residence Fee
        options.LineItems.Add(new SessionLineItemOptions
        {
            PriceData = new SessionLineItemPriceDataOptions
            {
                UnitAmount = (long)(req.ResidenceFeeAmount * 100), // in cents
                Currency = "usd",
                ProductData = new SessionLineItemPriceDataProductDataOptions
                {
                    Name = $"Residence Fee - {req.Month}",
                },
            },
            Quantity = 1,
        });

        // Add optional Donation
        if (req.DonationAmount.HasValue && req.DonationAmount.Value > 0)
        {
            options.LineItems.Add(new SessionLineItemOptions
            {
                PriceData = new SessionLineItemPriceDataOptions
                {
                    UnitAmount = (long)(req.DonationAmount.Value * 100),
                    Currency = "usd",
                    ProductData = new SessionLineItemPriceDataProductDataOptions
                    {
                        Name = "Syndic Donation",
                        Description = req.DonationMessage ?? "Thank you for your support!"
                    },
                },
                Quantity = 1,
            });
            options.Metadata.Add("DonationMessage", req.DonationMessage ?? "");
            options.Metadata.Add("DonationAmount", req.DonationAmount.Value.ToString());
        }

        var service = new SessionService();
        var session = await service.CreateAsync(options);

        return Ok(new { SessionId = session.Id, Url = session.Url });
    }

    [HttpPost("webhook")]
    public async Task<IActionResult> StripeWebhook()
    {
        var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
        var endpointSecret = _configuration["Stripe:WebhookSecret"] ?? "whsec_dummy";

        try
        {
            var stripeEvent = EventUtility.ConstructEvent(
                json, 
                Request.Headers["Stripe-Signature"], 
                endpointSecret
            );

            if (stripeEvent.Type == EventTypes.CheckoutSessionCompleted)
            {
                var session = stripeEvent.Data.Object as Session;
                if (session == null) return BadRequest();

                await ProcessSuccessfulCheckout(session);
            }

            return Ok();
        }
        catch (StripeException e)
        {
            Console.WriteLine(e.Message);
            return BadRequest();
        }
    }

    private async Task ProcessSuccessfulCheckout(Session session)
    {
        if (!int.TryParse(session.ClientReferenceId, out int userId)) return;

        var month = session.Metadata.ContainsKey("Month") ? session.Metadata["Month"] : "";
        
        // Ensure no duplicate payment processing
        var payments = await _paymentRepository.GetAllAsync();
        if (payments.Any(p => p.StripeSessionId == session.Id)) return;

        decimal amountTotal = (decimal)(session.AmountTotal ?? 0) / 100m;

        // Process Donation if exists
        int? donationId = null;
        decimal feeAmount = amountTotal;

        if (session.Metadata.ContainsKey("DonationAmount") && decimal.TryParse(session.Metadata["DonationAmount"], out decimal donationAmount))
        {
            feeAmount -= donationAmount;
            var donation = new Donation
            {
                UserId = userId,
                Amount = donationAmount,
                Date = DateTime.UtcNow,
                Message = session.Metadata.ContainsKey("DonationMessage") ? session.Metadata["DonationMessage"] : "",
                StripeSessionId = session.Id
            };
            await _donationRepository.AddAsync(donation);
            donationId = donation.Id;
        }

        // Process Residence Fee Payment
        var payment = new Payment
        {
            UserId = userId,
            Amount = feeAmount,
            Month = month,
            PaymentDate = DateTime.UtcNow,
            PaymentMethod = "Stripe",
            Status = "Completed",
            StripeSessionId = session.Id
        };
        await _paymentRepository.AddAsync(payment);

        // Generate Receipt
        var receipt = new Receipt
        {
            ReceiptNumber = $"REC-{DateTime.UtcNow:yyyyMMdd}-{payment.Id}",
            IssuedDate = DateTime.UtcNow,
            Amount = amountTotal,
            PaymentId = payment.Id,
            DonationId = donationId
        };
        await _receiptRepository.AddAsync(receipt);
    }
}

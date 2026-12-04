using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Parbad.Sample.Angular.Repositories;
using Parbad.Sample.Shared;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Parbad.Sample.Angular.Controllers;

[ApiController]
[Route("[controller]")]
public class PaymentController : ControllerBase
{
    private readonly IOnlinePayment _onlinePayment;
    private readonly IOrderRepository _orderRepository;
    private readonly string[] _clientApps;

    public PaymentController(IOnlinePayment onlinePayment, IOrderRepository orderRepository, IConfiguration configuration)
    {
        _onlinePayment = onlinePayment;
        _orderRepository = orderRepository;
        _clientApps = configuration.GetSection("ClientApps").Get<string[]>() ?? [];
    }

    [HttpPost("pay")]
    public async Task<IActionResult> Pay([FromBody] PayViewModel viewModel)
    {
        // The browser sends the address of the client app (Angular, React or Vue) in the Origin header.
        // The customer returns to that app after the payment, so only the known client apps are accepted.
        var clientAppUrl = Request.Headers.Origin.ToString();

        if (!_clientApps.Contains(clientAppUrl, StringComparer.OrdinalIgnoreCase))
        {
            return BadRequest("Unknown client app.");
        }

        var callbackUrl = Url.Action("Verify", "Payment", null, Request.Scheme);

        var result = await _onlinePayment.RequestAsync(invoice =>
                                                       {
                                                           invoice
                                                              .SetAmount(viewModel.Amount)
                                                              .SetCallbackUrl(callbackUrl)
                                                              .SetGateway(viewModel.SelectedGateway.ToString());

                                                           if (viewModel.GenerateTrackingNumberAutomatically)
                                                           {
                                                               invoice.UseAutoIncrementTrackingNumber();
                                                           }
                                                           else
                                                           {
                                                               invoice.SetTrackingNumber(viewModel.TrackingNumber);
                                                           }
                                                       });

        // Note: Save the result.TrackingNumber in your database.

        _orderRepository.AddOrder(new Order
                                  {
                                      PaymentTrackingNumber = result.TrackingNumber,
                                      Amount = result.Amount,
                                      GatewayName = result.GatewayName,
                                      GatewayAccountName = result.GatewayAccountName,
                                      ClientAppUrl = clientAppUrl
                                  });

        // A web page would call result.GatewayTransporter.TransportAsync() here.
        // An API sends the descriptor instead, and the client app takes the customer to the gateway.
        return Ok(new
                  {
                      result.IsSucceed,
                      result.Message,
                      Transporter = result.IsSucceed ? result.GatewayTransporter.Descriptor : null
                  });
    }

    [Route("verify")]
    [HttpGet, HttpPost]
    public async Task<IActionResult> Verify()
    {
        var invoice = await _onlinePayment.FetchAsync();

        var order = _orderRepository.GetOrderByPaymentTrackingNumber(invoice.TrackingNumber);

        if (invoice.Status == PaymentFetchResultStatus.ReadyForVerifying)
        {
            var verifyResult = await _onlinePayment.VerifyAsync(invoice);

            // Note: Save the verifyResult.TransactionCode in your database.

            _orderRepository.UpdateOrder(order, verifyResult.IsSucceed, verifyResult.Message, verifyResult.TransactionCode);
        }
        else
        {
            _orderRepository.OrderFailed(order, invoice.Message);
        }

        // Send the customer back to the client app that started the payment.
        return Redirect($"{order.ClientAppUrl}/payment-result/{order.Id}");
    }

    [HttpGet("gateways")]
    public IActionResult GetGateways()
    {
        // The gateways that are configured in Program.cs.
        return Ok(new[] { Gateways.ParbadVirtual, Gateways.Mellat });
    }
}

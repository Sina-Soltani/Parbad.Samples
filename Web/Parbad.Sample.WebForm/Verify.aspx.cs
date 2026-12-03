using System;

namespace Parbad.Sample.WebForm
{
    public partial class Verify : System.Web.UI.Page
    {
        protected async void Page_Load(object sender, EventArgs e)
        {
            IPaymentResult result;
            var transactionCode = "";
            var status = "";

            // One scope per request: it owns the services of this request. Dispose it at the end.
            using var parbad = StaticOnlinePayment.CreateScope();

            var invoice = await parbad.OnlinePayment.FetchAsync();

            if (invoice.Status != PaymentFetchResultStatus.ReadyForVerifying)
            {
                // The payment was not successful.
                return;
            }

            // This is an example of cancelling an invoice when you think that the payment process must be stopped.
            if (Is_There_Still_Product_In_Shop(invoice.TrackingNumber))
            {
                var verifyResult = await parbad.OnlinePayment.VerifyAsync(invoice);
                
                // Note: Save the verifyResult.TransactionCode in your database.
                
                result = verifyResult;
                transactionCode = verifyResult.TransactionCode;
                status = verifyResult.Status.ToString();
            }
            else
            {
                result = await parbad.OnlinePayment.CancelAsync(invoice, cancellationReason: "Sorry, We have no more products to sell.");
            }

            LblTrackingNumber.Text = result.TrackingNumber.ToString();
            LblAmount.Text = result.Amount.ToString();
            LblGateway.Text = result.GatewayName;
            LblGatewayAccountName.Text = result.GatewayAccountName;
            LblTransactionCode.Text = transactionCode;
            LblIsSucceed.Text = result.IsSucceed.ToString();
            LblStatus.Text = status;
            LblMessage.Text = result.Message;
        }

        private static bool Is_There_Still_Product_In_Shop(long trackingNumber)
        {
            // Yes, we still have smart phones :)

            return true;
        }
    }
}

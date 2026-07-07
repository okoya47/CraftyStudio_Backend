using API_CRAFTISTIC.DBContext;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

[ApiController]
[Route("api/mpesa")]
public class MpesaController : ControllerBase
{
    private readonly DarajaService _daraja;
    private readonly craftisticDB _db;

    public MpesaController(craftisticDB db, DarajaService daraja)
    {
        _db = db;
        _daraja = daraja;
    }

    [HttpPost("stkpush")]
    public async Task<IActionResult> SendStkPush([FromBody] StkPushRequestDto dto)
    {
        var result = await _daraja.InitiateStkPushAsync(dto.Phone, dto.Amount);
        return Ok(result);
    }

    //[HttpGet("status/{checkoutRequestId}")]
    //public async Task<IActionResult> CheckStatus(string checkoutRequestId)
    //{
    //    await _daraja.UpdateTransactionStatusAsync(checkoutRequestId);
    //    return Ok("Status updated.");
    //}

    //[HttpPost("callback")]
    //public async Task<IActionResult> MpesaCallback([FromBody] dynamic callbackData)
    //{
    //    //string checkoutRequestId = callbackData.Body.stkCallback.CheckoutRequestID;
    //    //await _daraja.UpdateTransactionStatusAsync(checkoutRequestId);
    //    //return Ok();



    //}

    [HttpPost("callback")]
    public async Task<IActionResult> MpesaCallback([FromBody] object callbackData)
    {
        try
        {
            // Convert the raw JSON body into a dynamic object
            var json = JsonConvert.DeserializeObject<dynamic>(callbackData.ToString());

            string checkoutRequestId = json.Body.stkCallback.CheckoutRequestID;
            string resultCode = json.Body.stkCallback.ResultCode;
            string resultDesc = json.Body.stkCallback.ResultDesc;

            string receipt = null;
            foreach (var item in json.Body.stkCallback.CallbackMetadata.Item)
            {
                if (item.Name == "MpesaReceiptNumber")
                {
                    receipt = item.Value.ToString();
                    break;
                }
            }

            // Update DB record
            var transaction = _db.StkPushTransactions
                .FirstOrDefault(t => t.CheckoutRequestID == checkoutRequestId);

            if (transaction != null)
            {
                transaction.ResultCode = resultCode;
                transaction.ResultDesc = resultDesc;
                transaction.MpesaReceiptNumber = receipt;
                transaction.Timestamp = DateTime.UtcNow;

                await _db.SaveChangesAsync();
            }

            // Always return 200 OK to Safaricom
            return Ok(new { message = "Callback received" });
        }
        catch (Exception ex)
        {
            // Log the error and return 200 OK anyway (Safaricom expects 200)
            Console.WriteLine($"Callback error: {ex.Message}");
            return Ok(new { message = "Callback received but error occurred" });
        }
    }

    [HttpGet("status/{checkoutRequestId}")]
    public async Task<IActionResult> GetPaymentStatus(string checkoutRequestId)
    {
        if (string.IsNullOrWhiteSpace(checkoutRequestId))
            return BadRequest("CheckoutRequestID is required.");

        var transaction = await _daraja.CheckTransactionStatusAsync(checkoutRequestId);

        if (transaction == null)
            return NotFound("Transaction not found.");

        string paymentStatus;

        if (transaction.ResultCode == "0" && transaction.ResultDesc.Contains("processed successfully"))
            paymentStatus = "Success";
        else if (transaction.ResultCode == "0")
            paymentStatus = "Pending"; // initial acceptance
        else if (transaction.ResultCode == "1032")
            paymentStatus = "Cancelled";
        else if (transaction.ResultCode == "1037")
            paymentStatus = "NoResponse"; // "No response from user"
        else if (transaction.ResultCode == "1")
            paymentStatus = "Failed"; // insufficient balance
        else
            paymentStatus = "Failed";

        return Ok(new
        {
            transaction.CheckoutRequestID,
            transaction.MpesaReceiptNumber,
            transaction.ResultCode,
            transaction.ResultDesc,
            PaymentStatus = paymentStatus
        });


    }
}

public class StkPushRequestDto
{
    public string Phone { get; set; }
    public decimal Amount { get; set; }
}

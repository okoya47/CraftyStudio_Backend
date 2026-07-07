namespace MpesaAPI.Model;

public class StkPushTransaction
{
    public int Id { get; set; }
    public string PhoneNumber { get; set; }
    public decimal Amount { get; set; }
    public string CheckoutRequestID { get; set; }
    public string MerchantRequestID { get; set; }
    public string? MpesaReceiptNumber { get; set; }
    public string ResultCode { get; set; }
    public string ResultDesc { get; set; }
    public DateTime Timestamp { get; set; }
}

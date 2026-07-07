using API_CRAFTISTIC.DBContext;
using Microsoft.Extensions.Options;
using MpesaAPI.Model;
using Newtonsoft.Json;
using RestSharp;
using System.Text;

public class DarajaService
{
    private readonly craftisticDB _db;
    private readonly DarajaSettings _settings;

    public DarajaService(craftisticDB db, IOptions<DarajaSettings> settings)
    {
        _db = db;
        _settings = settings.Value;
    }

    public async Task<StkPushTransaction> InitiateStkPushAsync(string phoneNumber, decimal amount)
    {
        var accessToken = await GetAccessTokenAsync();
        string timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
        string password = GeneratePassword(_settings.Shortcode, _settings.Passkey, timestamp);

        var stkPushRequest = new
        {
            BusinessShortCode = _settings.Shortcode,
            Password = password,
            Timestamp = timestamp,
            TransactionType = "CustomerPayBillOnline",
            Amount = amount,
            PartyA = phoneNumber,
            PartyB = _settings.Shortcode,
            PhoneNumber = phoneNumber,
            CallBackURL = "https://16d7-105-161-144-211.ngrok-free.app/api/mpesa/callback",
            //CallBackUrl = "http://craftwood.runasp.net/api/mpesa/callback",
            AccountReference = "CompanyXLTD",
            TransactionDesc = "Payment for services"
        };

        var client = new RestClient($"{_settings.BaseUrl}/mpesa/stkpush/v1/processrequest");
        var request = new RestRequest(Method.POST);
        request.AddHeader("Authorization", $"Bearer {accessToken}");
        request.AddHeader("Content-Type", "application/json");
        request.AddJsonBody(stkPushRequest);

        var response = await client.ExecuteAsync(request);
        dynamic json = JsonConvert.DeserializeObject(response.Content);

        var transaction = new StkPushTransaction
        {
            PhoneNumber = phoneNumber,
            Amount = amount,
            CheckoutRequestID = json.CheckoutRequestID,
            MerchantRequestID = json.MerchantRequestID,
            ResultCode = json.ResponseCode,
            ResultDesc = json.ResponseDescription,
            Timestamp = DateTime.UtcNow

        };

        _db.StkPushTransactions.Add(transaction);
        await _db.SaveChangesAsync();

        return transaction;
    }

    public async Task<bool> IsPaymentSuccessfulAsync(string checkoutRequestId)
    {
        var accessToken = await GetAccessTokenAsync();
        string timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
        string password = GeneratePassword(_settings.Shortcode, _settings.Passkey, timestamp);

        var queryRequest = new
        {
            BusinessShortCode = _settings.Shortcode,
            Password = password,
            Timestamp = timestamp,
            CheckoutRequestID = checkoutRequestId
        };

        var client = new RestClient($"{_settings.BaseUrl}/mpesa/stkpushquery/v1/query");
        var request = new RestRequest(Method.POST);
        request.AddHeader("Authorization", $"Bearer {accessToken}");
        request.AddHeader("Content-Type", "application/json");
        request.AddJsonBody(queryRequest);

        var response = await client.ExecuteAsync(request);
        dynamic json = JsonConvert.DeserializeObject(response.Content);

        var transaction = _db.StkPushTransactions.FirstOrDefault(t => t.CheckoutRequestID == checkoutRequestId);
        if (transaction != null)
        {
            transaction.ResultCode = json.ResultCode;
            transaction.ResultDesc = json.ResultDesc;
            transaction.MpesaReceiptNumber = json.ResultCode == "0" ? json.MpesaReceiptNumber : null;
            await _db.SaveChangesAsync();

            return json.ResultCode == "0"; // success
        }

        return false; // transaction not found or failed
    }

    public async Task<StkPushTransaction?> CheckTransactionStatusAsync(string checkoutRequestId)
    {
        await UpdateTransactionStatusAsync(checkoutRequestId);
        return _db.StkPushTransactions.FirstOrDefault(t => t.CheckoutRequestID == checkoutRequestId);
    }


    public async Task UpdateTransactionStatusAsync(string checkoutRequestId)
    {
        var accessToken = await GetAccessTokenAsync();
        string timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
        string password = GeneratePassword(_settings.Shortcode, _settings.Passkey, timestamp);

        var queryRequest = new
        {
            BusinessShortCode = _settings.Shortcode,
            Password = password,
            Timestamp = timestamp,
            CheckoutRequestID = checkoutRequestId
        };

        var client = new RestClient($"{_settings.BaseUrl}/mpesa/stkpushquery/v1/query");
        var request = new RestRequest(Method.POST);
        request.AddHeader("Authorization", $"Bearer {accessToken}");
        request.AddHeader("Content-Type", "application/json");
        request.AddJsonBody(queryRequest);

        var response = await client.ExecuteAsync(request);
        dynamic json = JsonConvert.DeserializeObject(response.Content);

        var transaction = _db.StkPushTransactions.FirstOrDefault(t => t.CheckoutRequestID == checkoutRequestId);
        if (transaction != null)
        {
            transaction.ResultCode = json.ResultCode;
            transaction.ResultDesc = json.ResultDesc;
            transaction.MpesaReceiptNumber = json.ResultCode == "0" ? json.MpesaReceiptNumber : null;
            await _db.SaveChangesAsync();
        }
    }

    private async Task<string> GetAccessTokenAsync()
    {
        var client = new RestClient($"{_settings.BaseUrl}/oauth/v1/generate?grant_type=client_credentials");
        var request = new RestRequest(Method.GET);
        string credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{_settings.ConsumerKey}:{_settings.ConsumerSecret}"));
        request.AddHeader("Authorization", $"Basic {credentials}");

        var response = await client.ExecuteAsync(request);
        dynamic json = JsonConvert.DeserializeObject(response.Content);
        return json.access_token;
    }

    private string GeneratePassword(int shortcode, string passkey, string timestamp)
    {
        string raw = $"{shortcode}{passkey}{timestamp}";
        return Convert.ToBase64String(Encoding.UTF8.GetBytes(raw));
    }
}

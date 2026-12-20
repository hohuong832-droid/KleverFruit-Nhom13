using KleverFruitMVC.Models;

namespace KleverFruitMVC.Services;

public class VnPayPaymentResponse
{
    public bool Success { get; set; }
    public string OrderCode { get; set; } = string.Empty;
    public string TransactionId { get; set; } = string.Empty;
    public string VnPayResponseCode { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

public interface IVnPayService
{
    bool IsConfigured();
    string CreatePaymentUrl(Order order, HttpContext context);
    VnPayPaymentResponse PaymentExecute(IQueryCollection collections);
}

public class VnPayService : IVnPayService
{
    private readonly IConfiguration _config;

    public VnPayService(IConfiguration config) => _config = config;

    public bool IsConfigured()
    {
        var tmn = _config["VnPay:TmnCode"];
        var secret = _config["VnPay:HashSecret"];
        return !string.IsNullOrWhiteSpace(tmn)
            && !string.IsNullOrWhiteSpace(secret)
            && tmn != "YOUR_VNP_TMNCODE"
            && secret != "YOUR_VNP_HASHSECRET";
    }

    public string CreatePaymentUrl(Order order, HttpContext context)
    {
        var vnpay = new VnPayLibrary();
        var nowVn = DateTime.UtcNow.AddHours(7);

        var returnUrl = _config["VnPay:ReturnUrl"];
        if (string.IsNullOrWhiteSpace(returnUrl))
        {
            returnUrl = $"{context.Request.Scheme}://{context.Request.Host}/Cart/VnPayReturn";
        }

        vnpay.AddRequestData("vnp_Version", _config["VnPay:Version"] ?? "2.1.0");
        vnpay.AddRequestData("vnp_Command", _config["VnPay:Command"] ?? "pay");
        vnpay.AddRequestData("vnp_TmnCode", _config["VnPay:TmnCode"]);
        vnpay.AddRequestData("vnp_Amount", ((long)order.TotalAmount * 100).ToString());
        vnpay.AddRequestData("vnp_CreateDate", nowVn.ToString("yyyyMMddHHmmss"));
        vnpay.AddRequestData("vnp_CurrCode", _config["VnPay:CurrCode"] ?? "VND");
        vnpay.AddRequestData("vnp_IpAddr", VnPayLibrary.GetIpAddress(context));
        vnpay.AddRequestData("vnp_Locale", _config["VnPay:Locale"] ?? "vn");
        vnpay.AddRequestData("vnp_OrderInfo", $"Thanh toan don hang {order.OrderCode}");
        vnpay.AddRequestData("vnp_OrderType", "other");
        vnpay.AddRequestData("vnp_ReturnUrl", returnUrl);
        vnpay.AddRequestData("vnp_TxnRef", order.OrderCode);
        var bankCode = _config["VnPay:BankCode"];
        if (!string.IsNullOrWhiteSpace(bankCode))
            vnpay.AddRequestData("vnp_BankCode", bankCode);

        var baseUrl = _config["VnPay:BaseUrl"] ?? "https://sandbox.vnpayment.vn/paymentv2/vpcpay.html";
        var hashSecret = _config["VnPay:HashSecret"] ?? string.Empty;

        return vnpay.CreateRequestUrl(baseUrl, hashSecret);
    }

    public VnPayPaymentResponse PaymentExecute(IQueryCollection collections)
    {
        var vnpay = new VnPayLibrary();
        foreach (var (key, value) in collections)
        {
            if (!string.IsNullOrEmpty(key) && key.StartsWith("vnp_"))
            {
                vnpay.AddResponseData(key, value.ToString());
            }
        }

        var orderCode = vnpay.GetResponseData("vnp_TxnRef");
        var transactionId = vnpay.GetResponseData("vnp_TransactionNo");
        var responseCode = vnpay.GetResponseData("vnp_ResponseCode");
        var secureHash = collections["vnp_SecureHash"].ToString();
        var hashSecret = _config["VnPay:HashSecret"] ?? string.Empty;

        var isValidSignature = vnpay.ValidateSignature(secureHash, hashSecret);
        if (!isValidSignature)
        {
            return new VnPayPaymentResponse
            {
                Success = false,
                OrderCode = orderCode,
                VnPayResponseCode = responseCode,
                Message = "Chữ ký xác thực VNPay không hợp lệ."
            };
        }

        var isPaid = responseCode == "00";
        return new VnPayPaymentResponse
        {
            Success = isPaid,
            OrderCode = orderCode,
            TransactionId = transactionId,
            VnPayResponseCode = responseCode,
            Message = isPaid
                ? "Thanh toán VNPay thành công!"
                : $"Thanh toán không thành công (Mã lỗi VNPay: {responseCode})."
        };
    }
}

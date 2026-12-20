using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using KleverFruitMVC.Data;
using KleverFruitMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KleverFruitMVC.Controllers;

public record ChatAskRequest(string Message);
public record ChatHistoryItem(string Role, string Text);
public record ChatProductCard(int Id, string Name, string ImageUrl, string PriceText, string Origin, int? DefaultVariantId);

public class ChatController(AppDbContext db, IConfiguration config, IHttpClientFactory httpFactory) : Controller
{
    private const string HistoryKey = "KF_CHAT_HISTORY";

    [HttpGet]
    public async Task<IActionResult> TestGemini()
    {
        var (reply, ok, err) = await TryAskGeminiAsync("Trả lời đúng 2 chữ: Xin chào", [], null);
        return Json(new { ok, reply, err });
    }

    [HttpPost]
    public IActionResult Reset()
    {
        HttpContext.Session.Remove(HistoryKey);
        return Json(new { ok = true });
    }

    [HttpPost]
    public async Task<IActionResult> Ask([FromBody] ChatAskRequest? req)
    {
        var msg = (req?.Message ?? "").Trim();
        if (string.IsNullOrWhiteSpace(msg))
            return Json(new { reply = "Bạn hãy nhập câu hỏi để Klever Fruit hỗ trợ nhé!", products = Array.Empty<ChatProductCard>(), mode = "fallback" });

        var history = LoadHistory();
        var orderCtx = await TryLookupOrderAsync(msg);
        var products = await FindRelevantProductsAsync(msg);
        var (reply, usedGemini, geminiErr) = await TryAskGeminiAsync(msg, history, orderCtx);

        if (string.IsNullOrWhiteSpace(reply))
        {
            reply = await FallbackReplyAsync(msg, orderCtx, products);
            usedGemini = false;
        }
        else
        {
            var mentioned = await ExtractMentionedProductsAsync(reply);
            if (mentioned.Any()) products = mentioned;
        }

        // Lưu tối đa 8 tin nhắn (4 lượt hỏi-đáp) vào Session để AI nhớ ngữ cảnh
        history.Add(new("user", msg));
        var plain = Regex.Replace(reply, "<.*?>", " ").Trim();
        history.Add(new("model", plain.Length > 500 ? plain[..500] : plain));
        if (history.Count > 8) history = history[^8..];
        HttpContext.Session.SetString(HistoryKey, JsonSerializer.Serialize(history));

        // Ghi log vào SQL Server cho trang Admin/Chats
        db.ChatMessages.Add(new ChatMessage
        {
            SenderName = User.Identity?.IsAuthenticated == true ? (User.Identity.Name ?? "Khách hàng") : "Khách vãng lai",
            CustomerMessage = msg, BotReply = reply, IsResolved = false, CreatedAt = DateTime.Now
        });
        await db.SaveChangesAsync();

        return Json(new { reply, products, mode = usedGemini ? "gemini" : "fallback", debugError = usedGemini ? null : geminiErr });
    }

    private List<ChatHistoryItem> LoadHistory()
    {
        try { return JsonSerializer.Deserialize<List<ChatHistoryItem>>(HttpContext.Session.GetString(HistoryKey) ?? "[]") ?? []; }
        catch { return []; }
    }

    private static ChatProductCard ToCard(Product p, bool rangePrice = false) => new(
        p.Id, p.Name, p.ImageUrl,
        rangePrice && p.MinPrice != p.MaxPrice ? $"{p.MinPrice:N0}₫ - {p.MaxPrice:N0}₫" : $"{p.MinPrice:N0}₫",
        p.Origin?.Name ?? "Nhập khẩu",
        p.Variants.OrderBy(v => v.EffectivePrice).FirstOrDefault()?.Id);

    private async Task<string?> TryLookupOrderAsync(string msg)
    {
        var lower = msg.ToLowerInvariant();
        var codeMatch = Regex.Match(msg, @"\bKF\d{6,}\b", RegexOptions.IgnoreCase);
        Order? order = null;

        if (codeMatch.Success)
        {
            var code = codeMatch.Value.ToUpperInvariant();
            order = await db.Orders.Include(o => o.OrderItems).FirstOrDefaultAsync(o => o.OrderCode.ToUpper() == code);
            if (order == null) return $"Không tìm thấy đơn hàng có mã {code} trong hệ thống.";
        }
        else if (new[] { "đơn hàng", "tra cứu đơn", "kiểm tra đơn", "đơn của tôi" }.Any(lower.Contains))
        {
            var user = User.Identity?.IsAuthenticated == true ? User.Identity.Name : null;
            if (!string.IsNullOrWhiteSpace(user))
                order = await db.Orders.Include(o => o.OrderItems)
                    .Where(o => o.Email == user || (o.User != null && o.User.UserName == user))
                    .OrderByDescending(o => o.CreatedAt).FirstOrDefaultAsync();
            if (order == null) return "Khách muốn tra cứu đơn hàng nhưng chưa cung cấp mã đơn (dạng KF...). Hãy mời khách nhập mã đơn hàng để tra cứu ngay.";
        }

        if (order == null) return null;
        var items = order.OrderItems.Any() ? string.Join(", ", order.OrderItems.Select(i => $"{i.ProductName} x{i.Quantity}")) : "Sản phẩm Klever Fruit";
        return $"Đơn hàng {order.OrderCode}: Trạng thái = {order.Status}, Thanh toán = {order.PaymentMethod} ({order.PaymentStatus}), Tổng tiền = {order.TotalAmount:N0}₫, Đặt lúc = {order.CreatedAt:dd/MM/yyyy HH:mm}, Sản phẩm = {items}.";
    }

    private async Task<List<ChatProductCard>> FindRelevantProductsAsync(string msg)
    {
        var lower = msg.ToLowerInvariant();
        string[] triggers = ["nho", "táo", "tao", "cherry", "dưa", "dua", "việt quất", "dâu", "lê", "đào", "vitamin", "quà", "giỏ", "hộp", "biếu", "tặng", "giá", "mua", "bán", "triệu", "ngàn", "nghìn", "500k", "1tr", "2tr"];
        if (!triggers.Any(lower.Contains)) return [];

        var all = await db.Products.Include(p => p.Variants).Include(p => p.Origin).Where(p => p.IsActive).ToListAsync();
        decimal? maxBudget = null;
        var mTr = Regex.Match(lower, @"(\d+(?:[.,]\d+)?)\s*(?:triệu|tr|cu|củ)");
        var mK = Regex.Match(lower, @"(\d+)\s*(?:k|nghìn|ngàn)");
        if (mTr.Success && decimal.TryParse(mTr.Groups[1].Value.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var tr)) maxBudget = tr * 1_000_000m;
        else if (mK.Success && decimal.TryParse(mK.Groups[1].Value, out var k)) maxBudget = k * 1_000m;

        bool wantsGift = new[] { "quà", "giỏ", "hộp", "biếu", "tặng", "sinh nhật", "đối tác" }.Any(lower.Contains);
        IEnumerable<Product> pool = wantsGift ? all.Where(p => p.IsGift) : all;
        if (maxBudget.HasValue) pool = pool.Where(p => p.MinPrice > 0 && p.MinPrice <= maxBudget.Value);

        HashSet<string> stop = ["giá", "bao", "nhiêu", "mua", "tìm", "có", "bán", "không", "cho", "hỏi", "trái", "cây", "tư", "vấn", "dưới", "tầm", "khoảng", "triệu", "ngàn", "nghìn", "shop", "cửa", "hàng", "mình", "tôi", "bạn", "nhé", "với", "nào", "được"];
        var kws = lower.Split([' ', ',', '.', '?', '!', '-', ':'], StringSplitOptions.RemoveEmptyEntries).Where(w => w.Length >= 3 && !stop.Contains(w)).ToList();

        var matched = (wantsGift || maxBudget.HasValue)
            ? pool.OrderByDescending(p => p.IsBestSeller).ThenBy(p => p.MinPrice).Take(3)
            : kws.Any()
                ? pool.Where(p => kws.Any(k =>
                    p.Name.ToLowerInvariant().Split([' ', '-', ',', '.', '(', ')'], StringSplitOptions.RemoveEmptyEntries).Contains(k) ||
                    (p.Origin?.Name ?? "").ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries).Contains(k))).Take(3)
                : [];

        return matched.Select(p => ToCard(p)).ToList();
    }

    private async Task<List<ChatProductCard>> ExtractMentionedProductsAsync(string replyHtml)
    {
        var plain = WebUtility.HtmlDecode(Regex.Replace(replyHtml, "<.*?>", " ")).ToLowerInvariant();
        var all = await db.Products.Include(p => p.Variants).Include(p => p.Origin).Where(p => p.IsActive).ToListAsync();
        return all.Select(p =>
        {
            var name = p.Name.ToLowerInvariant();
            int idx = plain.IndexOf(name, StringComparison.Ordinal);
            if (idx < 0)
            {
                var shortName = name.Split(['-', '('], StringSplitOptions.RemoveEmptyEntries)[0].Trim();
                if (shortName.Length >= 10) idx = plain.IndexOf(shortName, StringComparison.Ordinal);
            }
            return (Prod: p, Idx: idx);
        })
        .Where(x => x.Idx >= 0).OrderBy(x => x.Idx).Take(3)
        .Select(x => ToCard(x.Prod, rangePrice: true)).ToList();
    }

    private async Task<(string? Reply, bool UsedGemini, string? Error)> TryAskGeminiAsync(string userMsg, List<ChatHistoryItem> history, string? orderCtx)
    {
        var apiKey = config["Gemini:ApiKey"]?.Trim();
        if (string.IsNullOrWhiteSpace(apiKey) || apiKey == "YOUR_GEMINI_API_KEY")
            return (null, false, "Chưa cấu hình Gemini:ApiKey trong appsettings.json");

        try
        {
            var products = await db.Products.Include(p => p.Variants).Include(p => p.Origin).Where(p => p.IsActive).OrderByDescending(p => p.IsBestSeller).ToListAsync();
            var vouchers = await db.Vouchers.Where(v => v.IsActive && v.ExpiryDate >= DateTime.Now && v.UsedCount < v.UsageLimit).ToListAsync();
            var stores = await db.Stores.Where(s => s.IsActive).ToListAsync();

            var productLines = string.Join("\n", products.Select(p =>
                $"- [ID:{p.Id}] {p.Name} | Xuất xứ: {p.Origin?.Name} | Quà tặng: {(p.IsGift ? "Có" : "Không")} | Quy cách: {string.Join("; ", p.Variants.Select(v => $"{v.WeightOrSize}: {v.EffectivePrice:N0}đ (tồn {v.StockQuantity})"))}"));
            var voucherLines = vouchers.Any() ? string.Join("; ", vouchers.Select(v => $"{v.Code} ({v.Title}, tối thiểu {v.MinOrderAmount:N0}đ)")) : "Chưa có";
            var storeLines = string.Join("; ", stores.Select(s => $"{s.Name} ({s.Address}, ĐT: {s.Phone})"));

            var systemPrompt = $"""
                Bạn là trợ lý AI thân thiện của Klever Fruit (trái cây nhập khẩu cao cấp).
                Chính sách: Hoàn tiền & đổi trả KHÔNG LÝ DO 48h; giao nhanh nội thành HN & TP.HCM trong 2h; thanh toán COD, VietQR, VNPay; Hotline 1900 63 38 83.
                Voucher: {voucherLines}.
                Chi nhánh: {storeLines}.
                {(string.IsNullOrWhiteSpace(orderCtx) ? "" : $"ĐƠN HÀNG TRA CỨU TỪ SQL:\n{orderCtx}")}
                Sản phẩm & tồn kho thực tế:
                {productLines}
                Quy tắc: Trả lời chính xác theo dữ liệu trên, nhắc rõ tên sản phẩm (thẻ sản phẩm tự hiện bên dưới), nhớ ngữ cảnh hội thoại, câu hỏi ngoài lề trả lời ngắn gọn 3-5 câu cùng ngôn ngữ với khách.
                """;

            var contents = history.Select(t => (object)new { role = t.Role == "model" ? "model" : "user", parts = new[] { new { text = t.Text } } }).ToList();
            contents.Add(new { role = "user", parts = new[] { new { text = userMsg } } });

            var payloadJson = JsonSerializer.Serialize(new
            {
                system_instruction = new { parts = new[] { new { text = systemPrompt } } },
                contents,
                generationConfig = new { maxOutputTokens = 300, temperature = 0.6 }
            });

            var client = httpFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(45);
            string? lastErr = null;

            foreach (var m in new[] { "gemini-3.5-flash-lite", "gemini-3.8-flash" })
            {
                var url = $"https://generativelanguage.googleapis.com/v1beta/models/{m}:generateContent";
                using var req = new HttpRequestMessage(HttpMethod.Post, url) { Content = new StringContent(payloadJson, Encoding.UTF8, "application/json") };
                req.Headers.Add("x-goog-api-key", apiKey);

                var res = await client.SendAsync(req);
                var body = await res.Content.ReadAsStringAsync();
                if (res.StatusCode == HttpStatusCode.Unauthorized)
                {
                    using var req2 = new HttpRequestMessage(HttpMethod.Post, $"{url}?key={Uri.EscapeDataString(apiKey)}") { Content = new StringContent(payloadJson, Encoding.UTF8, "application/json") };
                    res = await client.SendAsync(req2);
                    body = await res.Content.ReadAsStringAsync();
                }

                if (!res.IsSuccessStatusCode) { lastErr = $"HTTP {(int)res.StatusCode} ({m}): {(body.Length > 180 ? body[..180] : body)}"; continue; }

                using var doc = JsonDocument.Parse(body);
                var raw = doc.RootElement.GetProperty("candidates")[0].GetProperty("content").GetProperty("parts")[0].GetProperty("text").GetString();
                if (string.IsNullOrWhiteSpace(raw)) continue;

                var safe = Regex.Replace(WebUtility.HtmlEncode(raw.Trim()), @"\*\*(.+?)\*\*", "<b>$1</b>").Replace("\r\n", "<br/>").Replace("\n", "<br/>");
                return (safe, true, null);
            }
            return (null, false, lastErr ?? "Không nhận được phản hồi từ Gemini");
        }
        catch (Exception ex) { return (null, false, ex.Message); }
    }

    private async Task<string> FallbackReplyAsync(string msg, string? orderCtx, List<ChatProductCard> suggested)
    {
        if (!string.IsNullOrWhiteSpace(orderCtx)) return $"📦 <b>Kết quả tra cứu đơn hàng:</b><br/>{WebUtility.HtmlEncode(orderCtx)}";
        var l = msg.ToLowerInvariant();
        if (new[] { "mã giảm", "voucher", "khuyến mãi" }.Any(l.Contains))
        {
            var vs = await db.Vouchers.Where(v => v.IsActive && v.ExpiryDate >= DateTime.Now && v.UsedCount < v.UsageLimit).ToListAsync();
            if (vs.Any()) return "Các mã giảm giá đang áp dụng:<br/>" + string.Join("<br/>", vs.Select(v => $"• Mã <b>{v.Code}</b>: {v.Title} (đơn từ {v.MinOrderAmount:N0}₫)"));
        }
        if (new[] { "đổi trả", "hoàn tiền", "48h", "bảo hành" }.Any(l.Contains))
            return "Klever Fruit áp dụng <b>hoàn tiền &amp; đổi trả KHÔNG LÝ DO trong 48h</b>. Hotline: <b>1900 63 38 83</b>.";
        if (new[] { "vnpay", "qr", "thanh toán", "chuyển khoản" }.Any(l.Contains))
            return "Hệ thống hỗ trợ 3 hình thức: <b>VNPay</b>, <b>Quét mã VietQR</b>, và <b>Thanh toán khi nhận hàng (COD)</b>.";
        if (new[] { "giao hàng", "ship", "bao lâu", "nhanh" }.Any(l.Contains))
            return "Klever Fruit giao nhanh nội thành Hà Nội &amp; TP.HCM trong <b>2 giờ</b> (miễn phí nội thành) hoặc nhận tại cửa hàng.";
        if (new[] { "cửa hàng", "địa chỉ", "chi nhánh", "hà nội", "hcm", "sài gòn" }.Any(l.Contains))
        {
            var stores = await db.Stores.Where(s => s.IsActive).ToListAsync();
            if (l.Contains("hà nội")) stores = stores.Where(s => s.City.Contains("Hà Nội")).ToList();
            else if (l.Contains("hcm") || l.Contains("hồ chí minh") || l.Contains("sài gòn")) stores = stores.Where(s => s.City.Contains("Hồ Chí Minh")).ToList();
            return "Hệ thống cửa hàng:<br/>" + string.Join("<br/>", stores.Take(4).Select(s => $"• <b>{s.Name}</b>: {s.Address} (ĐT: {s.Phone})")) + "<br/><a href='/Home/Stores' class='text-decoration-underline fw-semibold'>Xem tất cả cửa hàng &rarr;</a>";
        }
        return suggested.Any()
            ? "Mình gợi ý các sản phẩm phù hợp nhất ngay bên dưới, bạn bấm <b>Xem</b> hoặc <b>+ Giỏ</b> trực tiếp nhé:"
            : "Cảm ơn bạn đã nhắn tin! Bạn có thể hỏi về sản phẩm, giỏ quà, voucher, cửa hàng hoặc tra cứu mã đơn <b>KF...</b> nhé!";
    }
}

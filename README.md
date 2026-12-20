# Klever Fruit – Website bán hoa quả

Đồ án học phần **Phát triển ứng dụng web**, Trường Kỹ thuật và Công nghệ, Trường Đại học Vinh.

- **Đề tài:** Xây dựng website bán hoa quả Klever Fruit
- **Nhóm 13**, GVHD: ThS. Lê Văn Thành
- **Thành viên:** Hồ Sỹ Hưởng (nhóm trưởng), Nguyễn Bảo Quốc, Dương Hữu Phước, Phan Tiến Thế

## Công nghệ

ASP.NET Core MVC (.NET 10), Entity Framework Core 8, ASP.NET Core Identity, SQL Server, Bootstrap 5, Chart.js, VNPay (sandbox), VietQR, Google Gemini API (chatbot hỗ trợ).

## Chạy dự án

1. Cài .NET 10 SDK và SQL Server (mặc định dùng `.\SQLEXPRESS`).
2. Kiểm tra chuỗi kết nối `DefaultConnection` trong `appsettings.json`.
3. Điền khóa riêng vào `appsettings.json` (bản trên GitHub để trống):
   - `Gemini:ApiKey` – khóa Google Gemini cho chatbot.
   - `VnPay:TmnCode`, `VnPay:HashSecret` – thông tin VNPay sandbox.
4. Mở `KleverFruitMVC.csproj` bằng Visual Studio rồi chạy (F5), hoặc:

   ```bash
   dotnet run
   ```

   Lần chạy đầu, ứng dụng tự tạo cơ sở dữ liệu và dữ liệu mẫu (`Data/DbInitializer.cs`). File `KleverFruitDb.sql` là script tạo CSDL tương đương.

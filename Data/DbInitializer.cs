using KleverFruitMVC.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace KleverFruitMVC.Data;

public static class DbInitializer
{
    private const string ImgNhoVip = "https://cdn.hstatic.net/products/200000528965/nho-mau-don-han-quoc-klever-fruit_646268c0e9634dfd8e650f0774d03e02_master.jpg";
    private const string ImgNhoGolden = "https://cdn.hstatic.net/products/200000528965/nho-golden-shine-muscat-doc-quyen-tai-klever-fruit_2b9433c3cb094a0292914f45b66c2996_master.jpg";
    private const string ImgNho450 = "https://cdn.hstatic.net/products/200000528965/nho-han-shine-muscat-450-gram__2__47aa7d2a74f94cd1a6a15129fe6f6843_master.jpg";
    private const string ImgNhoRoyal = "https://cdn.hstatic.net/products/200000528965/nho-royal-vine-han-quoc_eab546281b704526a21fa71d9ff33094_master.jpg";
    private const string ImgTaoToki = "https://cdn.hstatic.net/products/200000528965/tao-toki-nhat-ban_02dee446ec5e4715b2237aee0b22a25d_master.jpg";
    private const string ImgHopQuaCherryMy = "https://cdn.hstatic.net/products/200000528965/ine-muscat-han-quoc-va-cherry-my-chuc-suc-khoe-sep-doi-tac-dong-nghiep_98c7092041f446b088d89d6fdad2268f_master.jpg";
    private const string ImgHopQuaCherryVang = "https://cdn.hstatic.net/products/200000528965/a-shine-muscat-han-quoc-mix-cherry-vang-cam-on-sep-doi-tac-dong-nghiep_e6626f54de3b4a33bec38e7125696774_master.jpg";
    private const string ImgHopGoNho = "https://cdn.hstatic.net/products/200000528965/hop-go-qua-tang-nho-shine-muscat-han-quoc-02-chum-1_d33f7092a9294015a416e0a00aa4b356_master.jpg";
    private const string ImgGioQuaChucMung = "https://cdn.hstatic.net/products/200000528965/gio-trai-cay-dep-chuc-mung_7552bd1808be4fcd89600645fdbd4f16_master.jpg";
    private const string ImgGioQuaChaoHe = "https://product.hstatic.net/200000528965/product/2.gio-qua-trai-cay-nhap-khau-cao-cap-chao-he-549k-900-900_1974b62f51994539a580c43cff97f6c4_master.jpg";
    private const string ImgHopQuaTrungThu = "https://cdn.hstatic.net/products/200000528965/hop-qua-trung-thu-2026-nho-han-shine-muscat-mix-cherry-do_ab64fc5b08ef410da4924501372b4cd0_master.jpg";
    private const string ImgHopQuaHong = "https://cdn.hstatic.net/products/200000528965/hop-qua-trung-thu-tone-hong-nguyet-hong_cf54d795c34740849741ab93351c6d9d_master.jpg";
    private const string ImgHopQuaTetRoyal = "https://product.hstatic.net/200000528965/product/hop-qua-tet-nho-royal-vine-han-quoc_d4204dc539db4b539b9fe72b16184cab_master.jpg";
    private const string ImgGioQuaVip = "https://product.hstatic.net/200000528965/product/2999k3._ea4b896afbc6420c94256eb08282598e_master.jpg";

    private const string ImgVitT2 = "https://cdn.hstatic.net/products/200000528965/vitamin-cho-gia-dinh-5-nguoi-ngay-thu-2-nang-luong-cho-tuan-moi_c91a933b1b8e40d19c0cf481a7288762_master.jpg";
    private const string ImgVitT4 = "https://cdn.hstatic.net/products/200000528965/vitamin-cho-gia-dinh-5-nguoi-ngay-thu-4-trai-ngot-cho-suc-khoe_b730ff83d2854fe7a5d98ad7c5168d10_master.jpg";
    private const string ImgVitT5 = "https://cdn.hstatic.net/products/200000528965/vitamin-cho-gia-dinh-5-nguoi-ngay-thu-5-tuoi-mat-moi-ngay_a887f2bd66d24acfa4228331dfeef3f0_master.jpg";
    private const string ImgVitT6 = "https://cdn.hstatic.net/products/200000528965/vitamin-cho-gia-dinh-5-nguoi-ngay-thu-6-bo-duong-cho-ca-nha_3ae7bfea07f8450ebaef3b71814bcb67_master.jpg";
    private const string ImgVitT6Light = "https://cdn.hstatic.net/products/200000528965/vitamin-cho-gia-dinh-4-5-nguoi-thu-6_f9bc8e6d88dd46a3b2a50d7751f0b5bd_master.jpg";
    private const string ImgVitT7 = "https://cdn.hstatic.net/products/200001193544/ngay-thu-7-trai-cay-cao-cap-cuoi-tuan_feabf667afd94559a38d38a1026b9c32_28e5ed35e5fb485ba684c4c6638ee9f4_master.jpg";
    private const string ImgVitCN = "https://cdn.hstatic.net/products/200000528965/vitamin-cho-gia-dinh-5-nguoi-ngay-chu-nhat-sum-vay-cung-dinh-duong_a41f4c42a4f84eb38f12edb39029361f_master.jpg";
    private const string ImgPolicyPack = "https://cdn.hstatic.net/products/200001193544/di-kem-san-pham-klever-fruit-chua-vat_cc9f5d93347a4dd09337a262cc33ba9b_34b9634e881749f096f3bac6276e5695_master.jpg";

    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        var context = serviceProvider.GetRequiredService<AppDbContext>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        await context.Database.EnsureCreatedAsync();

        // Tự động tạo bảng Vouchers và thêm cột VoucherCode/DiscountAmount vào Orders nếu DB cũ chưa có
        await context.Database.ExecuteSqlRawAsync(@"
            IF OBJECT_ID(N'[Vouchers]', N'U') IS NULL
            BEGIN
                CREATE TABLE [Vouchers] (
                    [Id] int NOT NULL IDENTITY(1,1) PRIMARY KEY,
                    [Code] nvarchar(40) NOT NULL,
                    [Title] nvarchar(150) NOT NULL,
                    [Description] nvarchar(300) NULL,
                    [DiscountType] nvarchar(20) NOT NULL DEFAULT N'Fixed',
                    [DiscountValue] decimal(18,0) NOT NULL DEFAULT 0,
                    [MinOrderAmount] decimal(18,0) NOT NULL DEFAULT 0,
                    [MaxDiscountAmount] decimal(18,0) NULL,
                    [UsageLimit] int NOT NULL DEFAULT 100,
                    [UsedCount] int NOT NULL DEFAULT 0,
                    [ExpiryDate] datetime2 NOT NULL,
                    [IsActive] bit NOT NULL DEFAULT 1
                );
            END
            IF COL_LENGTH('Orders', 'VoucherCode') IS NULL
                ALTER TABLE [Orders] ADD [VoucherCode] nvarchar(40) NULL;
            IF COL_LENGTH('Orders', 'DiscountAmount') IS NULL
                ALTER TABLE [Orders] ADD [DiscountAmount] decimal(18,0) NOT NULL DEFAULT 0;
IF COL_LENGTH('Products', 'HoverImageUrl') IS NULL
    ALTER TABLE Products ADD HoverImageUrl nvarchar(300) NULL;
        ");

        
        // Tự động tạo 4 bảng mới (Banners, ProductReviews, InventoryLogs, ChatMessages) nếu DB cũ chưa có
        await context.Database.ExecuteSqlRawAsync(@"
            IF OBJECT_ID(N'[Banners]', N'U') IS NULL
            BEGIN
                CREATE TABLE [Banners] (
                    [Id] int NOT NULL IDENTITY(1,1) PRIMARY KEY,
                    [Title] nvarchar(180) NOT NULL,
                    [ImageUrl] nvarchar(400) NOT NULL,
                    [LinkUrl] nvarchar(300) NOT NULL DEFAULT N'/Product',
                    [DisplayOrder] int NOT NULL DEFAULT 1,
                    [IsActive] bit NOT NULL DEFAULT 1
                );
            END
            IF OBJECT_ID(N'[ProductReviews]', N'U') IS NULL
            BEGIN
                CREATE TABLE [ProductReviews] (
                    [Id] int NOT NULL IDENTITY(1,1) PRIMARY KEY,
                    [ProductId] int NOT NULL,
                    [CustomerName] nvarchar(120) NOT NULL,
                    [Rating] int NOT NULL DEFAULT 5,
                    [Comment] nvarchar(800) NOT NULL,
                    [AdminReply] nvarchar(800) NULL,
                    [IsApproved] bit NOT NULL DEFAULT 1,
                    [CreatedAt] datetime2 NOT NULL,
                    CONSTRAINT [FK_ProductReviews_Products] FOREIGN KEY ([ProductId]) REFERENCES [Products]([Id]) ON DELETE CASCADE
                );
            END
            IF OBJECT_ID(N'[InventoryLogs]', N'U') IS NULL
            BEGIN
                CREATE TABLE [InventoryLogs] (
                    [Id] int NOT NULL IDENTITY(1,1) PRIMARY KEY,
                    [ProductVariantId] int NOT NULL,
                    [ProductName] nvarchar(200) NOT NULL,
                    [VariantName] nvarchar(120) NOT NULL,
                    [ChangeQuantity] int NOT NULL,
                    [StockAfter] int NOT NULL,
                    [Reason] nvarchar(250) NOT NULL,
                    [CreatedBy] nvarchar(120) NOT NULL,
                    [CreatedAt] datetime2 NOT NULL,
                    CONSTRAINT [FK_InventoryLogs_ProductVariants] FOREIGN KEY ([ProductVariantId]) REFERENCES [ProductVariants]([Id]) ON DELETE CASCADE
                );
            END
            IF OBJECT_ID(N'[ChatMessages]', N'U') IS NULL
            BEGIN
                CREATE TABLE [ChatMessages] (
                    [Id] int NOT NULL IDENTITY(1,1) PRIMARY KEY,
                    [SenderName] nvarchar(120) NOT NULL,
                    [CustomerMessage] nvarchar(1000) NOT NULL,
                    [BotReply] nvarchar(2000) NULL,
                    [AdminReply] nvarchar(1500) NULL,
                    [IsResolved] bit NOT NULL DEFAULT 0,
                    [CreatedAt] datetime2 NOT NULL,
                    [RepliedAt] datetime2 NULL
                );
            END
        ");

        if (!await context.Banners.AnyAsync())
        {
            context.Banners.AddRange(
                new Banner { Title = "Quà Tặng Doanh Nghiệp Tết 2027 - Vàng Son", ImageUrl = "https://cdn.hstatic.net/themes/200000528965/1001501460/14/slide_2_img_2048x2048.jpg?v=329", LinkUrl = "/Product?type=gift", DisplayOrder = 1, IsActive = true },
                new Banner { Title = "Trái Cây Nhập Khẩu Cao Cấp Chính Ngạch", ImageUrl = "https://cdn.hstatic.net/themes/200001193544/1001500069/14/slide_3_img_2048x2048.jpg?v=152", LinkUrl = "/Product?type=bestseller", DisplayOrder = 2, IsActive = true },
                new Banner { Title = "Bộ Sưu Tập Trái Cây Đang Mùa Tươi Ngon", ImageUrl = "https://cdn.hstatic.net/themes/200000528965/1001501460/14/collection_banner.jpg?v=329", LinkUrl = "/Product", DisplayOrder = 3, IsActive = true }
            );
            await context.SaveChangesAsync();
        }

        if (!await context.ChatMessages.AnyAsync())
        {
            context.ChatMessages.AddRange(
                new ChatMessage { SenderName = "Nguyễn Minh Anh", CustomerMessage = "Shop có xuất hóa đơn VAT cho đơn giỏ quà doanh nghiệp 20 giỏ không?", BotReply = "Klever Fruit hỗ trợ xuất hóa đơn VAT đầy đủ cho đơn hàng doanh nghiệp.", IsResolved = false, CreatedAt = DateTime.Now.AddHours(-3) },
                new ChatMessage { SenderName = "Trần Hoàng Nam", CustomerMessage = "Nho Shine Muscat giao quận 3 TP.HCM mất bao lâu ạ?", BotReply = "Giao nhanh nội thành Hà Nội & TP.HCM trong 2 giờ.", AdminReply = "Dạ chi nhánh 356 Hai Bà Trưng Q.3 giao trong 45–60 phút anh nhé!", IsResolved = true, CreatedAt = DateTime.Now.AddDays(-1), RepliedAt = DateTime.Now.AddHours(-20) }
            );
            await context.SaveChangesAsync();
        }

        if (!await context.Vouchers.AnyAsync())
        {
            context.Vouchers.AddRange(
                new Voucher
                {
                    Code = "FREESHIP-04",
                    Title = "Giao Siêu Tốc 1H – Tươi Tức Thì",
                    Description = "Giảm ngay 42.000₫ phí vận chuyển cho đơn hàng từ 499.000₫",
                    DiscountType = "Fixed",
                    DiscountValue = 42000,
                    MinOrderAmount = 499000,
                    UsageLimit = 200,
                    UsedCount = 12,
                    ExpiryDate = DateTime.Now.AddMonths(6),
                    IsActive = true
                },
                new Voucher
                {
                    Code = "KLEVER150K",
                    Title = "Giảm Ngay 150.000₫ Giỏ Quà Cao Cấp",
                    Description = "Áp dụng cho đơn hàng từ 2.000.000₫ trở lên",
                    DiscountType = "Fixed",
                    DiscountValue = 150000,
                    MinOrderAmount = 2000000,
                    UsageLimit = 100,
                    UsedCount = 8,
                    ExpiryDate = DateTime.Now.AddMonths(6),
                    IsActive = true
                },
                new Voucher
                {
                    Code = "WELCOME10",
                    Title = "Ưu Đãi 10% Khách Hàng Mới",
                    Description = "Giảm 10% (tối đa 200.000₫) cho đơn từ 500.000₫",
                    DiscountType = "Percent",
                    DiscountValue = 10,
                    MinOrderAmount = 500000,
                    MaxDiscountAmount = 200000,
                    UsageLimit = 150,
                    UsedCount = 5,
                    ExpiryDate = DateTime.Now.AddMonths(6),
                    IsActive = true
                }
            );
            await context.SaveChangesAsync();
        }


        string[] roles = { "Admin", "Customer" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        if (await userManager.FindByEmailAsync("admin@kleverfruit.vn") == null)
        {
            var admin = new ApplicationUser
            {
                UserName = "admin@kleverfruit.vn",
                Email = "admin@kleverfruit.vn",
                FullName = "Quản trị viên Klever Fruit",
                PhoneNumber = "1900633883",
                Address = "63 Yên Lãng, Đống Đa, Hà Nội",
                EmailConfirmed = true
            };
            await userManager.CreateAsync(admin, "Admin@123");
            await userManager.AddToRoleAsync(admin, "Admin");
        }

        if (await userManager.FindByEmailAsync("khachhang@kleverfruit.vn") == null)
        {
            var customer = new ApplicationUser
            {
                UserName = "khachhang@kleverfruit.vn",
                Email = "khachhang@kleverfruit.vn",
                FullName = "Nguyễn Minh Anh",
                PhoneNumber = "0912345678",
                Address = "28 Trần Duy Hưng, Cầu Giấy, Hà Nội",
                EmailConfirmed = true
            };
            await userManager.CreateAsync(customer, "User@123");
            await userManager.AddToRoleAsync(customer, "Customer");
        }

        if (!await context.Origins.AnyAsync())
        {
            context.Origins.AddRange(
                new Origin { Name = "Úc", Code = "AU" },
                new Origin { Name = "Mỹ", Code = "US" },
                new Origin { Name = "Hàn Quốc", Code = "KR" },
                new Origin { Name = "Nhật Bản", Code = "JP" },
                new Origin { Name = "New Zealand", Code = "NZ" },
                new Origin { Name = "Việt Nam", Code = "VN" }
            );
            await context.SaveChangesAsync();
        }

        if (!await context.Categories.AnyAsync())
        {
            context.Categories.AddRange(
                new Category { Name = "Cherry Nhập Khẩu", Slug = "cherry-nhap-khau", CategoryType = "Product", DisplayOrder = 1 },
                new Category { Name = "Nho Nhập Khẩu", Slug = "nho-nhap-khau", CategoryType = "Product", DisplayOrder = 2 },
                new Category { Name = "Táo & Lê Nhập Khẩu", Slug = "tao-le-nhap-khau", CategoryType = "Product", DisplayOrder = 3 },
                new Category { Name = "Việt Quất & Dâu Tây", Slug = "viet-quat-dau-tay", CategoryType = "Product", DisplayOrder = 4 },
                new Category { Name = "Giỏ Quà Chúc Mừng", Slug = "gio-qua-chuc-mung", CategoryType = "Gift", DisplayOrder = 5 },
                new Category { Name = "Giỏ Quà Chúc Sức Khỏe", Slug = "gio-qua-chuc-suc-khoe", CategoryType = "Gift", DisplayOrder = 6 },
                new Category { Name = "Hộp Quà Doanh Nghiệp", Slug = "hop-qua-doanh-nghiep", CategoryType = "Gift", DisplayOrder = 7 },
                new Category { Name = "Trái Cây Tươi Hàng Ngày", Slug = "trai-cay-tuoi-hang-ngay", CategoryType = "Daily", DisplayOrder = 8 }
            );
            await context.SaveChangesAsync();
        }

        if (!await context.Stores.AnyAsync())
        {
            context.Stores.AddRange(
                new Store { Name = "Klever Fruit 63 Yên Lãng", City = "Hà Nội", District = "Quận Đống Đa", Address = "63 Yên Lãng, Trung Liệt, Đống Đa, Hà Nội", Phone = "024 3853 1234" },
                new Store { Name = "Klever Fruit 28 Trần Duy Hưng", City = "Hà Nội", District = "Quận Cầu Giấy", Address = "28 Trần Duy Hưng, Trung Hòa, Cầu Giấy, Hà Nội", Phone = "024 3783 5678" },
                new Store { Name = "Klever Fruit 50 Lý Thường Kiệt", City = "Hà Nội", District = "Quận Hoàn Kiếm", Address = "50 Lý Thường Kiệt, Trần Hưng Đạo, Hoàn Kiếm, Hà Nội", Phone = "024 3936 9999" },
                new Store { Name = "Klever Fruit 356 Hai Bà Trưng", City = "TP. Hồ Chí Minh", District = "Quận 3", Address = "356 Hai Bà Trưng, Phường 8, Quận 3, TP. HCM", Phone = "028 3820 1111" },
                new Store { Name = "Klever Fruit 37 Thảo Điền", City = "TP. Hồ Chí Minh", District = "TP. Thủ Đức", Address = "37 Thảo Điền, Phường Thảo Điền, TP. Thủ Đức, TP. HCM", Phone = "028 3519 2222" },
                new Store { Name = "Klever Fruit 216 Phan Đình Phùng", City = "TP. Hồ Chí Minh", District = "Quận Phú Nhuận", Address = "216 Phan Đình Phùng, Phường 1, Phú Nhuận, TP. HCM", Phone = "028 3995 3333" }
            );
            await context.SaveChangesAsync();
        }

        var cats = await context.Categories.ToDictionaryAsync(c => c.Slug, c => c.Id);
        var origs = await context.Origins.ToDictionaryAsync(o => o.Code, o => o.Id);
        var existingSlugs = (await context.Products.Select(p => p.Slug).ToListAsync()).ToHashSet();

        // Nâng cấp ảnh .svg cũ sang ảnh thật nếu có
        var legacyProducts = await context.Products.Where(p => p.ImageUrl.EndsWith(".svg")).ToListAsync();
        if (legacyProducts.Any())
        {
            var fallbackImgs = new[] { ImgHopQuaCherryMy, ImgNhoVip, ImgNhoRoyal, ImgTaoToki, ImgHopGoNho, ImgGioQuaChucMung, ImgHopQuaCherryVang, ImgGioQuaChaoHe };
            for (int i = 0; i < legacyProducts.Count; i++)
                legacyProducts[i].ImageUrl = fallbackImgs[i % fallbackImgs.Length];
            await context.SaveChangesAsync();
        }

        // Bổ sung đầy đủ sản phẩm còn thiếu cho 4 section (Best Seller, Quà Tặng, Sản Phẩm, Sống Lành Mỗi Ngày)
        var catalog = new List<Product>
        {
            new Product
            {
                Name = "Nho Shine Muscat Hàn Quốc VIP - Nho Mẫu Đơn",
                Slug = "nho-mau-don-shine-muscat-han-quoc",
                ShortDescription = "Nho xanh không hạt, hương thơm sữa đặc trưng, vỏ mỏng giòn ngọt thanh.",
                Description = "Nho Shine Muscat Hàn Quốc đạt tiêu chuẩn xuất khẩu cao cấp, bảo quản lạnh 0–4°C.",
                ImageUrl = ImgNhoVip, CategoryId = cats["nho-nhap-khau"], OriginId = origs["KR"], IsBestSeller = true, IsGift = false,
                Variants = new List<ProductVariant>
                {
                    new() { WeightOrSize = "1 Chùm (~700g)", OriginalPrice = 999000, SalePrice = 799000, StockQuantity = 35, SKU = "GR-KR-1" },
                    new() { WeightOrSize = "Hộp Quà 2 Chùm", OriginalPrice = 2798000, SalePrice = 2499000, StockQuantity = 20, SKU = "GR-KR-2" }
                }
            },
            new Product
            {
                Name = "Nho Royal Vine Hàn Quốc - Nho Premium",
                Slug = "nho-royal-vine-han-quoc",
                ShortDescription = "Dòng nho đen cao cấp quả to, vỏ giòn, vị ngọt đậm thơm sang trọng.",
                Description = "Nho Royal Vine Hàn Quốc tuyển chọn từng chùm, thích hợp thưởng thức và biếu tặng.",
                ImageUrl = ImgNhoRoyal, CategoryId = cats["nho-nhap-khau"], OriginId = origs["KR"], IsBestSeller = true, IsGift = false,
                Variants = new List<ProductVariant>
                {
                    new() { WeightOrSize = "1 Chùm (~650g)", OriginalPrice = 959000, SalePrice = 899000, StockQuantity = 30, SKU = "GR-RV-1" },
                    new() { WeightOrSize = "Hộp 2 Chùm VIP", OriginalPrice = 1699000, SalePrice = 1599000, StockQuantity = 18, SKU = "GR-RV-2" }
                }
            },
            new Product
            {
                Name = "Táo Toki Nhật Bản - Táo Vàng Aomori",
                Slug = "tao-toki-nhat-ban",
                ShortDescription = "Táo vàng Aomori nổi tiếng Nhật Bản, mọng nước, thơm dịu và giòn tan.",
                Description = "Lai tạo giữa giống Orin và Fuji cho độ giòn cao, hương thơm dịu ngọt tự nhiên.",
                ImageUrl = ImgTaoToki, CategoryId = cats["tao-le-nhap-khau"], OriginId = origs["JP"], IsBestSeller = true, IsGift = false,
                Variants = new List<ProductVariant>
                {
                    new() { WeightOrSize = "Túi 1kg (3-4 quả)", OriginalPrice = 489000, SalePrice = null, StockQuantity = 50, SKU = "AP-JP-1" },
                    new() { WeightOrSize = "Hộp Quà 6 Quả", OriginalPrice = 950000, SalePrice = 899000, StockQuantity = 20, SKU = "AP-JP-6" }
                }
            },
            new Product
            {
                Name = "Nho Hàn Golden Shine Muscat Chín Cây Độc Quyền",
                Slug = "nho-han-golden-shine-muscat",
                ShortDescription = "Nho Mẫu Đơn chín cây độ ngọt 9-10đ độc quyền tại Klever Fruit.",
                Description = "Thu hái khi đạt độ chín tối ưu trên giàn, quả căng mọng ánh vàng mật ong.",
                ImageUrl = ImgNhoGolden, CategoryId = cats["nho-nhap-khau"], OriginId = origs["KR"], IsBestSeller = true, IsGift = false,
                Variants = new List<ProductVariant>
                {
                    new() { WeightOrSize = "Hộp 1 Chùm VIP", OriginalPrice = 1199000, SalePrice = 999000, StockQuantity = 25, SKU = "GR-GD-1" }
                }
            },
            new Product
            {
                Name = "Hộp Quà Nho Sữa Hàn Quốc Mix Cherry Mỹ VIP",
                Slug = "hop-qua-nho-sua-mix-cherry-my",
                ShortDescription = "Hộp quà chúc sức khỏe Sếp, Đối tác kết hợp Cherry Mỹ và Nho Hàn.",
                Description = "Miễn phí thiết kế thiệp chúc mừng và nơ ruy băng theo yêu cầu.",
                ImageUrl = ImgHopQuaCherryMy, CategoryId = cats["hop-qua-doanh-nghiep"], OriginId = origs["US"], IsBestSeller = true, IsGift = true,
                Variants = new List<ProductVariant>
                {
                    new() { WeightOrSize = "Cỡ Tiêu Chuẩn", OriginalPrice = 1999000, SalePrice = 1799000, StockQuantity = 18, SKU = "GB-CM-1" }
                }
            },
            new Product
            {
                Name = "Hộp Gỗ Quà Tặng Nho Shine Muscat 02 Chùm",
                Slug = "hop-go-qua-tang-nho-shine-muscat",
                ShortDescription = "Hộp gỗ thông khắc tinh tế kèm 2 chùm Nho Mẫu Đơn Hàn Quốc.",
                Description = "Thiết kế hộp gỗ sang trọng, lý tưởng để biếu tặng dịp lễ Tết.",
                ImageUrl = ImgHopGoNho, CategoryId = cats["hop-qua-doanh-nghiep"], OriginId = origs["KR"], IsBestSeller = false, IsGift = true,
                Variants = new List<ProductVariant>
                {
                    new() { WeightOrSize = "Hộp Gỗ 2 Chùm", OriginalPrice = 1699000, SalePrice = 1599000, StockQuantity = 20, SKU = "HG-SM-2" }
                }
            },
            new Product
            {
                Name = "Giỏ Quà Trái Cây Chúc Mừng Cao Cấp",
                Slug = "gio-qua-chuc-mung-cao-cap",
                ShortDescription = "Giỏ mây thủ công tinh tế kết hợp Cherry, Nho xanh, Táo Envy.",
                Description = "Kết thủ công bởi nghệ nhân hoa quả, giao nhanh trong 2h.",
                ImageUrl = ImgGioQuaChucMung, CategoryId = cats["gio-qua-chuc-mung"], OriginId = origs["AU"], IsBestSeller = false, IsGift = true,
                Variants = new List<ProductVariant>
                {
                    new() { WeightOrSize = "Giỏ Size M", OriginalPrice = 1599000, SalePrice = 1449000, StockQuantity = 25, SKU = "GK-CM-M" }
                }
            },
            new Product
            {
                Name = "Hộp Quà Nho Sữa Mix Cherry Vàng Cảm Ơn",
                Slug = "hop-qua-nho-sua-mix-cherry-vang",
                ShortDescription = "Sự kết hợp đẳng cấp giữa Cherry Vàng Rainier Mỹ và Nho Sữa Hàn Quốc.",
                Description = "Món quà cảm ơn tinh tế gửi tặng Sếp, Đối tác hoặc người thân.",
                ImageUrl = ImgHopQuaCherryVang, CategoryId = cats["gio-qua-chuc-suc-khoe"], OriginId = origs["US"], IsBestSeller = false, IsGift = true,
                Variants = new List<ProductVariant>
                {
                    new() { WeightOrSize = "Hộp Tiêu Chuẩn", OriginalPrice = 2499000, SalePrice = 2249000, StockQuantity = 20, SKU = "HQ-CV-1" }
                }
            },
            new Product
            {
                Name = "Giỏ Quà Trái Cây Chào Hè Tươi Mới",
                Slug = "gio-qua-chao-he-tuoi-moi",
                ShortDescription = "Giỏ quà trái cây nhập khẩu tuyển chọn giàu vitamin, thiết kế trẻ trung.",
                Description = "Phù hợp chúc mừng sinh nhật, thăm hỏi sức khỏe gia đình.",
                ImageUrl = ImgGioQuaChaoHe, CategoryId = cats["gio-qua-chuc-suc-khoe"], OriginId = origs["NZ"], IsBestSeller = false, IsGift = true,
                Variants = new List<ProductVariant>
                {
                    new() { WeightOrSize = "Giỏ Tiêu Chuẩn", OriginalPrice = 599000, SalePrice = 549000, StockQuantity = 30, SKU = "GQ-CH-1" }
                }
            },
            new Product
            {
                Name = "Hộp Quà Trái Cây Mix Cherry Đỏ & Dưa Nhật",
                Slug = "hop-qua-mix-cherry-do-dua-nhat",
                ShortDescription = "Hộp quà cao cấp mix Cherry Đỏ, Nho Shine Muscat và Dưa Nhật.",
                Description = "Thiết kế hộp quà sang trọng cho các dịp lễ lớn.",
                ImageUrl = ImgHopQuaTrungThu, CategoryId = cats["hop-qua-doanh-nghiep"], OriginId = origs["JP"], IsBestSeller = false, IsGift = true,
                Variants = new List<ProductVariant>
                {
                    new() { WeightOrSize = "Hộp VIP", OriginalPrice = 2199000, SalePrice = 1999000, StockQuantity = 18, SKU = "HQ-TT-1" }
                }
            },
            new Product
            {
                Name = "Hộp Quà Trái Cây Tone Hồng Nguyệt Hồng",
                Slug = "hop-qua-tone-hong-nguyet-hong",
                ShortDescription = "Hộp quà tông hồng pastel sang trọng tặng đối tác nữ, sinh nhật, 8/3, 20/10.",
                Description = "Tuyển chọn trái cây nhập khẩu tươi ngon, tặng kèm thiệp thiết kế riêng.",
                ImageUrl = ImgHopQuaHong, CategoryId = cats["gio-qua-chuc-mung"], OriginId = origs["KR"], IsBestSeller = false, IsGift = true,
                Variants = new List<ProductVariant>
                {
                    new() { WeightOrSize = "Hộp Tone Hồng", OriginalPrice = 1899000, SalePrice = 1699000, StockQuantity = 20, SKU = "HQ-NH-1" }
                }
            },
            new Product
            {
                Name = "Hộp Quà Tết Nho Royal Vine Hàn Quốc Cao Cấp",
                Slug = "hop-qua-tet-nho-royal-vine",
                ShortDescription = "Hộp quà Tết doanh nghiệp cao cấp Nho Royal Vine nhập khẩu.",
                Description = "Hỗ trợ in logo doanh nghiệp và xuất hóa đơn VAT.",
                ImageUrl = ImgHopQuaTetRoyal, CategoryId = cats["hop-qua-doanh-nghiep"], OriginId = origs["KR"], IsBestSeller = false, IsGift = true,
                Variants = new List<ProductVariant>
                {
                    new() { WeightOrSize = "Hộp VIP Tết", OriginalPrice = 3249000, SalePrice = 2999000, StockQuantity = 15, SKU = "HQ-RV-TET" }
                }
            },
            new Product
            {
                Name = "Giỏ Trái Cây Cao Cấp Dưa Nhật & Táo Nhật",
                Slug = "gio-trai-cay-cao-cap-dua-nhat",
                ShortDescription = "Giỏ quà đại biểu kết hợp Dưa Nhật Musk Melon, Lê Hàn, Táo Nhật và Hồng New Zealand.",
                Description = "Thiết kế sang trọng đẳng cấp dành tặng đối tác VIP.",
                ImageUrl = ImgGioQuaVip, CategoryId = cats["gio-qua-chuc-mung"], OriginId = origs["JP"], IsBestSeller = false, IsGift = true,
                Variants = new List<ProductVariant>
                {
                    new() { WeightOrSize = "Giỏ Đại VIP", OriginalPrice = 2999000, SalePrice = null, StockQuantity = 12, SKU = "GQ-VIP-2999" }
                }
            },
            // 8 sản phẩm Sống Lành Mỗi Ngày (BST Vitamin cho gia đình)
            new Product
            {
                Name = "Vitamin cho gia đình 5 người ngày Chủ nhật - Sum Vầy",
                Slug = "vitamin-gia-dinh-5-nguoi-chu-nhat",
                ShortDescription = "Combo trái cây tươi sum vầy ngày cuối tuần cho gia đình 5 người.",
                Description = "Đóng gói chuẩn sạch sẽ, giao nhanh trong 2h.",
                ImageUrl = ImgVitCN, CategoryId = cats["trai-cay-tuoi-hang-ngay"], OriginId = origs["NZ"], IsBestSeller = false, IsGift = false,
                Variants = new List<ProductVariant> { new() { WeightOrSize = "Set Gia Đình 5 Người", OriginalPrice = 1804000, SalePrice = null, StockQuantity = 30, SKU = "VIT-CN" } }
            },
            new Product
            {
                Name = "Vitamin cho gia đình 5 người ngày Thứ 7 - Cao Cấp Cuối Tuần",
                Slug = "vitamin-gia-dinh-5-nguoi-thu-7",
                ShortDescription = "Cherry Mỹ, Dưa Nhật Musk Melon, Hồng New Zealand và Kiwi Vàng.",
                Description = "Nạp năng lượng và vitamin tươi mỗi cuối tuần.",
                ImageUrl = ImgVitT7, CategoryId = cats["trai-cay-tuoi-hang-ngay"], OriginId = origs["US"], IsBestSeller = false, IsGift = false,
                Variants = new List<ProductVariant> { new() { WeightOrSize = "Set Thứ 7", OriginalPrice = 2736000, SalePrice = null, StockQuantity = 25, SKU = "VIT-T7" } }
            },
            new Product
            {
                Name = "Vitamin cho gia đình 5 người ngày Thứ 6 - Bổ Dưỡng",
                Slug = "vitamin-gia-dinh-5-nguoi-thu-6",
                ShortDescription = "Bổ dưỡng cho cả nhà với Nho Mỹ, Cam Úc, Việt Quất và Táo nhập khẩu.",
                Description = "Combo vitamin tiện lợi cho gia đình hiện đại.",
                ImageUrl = ImgVitT6, CategoryId = cats["trai-cay-tuoi-hang-ngay"], OriginId = origs["AU"], IsBestSeller = false, IsGift = false,
                Variants = new List<ProductVariant> { new() { WeightOrSize = "Set Thứ 6", OriginalPrice = 2135000, SalePrice = null, StockQuantity = 25, SKU = "VIT-T6" } }
            },
            new Product
            {
                Name = "Vitamin cho gia đình 5 người ngày Thứ 5 - Tươi Mát",
                Slug = "vitamin-gia-dinh-5-nguoi-thu-5",
                ShortDescription = "Tươi mát mỗi ngày với Cherry, Lê Hàn Quốc, Dưa lưới và Kiwi.",
                Description = "Tuyển chọn trái cây tươi mới mỗi sáng.",
                ImageUrl = ImgVitT5, CategoryId = cats["trai-cay-tuoi-hang-ngay"], OriginId = origs["KR"], IsBestSeller = false, IsGift = false,
                Variants = new List<ProductVariant> { new() { WeightOrSize = "Set Thứ 5", OriginalPrice = 2069000, SalePrice = null, StockQuantity = 25, SKU = "VIT-T5" } }
            },
            new Product
            {
                Name = "Vitamin cho gia đình 5 người ngày Thứ 4 - Trái Ngọt Sức Khỏe",
                Slug = "vitamin-gia-dinh-5-nguoi-thu-4",
                ShortDescription = "Trái ngọt cho sức khỏe với Táo, Cherry, Nho và nước ép trái cây tươi.",
                Description = "Bổ sung chất xơ và vitamin C tự nhiên.",
                ImageUrl = ImgVitT4, CategoryId = cats["trai-cay-tuoi-hang-ngay"], OriginId = origs["US"], IsBestSeller = false, IsGift = false,
                Variants = new List<ProductVariant> { new() { WeightOrSize = "Set Thứ 4", OriginalPrice = 1609000, SalePrice = null, StockQuantity = 30, SKU = "VIT-T4" } }
            },
            new Product
            {
                Name = "Vitamin cho gia đình 5 người ngày Thứ 6 Thanh Nhẹ",
                Slug = "vitamin-gia-dinh-thu-6-thanh-nhe",
                ShortDescription = "Lê Hosui, Nho Mỹ và Dưa Hồng Kim thanh mát nhẹ nhàng.",
                Description = "Lựa chọn lý tưởng cho chế độ ăn uống lành mạnh.",
                ImageUrl = ImgVitT6Light, CategoryId = cats["trai-cay-tuoi-hang-ngay"], OriginId = origs["JP"], IsBestSeller = false, IsGift = false,
                Variants = new List<ProductVariant> { new() { WeightOrSize = "Set Thanh Nhẹ", OriginalPrice = 1744000, SalePrice = null, StockQuantity = 25, SKU = "VIT-T3" } }
            },
            new Product
            {
                Name = "Vitamin cho gia đình 5 người ngày Thứ 2 - Năng Lượng Tuần Mới",
                Slug = "vitamin-gia-dinh-5-nguoi-thu-2",
                ShortDescription = "Khởi đầu tuần mới tràn đầy năng lượng với Nho Xanh, Cam Úc và Táo.",
                Description = "Giao sáng sớm để cả nhà thưởng thức cả tuần.",
                ImageUrl = ImgVitT2, CategoryId = cats["trai-cay-tuoi-hang-ngay"], OriginId = origs["AU"], IsBestSeller = false, IsGift = false,
                Variants = new List<ProductVariant> { new() { WeightOrSize = "Set Thứ 2", OriginalPrice = 1776000, SalePrice = null, StockQuantity = 25, SKU = "VIT-T2" } }
            },
            new Product
            {
                Name = "Nho Shine Muscat Hàn Quốc Hộp 450g Tươi Hàng Ngày",
                Slug = "nho-shine-muscat-hop-450g",
                ShortDescription = "Hộp tiện lợi 450g thích hợp thưởng thức hàng ngày cho cả gia đình.",
                Description = "Đóng hộp sạch sẽ, giao nhanh trong 2h.",
                ImageUrl = ImgNho450, CategoryId = cats["trai-cay-tuoi-hang-ngay"], OriginId = origs["KR"], IsBestSeller = false, IsGift = false,
                Variants = new List<ProductVariant> { new() { WeightOrSize = "Hộp 450g", OriginalPrice = 399000, SalePrice = 349000, StockQuantity = 45, SKU = "DL-SM-450" } }
            },
            // Bổ sung sản phẩm Cherry, Táo, Kiwi, Đồ uống (kèm 2 mẫu Hết hàng để test badge Hết hàng)
            new Product
            {
                Name = "Cherry Đỏ New Zealand Size 30-32mm VIP",
                Slug = "cherry-do-new-zealand-vip",
                ShortDescription = "Cherry đỏ New Zealand nhập khẩu đường hàng không trong 48h, giòn ngọt đậm.",
                Description = "Thu hái bằng tay tại vườn New Zealand, độ ngọt 19+ Brix.",
                ImageUrl = ImgHopQuaCherryMy, CategoryId = cats["cherry-nhap-khau"], OriginId = origs["NZ"], IsBestSeller = false, IsGift = false,
                Variants = new List<ProductVariant> { new() { WeightOrSize = "Hộp 500g", OriginalPrice = 699000, SalePrice = 599000, StockQuantity = 25, SKU = "CH-NZ-500" } }
            },
            new Product
            {
                Name = "Cherry Đỏ Úc Size 26-28mm - Australian Cherry",
                Slug = "cherry-do-uc-size-26-28",
                ShortDescription = "Cherry Úc quả to giòn mọng, nhập khẩu chính ngạch đường bay.",
                Description = "Sản phẩm theo mùa vụ Úc, hiện đang tạm hết hàng tại kho.",
                ImageUrl = ImgHopQuaTrungThu, CategoryId = cats["cherry-nhap-khau"], OriginId = origs["AU"], IsBestSeller = false, IsGift = false,
                Variants = new List<ProductVariant> { new() { WeightOrSize = "Hộp 1kg", OriginalPrice = 599000, SalePrice = 479000, StockQuantity = 0, SKU = "CH-AU-1KG" } }
            },
            new Product
            {
                Name = "Hộp Nho Xanh Mỹ Tiện Lợi - 350gram",
                Slug = "hop-nho-xanh-my-tien-loi-350g",
                ShortDescription = "Nho xanh không hạt Mỹ đóng hộp tiện lợi 350g, giòn ngọt tự nhiên.",
                Description = "Tạm hết hàng đợt này, vui lòng chọn quy cách khác hoặc liên hệ hotline.",
                ImageUrl = ImgNho450, CategoryId = cats["nho-nhap-khau"], OriginId = origs["US"], IsBestSeller = false, IsGift = false,
                Variants = new List<ProductVariant> { new() { WeightOrSize = "Hộp 350g", OriginalPrice = 169000, SalePrice = 140000, StockQuantity = 0, SKU = "GR-US-350" } }
            },
            new Product
            {
                Name = "Táo Envy Mỹ Size Lớn Nhập Khẩu",
                Slug = "tao-envy-my-nhap-khau",
                ShortDescription = "Táo Envy Mỹ vỏ đỏ sọc vàng, thịt trắng kem giòn rụm, thơm nồng.",
                Description = "Nhập khẩu trực tiếp từ Washington, Mỹ, bảo quản lạnh tiêu chuẩn.",
                ImageUrl = ImgTaoToki, CategoryId = cats["tao-le-nhap-khau"], OriginId = origs["US"], IsBestSeller = false, IsGift = false,
                Variants = new List<ProductVariant> { new() { WeightOrSize = "Túi 1kg (4 quả)", OriginalPrice = 289000, SalePrice = 255000, StockQuantity = 40, SKU = "AP-US-1KG" } }
            },
            new Product
            {
                Name = "Kiwi Vàng Zespri New Zealand & Việt Quất",
                Slug = "kiwi-vang-zespri-new-zealand",
                ShortDescription = "Kiwi vàng Zespri SunGold giàu vitamin C, vị ngọt thanh nhiệt đới.",
                Description = "Thích hợp ăn trực tiếp hoặc làm salad trái cây tươi mỗi ngày.",
                ImageUrl = ImgVitT5, CategoryId = cats["viet-quat-dau-tay"], OriginId = origs["NZ"], IsBestSeller = false, IsGift = false,
                Variants = new List<ProductVariant> { new() { WeightOrSize = "Hộp 4 Quả", OriginalPrice = 219000, SalePrice = 189000, StockQuantity = 35, SKU = "KW-NZ-4" } }
            },
            new Product
            {
                Name = "Nước Ép Trái Cây Tươi Nguyên Chất Klever",
                Slug = "nuoc-ep-trai-cay-tuoi-klever",
                ShortDescription = "Đồ uống nước ép trái cây tươi nguyên chất 100% không đường tinh luyện.",
                Description = "Ép lạnh giữ trọn vitamin từ cam, táo, dứa và ổi tươi.",
                ImageUrl = ImgVitT4, CategoryId = cats["trai-cay-tuoi-hang-ngay"], OriginId = origs["VN"], IsBestSeller = false, IsGift = false,
                Variants = new List<ProductVariant> { new() { WeightOrSize = "Chai 250ml", OriginalPrice = 89000, SalePrice = 69000, StockQuantity = 50, SKU = "DR-KL-250" } }
            }
            ,
            new Product
            {
                Name = "Set Trái Cây Cắt Sẵn 07 Loại Quả (Pre-order)",
                Slug = "set-trai-cay-cat-san-07",
                ShortDescription = "Trái cây cắt sẵn tiện lợi 7 loại quả nhập khẩu: Nho, Cherry, Kiwi, Táo, Việt Quất.",
                Description = "Sơ chế sạch sẽ bằng nước tinh khiết, đóng hộp kèm nĩa tiện dụng.",
                ImageUrl = ImgVitT5, CategoryId = cats["trai-cay-tuoi-hang-ngay"], OriginId = origs["VN"], IsBestSeller = false, IsGift = false,
                Variants = new List<ProductVariant> { new() { WeightOrSize = "Khay 7 Loại Quả", OriginalPrice = 699000, SalePrice = null, StockQuantity = 25, SKU = "CS-07" } }
            },
            new Product
            {
                Name = "Set Trái Cây Cắt Sẵn 05 Loại Quả (Pre-order)",
                Slug = "set-trai-cay-cat-san-05",
                ShortDescription = "Hộp trái cây cắt sẵn 5 loại quả tươi ngon tiện lợi cho văn phòng & dã ngoại.",
                Description = "Đóng gói chuẩn vệ sinh an toàn thực phẩm, giao lạnh trong 2h.",
                ImageUrl = ImgVitT6Light, CategoryId = cats["trai-cay-tuoi-hang-ngay"], OriginId = origs["VN"], IsBestSeller = false, IsGift = false,
                Variants = new List<ProductVariant> { new() { WeightOrSize = "Hộp 5 Loại Quả", OriginalPrice = 349000, SalePrice = null, StockQuantity = 30, SKU = "CS-05" } }
            },
            new Product
            {
                Name = "Trái Cây Tiện Lợi - Táo Dazzle New Zealand",
                Slug = "trai-cay-tien-loi-tao-dazzle-nz",
                ShortDescription = "Táo Dazzle New Zealand quả vừa tiện lợi ăn ngay, giòn ngọt đậm đà.",
                Description = "Nhập khẩu chính ngạch từ New Zealand, bảo quản lạnh tiêu chuẩn.",
                ImageUrl = ImgTaoToki, CategoryId = cats["tao-le-nhap-khau"], OriginId = origs["NZ"], IsBestSeller = false, IsGift = false,
                Variants = new List<ProductVariant> { new() { WeightOrSize = "1 Quả Tiện Lợi", OriginalPrice = 33000, SalePrice = null, StockQuantity = 60, SKU = "AP-DZ-1" } }
            },
            new Product
            {
                Name = "Táo Xanh Ngọt Green Dragon Mỹ - U.S. Apples",
                Slug = "tao-xanh-ngot-green-dragon-my",
                ShortDescription = "Táo xanh Green Dragon Mỹ hương thơm nổi bật, vị ngọt ngang táo đỏ rất dễ chịu.",
                Description = "Nhập khẩu trực tiếp từ Oregon Mỹ, độ giòn cao, ít axit.",
                ImageUrl = ImgTaoToki, CategoryId = cats["tao-le-nhap-khau"], OriginId = origs["US"], IsBestSeller = false, IsGift = false,
                Variants = new List<ProductVariant> { new() { WeightOrSize = "Túi 1kg", OriginalPrice = 479000, SalePrice = null, StockQuantity = 30, SKU = "AP-GD-US" } }
            },
            new Product
            {
                Name = "Táo Xanh New Zealand Granny Smith",
                Slug = "tao-xanh-nz-granny-smith",
                ShortDescription = "Táo xanh Granny Smith New Zealand chua thanh ngọt nhẹ, giàu vitamin C.",
                Description = "Thích hợp ăn trực tiếp, ép nước hoặc làm salad thanh mát.",
                ImageUrl = ImgTaoToki, CategoryId = cats["tao-le-nhap-khau"], OriginId = origs["NZ"], IsBestSeller = false, IsGift = false,
                Variants = new List<ProductVariant> { new() { WeightOrSize = "Túi 500g", OriginalPrice = 119000, SalePrice = null, StockQuantity = 45, SKU = "AP-GS-NZ" } }
            },
            new Product
            {
                Name = "Táo Dazzle New Zealand",
                Slug = "tao-dazzle-new-zealand",
                ShortDescription = "Táo Dazzle New Zealand vỏ đỏ rực, giòn ngọt đanh quả, thơm đặc trưng.",
                Description = "Giống táo cao cấp được ưa chuộng hàng đầu tại New Zealand.",
                ImageUrl = ImgTaoToki, CategoryId = cats["tao-le-nhap-khau"], OriginId = origs["NZ"], IsBestSeller = false, IsGift = false,
                Variants = new List<ProductVariant> { new() { WeightOrSize = "Túi 1kg", OriginalPrice = 191000, SalePrice = 179000, StockQuantity = 40, SKU = "AP-DZ-1KG" } }
            },
            new Product
            {
                Name = "Táo Dazzle New Zealand Size Nhỏ",
                Slug = "tao-dazzle-new-zealand-size-nho",
                ShortDescription = "Táo Dazzle New Zealand size nhỏ vừa ăn cho bé và gia đình.",
                Description = "Đóng hộp gọn đẹp, giữ nguyên độ giòn ngọt tự nhiên.",
                ImageUrl = ImgTaoToki, CategoryId = cats["tao-le-nhap-khau"], OriginId = origs["NZ"], IsBestSeller = false, IsGift = false,
                Variants = new List<ProductVariant> { new() { WeightOrSize = "Túi 500g", OriginalPrice = 131340, SalePrice = 98340, StockQuantity = 35, SKU = "AP-DZ-SM" } }
            },
            new Product
            {
                Name = "Táo Rockit New Zealand - Táo Ống Tiện Lợi",
                Slug = "tao-rockit-new-zealand",
                ShortDescription = "Táo Rockit New Zealand đóng ống 4 quả tiện lợi, giòn đanh ngọt đậm đà.",
                Description = "Sản phẩm tiện lợi mang theo đi làm, đi học, dã ngoại.",
                ImageUrl = ImgTaoToki, CategoryId = cats["tao-le-nhap-khau"], OriginId = origs["NZ"], IsBestSeller = false, IsGift = false,
                Variants = new List<ProductVariant> { new() { WeightOrSize = "Ống 4 Quả", OriginalPrice = 179000, SalePrice = null, StockQuantity = 50, SKU = "AP-RK-NZ" } }
            },
            new Product
            {
                Name = "Set Trái Cây Tiện Lợi Cho Gia Đình Bạn Ngày Thứ 2",
                Slug = "set-trai-cay-tien-loi-thu-2",
                ShortDescription = "Set trái cây tươi gọn nhẹ cho gia đình 3 người ngày đầu tuần.",
                Description = "Gồm Táo, Cam, Lê và Cherry tươi tuyển chọn mỗi sáng.",
                ImageUrl = ImgVitT2, CategoryId = cats["trai-cay-tuoi-hang-ngay"], OriginId = origs["AU"], IsBestSeller = false, IsGift = false,
                Variants = new List<ProductVariant> { new() { WeightOrSize = "Set 3 Người - Thứ 2", OriginalPrice = 539000, SalePrice = null, StockQuantity = 30, SKU = "V3-T2" } }
            },
            new Product
            {
                Name = "Set Trái Cây Tiện Lợi Cho Gia Đình Bạn Ngày Thứ 3",
                Slug = "set-trai-cay-tien-loi-thu-3",
                ShortDescription = "Set trái cây tươi cho gia đình 3 người ngày Thứ 3 giàu vitamin.",
                Description = "Kết hợp Táo xanh, Cam vàng, Kiwi và Cherry nhập khẩu.",
                ImageUrl = ImgVitT4, CategoryId = cats["trai-cay-tuoi-hang-ngay"], OriginId = origs["NZ"], IsBestSeller = false, IsGift = false,
                Variants = new List<ProductVariant> { new() { WeightOrSize = "Set 3 Người - Thứ 3", OriginalPrice = 599000, SalePrice = null, StockQuantity = 25, SKU = "V3-T3" } }
            },
            new Product
            {
                Name = "Set Trái Cây Tiện Lợi Cho Gia Đình Bạn Ngày Thứ 4",
                Slug = "set-trai-cay-tien-loi-thu-4",
                ShortDescription = "Set trái cây tươi cho gia đình 3 người ngày Thứ 4 thanh mát.",
                Description = "Táo đỏ, Lê Hàn Quốc và Kiwi vàng giàu chất xơ.",
                ImageUrl = ImgVitT5, CategoryId = cats["trai-cay-tuoi-hang-ngay"], OriginId = origs["KR"], IsBestSeller = false, IsGift = false,
                Variants = new List<ProductVariant> { new() { WeightOrSize = "Set 3 Người - Thứ 4", OriginalPrice = 333000, SalePrice = null, StockQuantity = 35, SKU = "V3-T4" } }
            },
            new Product
            {
                Name = "Set Trái Cây Tiện Lợi Cho Gia Đình Bạn Ngày Thứ 5",
                Slug = "set-trai-cay-tien-loi-thu-5",
                ShortDescription = "Set trái cây tươi cho gia đình 3 người ngày Thứ 5 bổ sung vi chất.",
                Description = "Việt quất, Táo nhập khẩu và Kiwi vàng tươi ngon.",
                ImageUrl = ImgVitT6, CategoryId = cats["trai-cay-tuoi-hang-ngay"], OriginId = origs["US"], IsBestSeller = false, IsGift = false,
                Variants = new List<ProductVariant> { new() { WeightOrSize = "Set 3 Người - Thứ 5", OriginalPrice = 476000, SalePrice = null, StockQuantity = 30, SKU = "V3-T5" } }
            },
            new Product
            {
                Name = "Set Trái Cây Tiện Lợi Cho Gia Đình Bạn Ngày Thứ 6",
                Slug = "set-trai-cay-tien-loi-thu-6",
                ShortDescription = "Set trái cây tươi cho gia đình 3 người ngày Thứ 6 năng lượng.",
                Description = "Cherry, Táo, Lê Hàn Quốc và Kiwi vàng.",
                ImageUrl = ImgVitT6Light, CategoryId = cats["trai-cay-tuoi-hang-ngay"], OriginId = origs["NZ"], IsBestSeller = false, IsGift = false,
                Variants = new List<ProductVariant> { new() { WeightOrSize = "Set 3 Người - Thứ 6", OriginalPrice = 484000, SalePrice = null, StockQuantity = 25, SKU = "V3-T6" } }
            },
            new Product
            {
                Name = "Set Trái Cây Tiện Lợi Cho Gia Đình Bạn Ngày Thứ 7",
                Slug = "set-trai-cay-tien-loi-thu-7",
                ShortDescription = "Set trái cây tươi cuối tuần cho gia đình 3 người với ưu đãi hấp dẫn.",
                Description = "Nho xanh không hạt, Cam vàng và Kiwi vàng.",
                ImageUrl = ImgVitT7, CategoryId = cats["trai-cay-tuoi-hang-ngay"], OriginId = origs["AU"], IsBestSeller = false, IsGift = false,
                Variants = new List<ProductVariant> { new() { WeightOrSize = "Set 3 Người - Thứ 7", OriginalPrice = 1699000, SalePrice = 439000, StockQuantity = 20, SKU = "V3-T7" } }
            },
            new Product
            {
                Name = "Set Trái Cây Tiện Lợi Cho Gia Đình Ngày Chủ Nhật",
                Slug = "set-trai-cay-tien-loi-chu-nhat",
                ShortDescription = "Set trái cây tươi ngày Chủ nhật cho gia đình 3 người.",
                Description = "Cherry đỏ, Cam vàng và Kiwi vàng tươi mát.",
                ImageUrl = ImgVitCN, CategoryId = cats["trai-cay-tuoi-hang-ngay"], OriginId = origs["NZ"], IsBestSeller = false, IsGift = false,
                Variants = new List<ProductVariant> { new() { WeightOrSize = "Set 3 Người - CN", OriginalPrice = 409000, SalePrice = null, StockQuantity = 30, SKU = "V3-CN" } }
            },
            new Product
            {
                Name = "Vitamin cho gia đình 3 người ngày Chủ nhật - Sum Vầy",
                Slug = "vitamin-gia-dinh-3-nguoi-chu-nhat",
                ShortDescription = "Combo trái cây cao cấp cho gia đình 3 người ngày Chủ nhật.",
                Description = "Dưa lưới Nhật, Nho xanh Hàn Quốc và Cam vàng tươi.",
                ImageUrl = ImgVitCN, CategoryId = cats["trai-cay-tuoi-hang-ngay"], OriginId = origs["JP"], IsBestSeller = false, IsGift = false,
                Variants = new List<ProductVariant> { new() { WeightOrSize = "Set Vitamin 3 Người", OriginalPrice = 1687000, SalePrice = null, StockQuantity = 20, SKU = "V3-VIT" } }
            },
            new Product
            {
                Name = "Chủ Nhật Tĩnh Tâm – Combo Trái Cây Thanh Mát (4-5 Người)",
                Slug = "chu-nhat-tinh-tam-combo-4-5-nguoi",
                ShortDescription = "Combo trái cây cao cấp cho gia đình 4-5 người gồm Nho Shine Muscat, Dưa lưới Nhật và Cam Cara.",
                Description = "Tuyển chọn trái cây tươi thanh mát, bổ sung dinh dưỡng cho cả gia đình.",
                ImageUrl = ImgVitCN, CategoryId = cats["trai-cay-tuoi-hang-ngay"], OriginId = origs["JP"], IsBestSeller = false, IsGift = false,
                Variants = new List<ProductVariant> { new() { WeightOrSize = "Combo 4-5 Người", OriginalPrice = 2699000, SalePrice = 2389000, StockQuantity = 20, SKU = "VIT-45-CN" } }
            },
            new Product
            {
                Name = "Thẻ Gift Card 5.000.000đ",
                Slug = "the-gift-card-5000000",
                ShortDescription = "Thẻ quà tặng điện tử & thẻ cứng cao cấp Klever Fruit mệnh giá 5.000.000đ.",
                Description = "Áp dụng thanh toán trực tiếp tại toàn bộ hệ thống cửa hàng Klever Fruit trên toàn quốc.",
                ImageUrl = ImgHopQuaTetRoyal, CategoryId = cats["hop-qua-doanh-nghiep"], OriginId = origs["VN"], IsBestSeller = false, IsGift = true,
                Variants = new List<ProductVariant> { new() { WeightOrSize = "Mệnh giá 5.000.000đ", OriginalPrice = 5000000, SalePrice = null, StockQuantity = 50, SKU = "GC-5000K" } }
            },
            new Product
            {
                Name = "Thẻ Gift Card 2.000.000đ",
                Slug = "the-gift-card-2000000",
                ShortDescription = "Thẻ quà tặng cao cấp Klever Fruit mệnh giá 2.000.000đ kèm túi hộp sang trọng.",
                Description = "Món quà tinh tế dành tặng đối tác, khách hàng VIP và người thân.",
                ImageUrl = ImgHopQuaHong, CategoryId = cats["hop-qua-doanh-nghiep"], OriginId = origs["VN"], IsBestSeller = false, IsGift = true,
                Variants = new List<ProductVariant> { new() { WeightOrSize = "Mệnh giá 2.000.000đ", OriginalPrice = 2000000, SalePrice = null, StockQuantity = 50, SKU = "GC-2000K" } }
            },
            new Product
            {
                Name = "Thẻ Gift Card 1.000.000đ",
                Slug = "the-gift-card-1000000",
                ShortDescription = "Thẻ quà tặng Klever Fruit mệnh giá 1.000.000đ, tiện lợi khi biếu tặng.",
                Description = "Sử dụng mua sắm mọi loại trái cây nhập khẩu và giỏ quà tại Klever Fruit.",
                ImageUrl = ImgHopQuaTrungThu, CategoryId = cats["hop-qua-doanh-nghiep"], OriginId = origs["VN"], IsBestSeller = false, IsGift = true,
                Variants = new List<ProductVariant> { new() { WeightOrSize = "Mệnh giá 1.000.000đ", OriginalPrice = 1000000, SalePrice = null, StockQuantity = 50, SKU = "GC-1000K" } }
            },
            new Product
            {
                Name = "Thẻ Gift Card 500.000đ",
                Slug = "the-gift-card-500000",
                ShortDescription = "Thẻ quà tặng Klever Fruit mệnh giá 500.000đ kèm thiệp cảm ơn.",
                Description = "Quà tặng nhỏ gọn, lịch sự cho đồng nghiệp, bạn bè và người thân.",
                ImageUrl = ImgHopGoNho, CategoryId = cats["hop-qua-doanh-nghiep"], OriginId = origs["VN"], IsBestSeller = false, IsGift = true,
                Variants = new List<ProductVariant> { new() { WeightOrSize = "Mệnh giá 500.000đ", OriginalPrice = 500000, SalePrice = null, StockQuantity = 50, SKU = "GC-500K" } }
            }
        };

        var toAdd = catalog.Where(p => !existingSlugs.Contains(p.Slug)).ToList();
        if (toAdd.Any())
        {
            context.Products.AddRange(toAdd);
            await context.SaveChangesAsync();
        }

        // Seed 8 bài viết (4 Tin tức nổi bật + 4 Câu chuyện Klever Fruit)
        var existingPostSlugs = (await context.Posts.Select(p => p.Slug).ToListAsync()).ToHashSet();
        var posts = new List<Post>
        {
            new() { Title = "CẢNH BÁO ĐẠO NHÁI THƯƠNG HIỆU KLEVER FRUIT", Slug = "canh-bao-dao-nhai-thuong-hieu", Summary = "Trong suốt 17 năm đồng hành cùng người tiêu dùng Việt Nam, Klever Fruit luôn nỗ lực mang đến trái cây nhập khẩu chính ngạch...", Content = "Klever Fruit khuyến cáo khách hàng chỉ đặt mua tại website chính thức và hệ thống cửa hàng niêm yết.", ImageUrl = "https://cdn.hstatic.net/themes/200000528965/1001501460/14/collection_banner.jpg?v=329", PublishedAt = DateTime.Now.AddDays(-1) },
            new() { Title = "Cách Chọn Giỏ Trái Cây Tặng Đối Tác Sang Trọng Và Tinh Tế", Slug = "cach-chon-gio-trai-cay-tang-doi-tac", Summary = "Trong môi trường doanh nghiệp, việc lựa chọn quà tặng đối tác không chỉ là hình thức ngoại giao mà còn là cách thể hiện...", Content = "Ưu tiên các loại quả nhập khẩu đúng mùa như Cherry Úc, Nho Shine Muscat Hàn Quốc hoặc Táo Toki Nhật Bản.", ImageUrl = ImgGioQuaChucMung, PublishedAt = DateTime.Now.AddDays(-2) },
            new() { Title = "Nên ăn bao nhiêu quả cherry mỗi ngày? Lượng ăn chuẩn tốt cho sức khỏe", Slug = "nen-an-bao-nhieu-qua-cherry-moi-ngay", Summary = "Cherry là một trong những loại trái cây nhập khẩu được yêu thích nhờ hương vị ngọt thanh, giòn mọng và giàu giá trị dinh...", Content = "Khẩu phần khuyến nghị cho người trưởng thành là khoảng 15–20 quả cherry tươi (100–150g) mỗi ngày.", ImageUrl = ImgHopQuaCherryMy, PublishedAt = DateTime.Now.AddDays(-3) },
            new() { Title = "Quà Tặng Doanh Nghiệp Tết 2027 - Bộ Sưu Tập Vàng Son", Slug = "qua-tang-doanh-nghiep-tet-2027", Summary = "Bộ sưu tập Quà Tặng Trái Cây Vàng Son dành riêng cho doanh nghiệp với chiết khấu hấp dẫn và miễn phí in logo...", Content = "Hơn 20 mẫu thiết kế hộp quà Tết độc quyền, hỗ trợ xuất hóa đơn VAT, giao đa điểm Hà Nội & TP.HCM.", ImageUrl = "https://cdn.hstatic.net/themes/200000528965/1001501460/14/slide_2_img_2048x2048.jpg?v=329", PublishedAt = DateTime.Now.AddDays(-4) },
            new() { Title = "Klever Fruit Đồng Hành Cùng Kỷ Niệm Quốc Khánh Hoa Kỳ", Slug = "klever-fruit-dong-hanh-quoc-khanh-hoa-ky", Summary = "Hành trình kết nối nông sản sạch Hoa Kỳ trực tiếp đến bàn ăn gia đình Việt Nam...", Content = "Klever Fruit vinh dự là đối tác nhập khẩu trái cây cao cấp hàng đầu từ các bang Washington và California.", ImageUrl = ImgHopQuaCherryVang, PublishedAt = DateTime.Now.AddDays(-10) },
            new() { Title = "Từ Aomori Đến Klever Fruit: Hành Trình Của Niềm Tin Qua Nhiều Mùa Vụ", Slug = "tu-aomori-den-klever-fruit", Summary = "Klever Fruit đón tiếp đoàn nông nghiệp Aomori Nhật Bản và giới thiệu mùa Táo Toki chính vụ...", Content = "Mỗi trái táo Aomori đều trải qua quy trình kiểm định độ ngọt và bảo quản lạnh nghiêm ngặt.", ImageUrl = ImgTaoToki, PublishedAt = DateTime.Now.AddDays(-14) },
            new() { Title = "Câu Chuyện Hành Trình Đưa Nho Mẫu Đơn Hàn Quốc Về Việt Nam", Slug = "hanh-trinh-nho-mau-don-han-quoc", Summary = "Vận chuyển đường hàng không giữ nguyên lớp phấn trắng tự nhiên và độ giòn ngọt đặc trưng...", Content = "Klever Fruit trực tiếp tuyển chọn tại các nhà vườn đạt chuẩn xuất khẩu tại Hàn Quốc.", ImageUrl = ImgNhoVip, PublishedAt = DateTime.Now.AddDays(-18) },
            new() { Title = "Cam Kết Bao Bì Cao Cấp & Giao Hàng Siêu Tốc 2H Toàn Hệ Thống", Slug = "cam-ket-bao-bi-giao-hang-2h", Summary = "Quy chuẩn đóng gói bảo quản lạnh, thiệp chúc mừng thiết kế riêng và đổi trả không lý do trong 48h...", Content = "Mỗi đơn hàng đều được kiểm tra chất lượng 3 bước trước khi giao đến tay khách hàng.", ImageUrl = ImgPolicyPack, PublishedAt = DateTime.Now.AddDays(-22) }
        };

        var newPosts = posts.Where(p => !existingPostSlugs.Contains(p.Slug)).ToList();
        if (newPosts.Any())
        {
            context.Posts.AddRange(newPosts);
            await context.SaveChangesAsync();
        }

        // Đồng bộ ảnh sự kiện/câu chuyện thật, không trùng lặp cho các bài viết trong DB hiện có
        var storyImageMap = new Dictionary<string, string>
        {
            ["klever-fruit-dong-hanh-quoc-khanh-hoa-ky"] = "https://cdn.hstatic.net/files/200000528965/article/quoc-khanh-hoa-ky-lan-thu-250-hanh-trinh-250-nam-cua-tu-do-thinh-vuong_91d9cddfa93f49c18a50d98bf5b13df3_large.jpg",
            ["tu-aomori-den-klever-fruit"] = "https://cdn.hstatic.net/files/200000528965/article/742573221_1542394651259411_843480385100243154_n_72f48389a3f045be99a8bbe8e6fb9bcf_large.jpg",
            ["hanh-trinh-nho-mau-don-han-quoc"] = "https://cdn.hstatic.net/files/200000528965/article/danh-dieu-dep-nhat-cho-nhung-nguoi-phu-nu-ta-yeu-thuong-ngay-20-10_dfb02e38042e405ab2b2e5b7156fbac6_large.jpg",
            ["cam-ket-bao-bi-giao-hang-2h"] = "https://product.hstatic.net/200000528965/product/hop-qua-tet-nho-royal-vine-han-quoc_d4204dc539db4b539b9fe72b16184cab_master.jpg",
            ["bao-quan-nho-shine-muscat"] = "https://cdn.hstatic.net/products/200000528965/nho-golden-shine-muscat-doc-quyen-tai-klever-fruit_2b9433c3cb094a0292914f45b66c2996_master.jpg"
        };

        var dbPosts = await context.Posts.ToListAsync();
        bool changed = false;
        foreach (var dp in dbPosts)
        {
            if (storyImageMap.TryGetValue(dp.Slug, out var realImg) && dp.ImageUrl != realImg)
            {
                dp.ImageUrl = realImg;
                changed = true;
            }
        }
        if (changed) await context.SaveChangesAsync();
    
        if (!await context.ProductReviews.AnyAsync())
        {
            var firstProd = await context.Products.OrderBy(p => p.Id).FirstOrDefaultAsync();
            if (firstProd != null)
            {
                context.ProductReviews.AddRange(
                    new ProductReview { ProductId = firstProd.Id, CustomerName = "Lê Thu Hà", Rating = 5, Comment = "Trái cây tươi giòn, đóng gói hộp quà rất sang trọng, giao đúng giờ hẹn!", AdminReply = "Klever Fruit cảm ơn chị Thu Hà đã tin tưởng ủng hộ ạ!", IsApproved = true, CreatedAt = DateTime.Now.AddDays(-2) },
                    new ProductReview { ProductId = firstProd.Id, CustomerName = "Phạm Quang Huy", Rating = 5, Comment = "Chất lượng đúng chuẩn nhập khẩu, đặt tặng đối tác ai cũng khen.", IsApproved = true, CreatedAt = DateTime.Now.AddDays(-1) }
                );
                await context.SaveChangesAsync();
            }
        }
    
        // BackfillHoverImages: đảm bảo mọi sản phẩm đều có ảnh phụ khi di chuột (hover swap)
        var prodsNeedHover = await context.Products.Where(p => p.HoverImageUrl == null || p.HoverImageUrl == "").OrderBy(p => p.Id).ToListAsync();
        if (prodsNeedHover.Any())
        {
            string[] giftHoverPool = { ImgPolicyPack, ImgHopGoNho, ImgHopQuaTetRoyal, ImgGioQuaVip, ImgHopQuaHong, ImgGioQuaChucMung };
            string[] fruitHoverPool = { ImgNhoGolden, ImgNho450, ImgTaoToki, ImgNhoRoyal, ImgNhoVip, ImgVitCN, ImgVitT7 };
            for (int i = 0; i < prodsNeedHover.Count; i++)
            {
                var pr = prodsNeedHover[i];
                var pool = pr.IsGift ? giftHoverPool : fruitHoverPool;
                var picked = pool[i % pool.Length];
                if (picked == pr.ImageUrl) picked = pool[(i + 1) % pool.Length];
                pr.HoverImageUrl = picked;
            }
            await context.SaveChangesAsync();
        }
}
}
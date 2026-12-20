-- ============================================================================
-- CƠ SỞ DỮ LIỆU ĐỒ ÁN: WEBSITE BÁN HOA QUẢ NHẬP KHẨU KLEVER FRUIT
-- Hệ quản trị: Microsoft SQL Server (.\SQLEXPRESS)
-- Tên Database: KleverFruitDb
-- Khớp 100% với AppDbContext.cs & 14 Models trong KleverFruitMVC (.NET 10)
-- ============================================================================

IF DB_ID(N'KleverFruitDb') IS NULL
    CREATE DATABASE [KleverFruitDb];
GO

USE [KleverFruitDb];
GO

-- 1. Bảng Xuất xứ (Origins)
IF OBJECT_ID(N'dbo.Origins', N'U') IS NULL
CREATE TABLE [dbo].[Origins] (
    [Id]   INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Name] NVARCHAR(80)  NOT NULL,
    [Code] NVARCHAR(10)  NOT NULL DEFAULT ''
);
GO

-- 2. Bảng Danh mục sản phẩm (Categories)
IF OBJECT_ID(N'dbo.Categories', N'U') IS NULL
CREATE TABLE [dbo].[Categories] (
    [Id]           INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Name]         NVARCHAR(120) NOT NULL,
    [Slug]         NVARCHAR(140) NOT NULL,
    [CategoryType] NVARCHAR(30)  NOT NULL DEFAULT 'Product',
    [ParentId]     INT           NULL,
    [DisplayOrder] INT           NOT NULL DEFAULT 0,
    CONSTRAINT [FK_Categories_Parent] FOREIGN KEY ([ParentId]) REFERENCES [dbo].[Categories]([Id])
);
GO

-- 3. Bảng Sản phẩm (Products)
IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
CREATE TABLE [dbo].[Products] (
    [Id]               INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Name]             NVARCHAR(200) NOT NULL,
    [Slug]             NVARCHAR(220) NOT NULL,
    [ShortDescription] NVARCHAR(400) NULL,
    [Description]      NVARCHAR(MAX) NULL,
    [ImageUrl]         NVARCHAR(300) NOT NULL,
    [HoverImageUrl]    NVARCHAR(300) NULL,
    [CategoryId]       INT           NOT NULL,
    [OriginId]         INT           NOT NULL,
    [IsBestSeller]     BIT           NOT NULL DEFAULT 0,
    [IsGift]           BIT           NOT NULL DEFAULT 0,
    [IsActive]         BIT           NOT NULL DEFAULT 1,
    [CreatedAt]        DATETIME2     NOT NULL DEFAULT GETDATE(),
    CONSTRAINT [FK_Products_Categories] FOREIGN KEY ([CategoryId]) REFERENCES [dbo].[Categories]([Id]),
    CONSTRAINT [FK_Products_Origins]    FOREIGN KEY ([OriginId])   REFERENCES [dbo].[Origins]([Id])
);
GO

-- 4. Bảng Biến thể / Quy cách sản phẩm (ProductVariants)
IF OBJECT_ID(N'dbo.ProductVariants', N'U') IS NULL
CREATE TABLE [dbo].[ProductVariants] (
    [Id]            INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [ProductId]     INT            NOT NULL,
    [WeightOrSize]  NVARCHAR(100)  NOT NULL,
    [OriginalPrice] DECIMAL(18, 0) NOT NULL,
    [SalePrice]     DECIMAL(18, 0) NULL,
    [StockQuantity] INT            NOT NULL DEFAULT 50,
    [SKU]           NVARCHAR(50)   NULL,
    CONSTRAINT [FK_ProductVariants_Products] FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products]([Id]) ON DELETE CASCADE
);
GO

-- 5. Bảng Chi nhánh cửa hàng (Stores)
IF OBJECT_ID(N'dbo.Stores', N'U') IS NULL
CREATE TABLE [dbo].[Stores] (
    [Id]       INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Name]     NVARCHAR(150) NOT NULL,
    [City]     NVARCHAR(80)  NOT NULL DEFAULT N'Hà Nội',
    [District] NVARCHAR(80)  NOT NULL,
    [Address]  NVARCHAR(250) NOT NULL,
    [Phone]    NVARCHAR(30)  NOT NULL DEFAULT '1900 63 38 83',
    [IsActive] BIT           NOT NULL DEFAULT 1
);
GO

-- 6. Bảng Mã giảm giá (Vouchers)
IF OBJECT_ID(N'dbo.Vouchers', N'U') IS NULL
CREATE TABLE [dbo].[Vouchers] (
    [Id]                INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Code]              NVARCHAR(40)   NOT NULL,
    [Title]             NVARCHAR(150)  NOT NULL,
    [Description]       NVARCHAR(300)  NULL,
    [DiscountType]      NVARCHAR(20)   NOT NULL DEFAULT 'Fixed',
    [DiscountValue]     DECIMAL(18, 0) NOT NULL,
    [MinOrderAmount]    DECIMAL(18, 0) NOT NULL DEFAULT 0,
    [MaxDiscountAmount] DECIMAL(18, 0) NULL,
    [UsageLimit]        INT            NOT NULL DEFAULT 100,
    [UsedCount]         INT            NOT NULL DEFAULT 0,
    [ExpiryDate]        DATETIME2      NOT NULL,
    [IsActive]          BIT            NOT NULL DEFAULT 1
);
GO

-- 7. Bảng Đơn hàng (Orders)
IF OBJECT_ID(N'dbo.Orders', N'U') IS NULL
CREATE TABLE [dbo].[Orders] (
    [Id]                 INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [OrderCode]          NVARCHAR(30)   NOT NULL,
    [UserId]             NVARCHAR(450)  NULL,
    [CustomerName]       NVARCHAR(120)  NOT NULL,
    [Phone]              NVARCHAR(20)   NOT NULL,
    [Email]              NVARCHAR(120)  NULL,
    [ShippingAddress]    NVARCHAR(300)  NOT NULL,
    [DeliveryMethod]     NVARCHAR(20)   NOT NULL DEFAULT 'Delivery',
    [StoreId]            INT            NULL,
    [PaymentMethod]      NVARCHAR(30)   NOT NULL DEFAULT 'COD',
    [PaymentStatus]      NVARCHAR(20)   NOT NULL DEFAULT 'Unpaid',
    [VnPayTransactionNo] NVARCHAR(60)   NULL,
    [PaidAt]             DATETIME2      NULL,
    [Status]             NVARCHAR(30)   NOT NULL DEFAULT 'Pending',
    [Note]               NVARCHAR(500)  NULL,
    [VoucherCode]        NVARCHAR(40)   NULL,
    [DiscountAmount]     DECIMAL(18, 0) NOT NULL DEFAULT 0,
    [TotalAmount]        DECIMAL(18, 0) NOT NULL,
    [CreatedAt]          DATETIME2      NOT NULL DEFAULT GETDATE(),
    CONSTRAINT [FK_Orders_Stores] FOREIGN KEY ([StoreId]) REFERENCES [dbo].[Stores]([Id]) ON DELETE SET NULL
);
GO

-- 8. Bảng Chi tiết đơn hàng (OrderItems)
IF OBJECT_ID(N'dbo.OrderItems', N'U') IS NULL
CREATE TABLE [dbo].[OrderItems] (
    [Id]               INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [OrderId]          INT            NOT NULL,
    [ProductId]        INT            NOT NULL,
    [ProductVariantId] INT            NOT NULL,
    [ProductName]      NVARCHAR(200)  NOT NULL,
    [VariantName]      NVARCHAR(100)  NOT NULL,
    [UnitPrice]        DECIMAL(18, 0) NOT NULL,
    [Quantity]         INT            NOT NULL,
    CONSTRAINT [FK_OrderItems_Orders] FOREIGN KEY ([OrderId]) REFERENCES [dbo].[Orders]([Id]) ON DELETE CASCADE
);
GO

-- 9. Bảng Nhật ký xuất/nhập kho (InventoryLogs)
IF OBJECT_ID(N'dbo.InventoryLogs', N'U') IS NULL
CREATE TABLE [dbo].[InventoryLogs] (
    [Id]               INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [ProductVariantId] INT           NOT NULL,
    [ProductName]      NVARCHAR(200) NOT NULL,
    [VariantName]      NVARCHAR(120) NOT NULL,
    [ChangeQuantity]   INT           NOT NULL,
    [StockAfter]       INT           NOT NULL,
    [Reason]           NVARCHAR(250) NOT NULL,
    [CreatedBy]        NVARCHAR(120) NOT NULL DEFAULT N'Hệ thống',
    [CreatedAt]        DATETIME2     NOT NULL DEFAULT GETDATE(),
    CONSTRAINT [FK_InventoryLogs_ProductVariants] FOREIGN KEY ([ProductVariantId]) REFERENCES [dbo].[ProductVariants]([Id]) ON DELETE CASCADE
);
GO

-- 10. Bảng Banner & Slider (Banners)
IF OBJECT_ID(N'dbo.Banners', N'U') IS NULL
CREATE TABLE [dbo].[Banners] (
    [Id]           INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Title]        NVARCHAR(180) NOT NULL,
    [ImageUrl]     NVARCHAR(400) NOT NULL,
    [LinkUrl]      NVARCHAR(300) NOT NULL DEFAULT '/Product',
    [DisplayOrder] INT           NOT NULL DEFAULT 1,
    [IsActive]     BIT           NOT NULL DEFAULT 1
);
GO

-- 11. Bảng Tin tức & Câu chuyện thương hiệu (Posts)
IF OBJECT_ID(N'dbo.Posts', N'U') IS NULL
CREATE TABLE [dbo].[Posts] (
    [Id]          INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Title]       NVARCHAR(220) NOT NULL,
    [Slug]        NVARCHAR(240) NOT NULL,
    [Summary]     NVARCHAR(400) NOT NULL DEFAULT '',
    [Content]     NVARCHAR(MAX) NOT NULL DEFAULT '',
    [ImageUrl]    NVARCHAR(300) NOT NULL DEFAULT '',
    [PublishedAt] DATETIME2     NOT NULL DEFAULT GETDATE(),
    [IsFeatured]  BIT           NOT NULL DEFAULT 1
);
GO

-- 12. Bảng Đánh giá sản phẩm (ProductReviews)
IF OBJECT_ID(N'dbo.ProductReviews', N'U') IS NULL
CREATE TABLE [dbo].[ProductReviews] (
    [Id]           INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [ProductId]    INT           NOT NULL,
    [CustomerName] NVARCHAR(120) NOT NULL,
    [Rating]       INT           NOT NULL DEFAULT 5,
    [Comment]      NVARCHAR(800) NOT NULL,
    [AdminReply]   NVARCHAR(800) NULL,
    [IsApproved]   BIT           NOT NULL DEFAULT 1,
    [CreatedAt]    DATETIME2     NOT NULL DEFAULT GETDATE(),
    CONSTRAINT [FK_ProductReviews_Products] FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products]([Id]) ON DELETE CASCADE
);
GO

-- 13. Bảng Hộp thư Chat AI & Góp ý (ChatMessages)
IF OBJECT_ID(N'dbo.ChatMessages', N'U') IS NULL
CREATE TABLE [dbo].[ChatMessages] (
    [Id]              INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [SenderName]      NVARCHAR(120)  NOT NULL DEFAULT N'Khách vãng lai',
    [CustomerMessage] NVARCHAR(1000) NOT NULL,
    [BotReply]        NVARCHAR(2000) NULL,
    [AdminReply]      NVARCHAR(1500) NULL,
    [IsResolved]      BIT            NOT NULL DEFAULT 0,
    [CreatedAt]       DATETIME2      NOT NULL DEFAULT GETDATE(),
    [RepliedAt]       DATETIME2      NULL
);
GO

-- Ghi chú: 7 bảng xác thực & phân quyền (AspNetUsers, AspNetRoles, AspNetUserRoles, ...)
-- cùng toàn bộ dữ liệu mẫu (2 tài khoản Admin/Customer, 21 sản phẩm, chi nhánh, voucher, banner, bài viết)
-- được ASP.NET Core Identity & DbInitializer.cs tự động khởi tạo khi chạy ứng dụng.

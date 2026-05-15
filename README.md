# Lab 03 - ASP.NET Core MVC & Entity Framework Core

## Cấu trúc project

```
Lab03_MVC_EF/
├── Models/
│   └── Product.cs              ← Model với validation
├── Data/
│   └── AppDbContext.cs         ← DbContext + DbSet<Product>
├── Controllers/
│   └── ProductController.cs   ← Index, Create, Edit, Delete
├── Views/
│   ├── Product/
│   │   ├── Index.cshtml        ← Danh sách sản phẩm
│   │   ├── Create.cshtml       ← Form thêm mới
│   │   ├── Edit.cshtml         ← Form chỉnh sửa
│   │   └── Delete.cshtml       ← Xác nhận xóa
│   ├── Shared/
│   │   ├── _Layout.cshtml
│   │   └── _ValidationScriptsPartial.cshtml
│   ├── _ViewImports.cshtml
│   └── _ViewStart.cshtml
├── appsettings.json            ← Connection string SQL Server
├── Program.cs                  ← Cấu hình DI + EF Core
└── Lab03_MVC_EF.csproj
```

## Các bước chạy project

### 1. Cấu hình Connection String
Mở `appsettings.json`, sửa connection string cho đúng với SQL Server của bạn:
```json
"your_connection_string": "Server=localhost;Database=ProductDB;User Id=sa;Password=YourPassword;"
```

### 2. Cài package (nếu chưa có)
```bash
dotnet restore
```

### 3. Tạo Migration và cập nhật Database
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 4. Chạy project
```bash
dotnet run
```

Truy cập: `https://localhost:xxxx/Product`

---

## Chức năng đã làm

| Chức năng | Route | Mô tả |
|-----------|-------|--------|
| Hiển thị danh sách | GET /Product | Xem tất cả sản phẩm |
| Thêm mới (Form) | GET /Product/Create | Hiển thị form nhập |
| Thêm mới (Lưu) | POST /Product/Create | Lưu vào DB |
| Chỉnh sửa (Form) | GET /Product/Edit/{id} | Hiển thị form sửa |
| Chỉnh sửa (Lưu) | POST /Product/Edit/{id} | Cập nhật DB |
| Xóa (Xác nhận) | GET /Product/Delete/{id} | Trang xác nhận |
| Xóa (Thực hiện) | POST /Product/Delete/{id} | Xóa khỏi DB |

## Yêu cầu mở rộng đã thực hiện
- ✅ Validation dữ liệu (Name bắt buộc, Price > 0)
- ✅ Format giá VNĐ (`N0` format)
- ✅ Thêm chức năng Edit, Delete đầy đủ

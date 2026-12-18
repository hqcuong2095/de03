# Đề 04 - ASP.NET Core MVC (de03)

Ứng dụng web quản lý danh mục & sản phẩm (danhmuc, sanpham) xây dựng bằng ASP.NET Core 9.0 MVC + Entity Framework Core + PostgreSQL.

- Repository: https://github.com/hqcuong2095/de03

## Cách chạy Local

1. Chạy trực tiếp bằng .NET CLI (tự động dùng In-Memory DB nếu chưa cấu hình PostgreSQL):

    dotnet restore
    dotnet run

2. Hoặc chạy đầy đủ ứng dụng + PostgreSQL bằng Docker Compose:

    docker compose up -d --build

   Truy cập: http://localhost:8080

## Cách Deploy (CI/CD)

1. Tạo Web Service trên Render.com chọn Language: Docker kết nối repo hqcuong2095/de03.
2. Copy Deploy Hook URL từ Render Settings -> thêm vào GitHub Secret RENDER_DEPLOY_HOOK_URL.
3. Khi push lên main hoặc merge Pull Request vào main, GitHub Actions tự động dotnet build và gọi Deploy Hook để deploy lên Render.
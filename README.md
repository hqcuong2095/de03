# Đề 04 - ShoppingWeb (ASP.NET Core 9 MVC)

Ứng dụng web quản lý danh mục & sản phẩm (`danhmuc`, `sanpham`) xây dựng bằng ASP.NET Core 9.0 MVC + Entity Framework Core + PostgreSQL.

- GitHub Repo: https://github.com/hqcuong2095/de03
- Live Demo (Render): https://de03-shoppingweb.onrender.com
- Docker Hub: https://hub.docker.com/r/huynhcuong05/de03-shoppingweb

---

## Câu 1: Chạy Local & Deploy CI/CD

### 1. Cách chạy Local bằng .NET CLI

    git clone https://github.com/hqcuong2095/de03.git
    # Tải mã nguồn từ repository de03 trên GitHub về máy

    cd de03
    # Di chuyển vào thư mục gốc của dự án

    dotnet restore
    # Tải và khôi phục các gói thư viện NuGet (EF Core, Npgsql, ...)

    dotnet run
    # Biên dịch và khởi chạy ứng dụng ASP.NET Core MVC (tự động dùng In-Memory DB nếu chưa cấu hình PostgreSQL)

Mở trình duyệt theo địa chỉ `http://localhost:...` hiển thị trên terminal để kiểm tra.

### 2. Quy trình Git & Deploy CI/CD lên Render
- Nhánh `main` chứa mã nguồn chính (tối thiểu 3 commit); nhánh `feature/add-products` thêm chức năng Thêm/Xóa sản phẩm và đã merge vào `main` qua Pull Request `#1`.
- Hosting: Web Service trên **Render** (`Language: Docker`), lưu Deploy Hook URL vào GitHub Secret `RENDER_DEPLOY_HOOK_URL`.
- Workflow `.github/workflows/deploy.yml` tự động chạy mỗi khi push hoặc merge PR vào `main`:
  1. `dotnet restore` & `dotnet build --no-restore --configuration Release`: Kiểm tra cài gói và biên dịch bản Release.
  2. `curl -fsSL -X POST "$RENDER_DEPLOY_HOOK_URL"`: Gọi Deploy Hook để Render tự động build và deploy phiên bản mới tại `https://de03-shoppingweb.onrender.com`.

---

## Câu 2: Docker, Phân phối Image & Docker Compose

### 1. Build và Push Image lên Docker Hub

    docker build -t huynhcuong05/de03-shoppingweb:1.0 .
    # Đóng gói ứng dụng từ Dockerfile thành Docker image với tag 1.0

    docker tag huynhcuong05/de03-shoppingweb:1.0 huynhcuong05/de03-shoppingweb:latest
    # Gắn thêm tag latest trỏ cùng về image phiên bản 1.0

    docker login
    # Đăng nhập tài khoản Docker Hub (huynhcuong05) để có quyền đẩy image

    docker push huynhcuong05/de03-shoppingweb:1.0
    docker push huynhcuong05/de03-shoppingweb:latest
    # Đẩy cả 2 tag image (1.0 và latest) lên Docker Hub để chia sẻ/phân phối

### 2. Tải Image về và Chạy Container

    docker pull huynhcuong05/de03-shoppingweb:1.0
    # Tải image đã phân phối từ Docker Hub về máy local

    docker run -d --name de03-mvc-test -p 8080:8080 huynhcuong05/de03-shoppingweb:1.0
    # Chạy container ở chế độ nền (-d), đặt tên de03-mvc-test và ánh xạ cổng 8080 máy thật vào 8080 container

Truy cập `http://localhost:8080` để kiểm tra. Khi test xong, xóa container để nhả cổng 8080:

    docker rm -f de03-mvc-test
    # Dừng và xóa container test de03-mvc-test

### 3. Chạy ứng dụng + PostgreSQL bằng Docker Compose (Named Volume `pgdata`)

    docker compose up -d --build
    # Build image app và khởi chạy đồng thời container ứng dụng + container PostgreSQL kèm named volume pgdata

    docker compose ps
    # Kiểm tra trạng thái các container đang chạy và cổng kết nối

    docker volume ls
    # Kiểm tra named volume de03_pgdata đã được tạo để lưu trữ dữ liệu PostgreSQL

Truy cập `http://localhost:8080` (hiển thị nhãn `Database: PostgreSQL`).

Kiểm tra dữ liệu được lưu bền vững (persist) sau khi thêm dữ liệu mới:

    docker compose down
    # Tắt và xóa container + network (không dùng -v để giữ nguyên named volume pgdata)

    docker compose up -d
    # Khởi động lại hệ thống; mở lại http://localhost:8080 dữ liệu vừa thêm vẫn còn nguyên
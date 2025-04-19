# Kế hoạch Chi tiết Dự án "Hệ thống Quản lý Tàu Cá"

## Tổng quan

*   **Tên Dự án:** Hệ thống Quản lý Tàu Cá (Fishing Management System)
*   **Nền tảng Ứng dụng:** Windows Desktop (WPF)
*   **Công nghệ:** .NET Framework hoặc .NET Core (cho WPF), XAML, SQL Server (Server DB), SQLite (Local DB), Entity Framework Core.
*   **Vai trò người dùng:** Admin, Chủ tàu (Quản lý), Thuyền viên (Captain).
*   **Tính năng cốt lõi:** Quản lý Tàu, Thuyền viên, Giấy tờ, Chuyến đi, Thu/Chi; Offline-Sync; Phân quyền.
*   **Mục tiêu:** Cung cấp công cụ quản lý toàn diện, hỗ trợ làm việc offline-sync, đảm bảo an toàn dữ liệu, giao diện dễ sử dụng.

---

## Giai đoạn 1: Nền tảng và Cấu trúc Cơ bản

1.  **Thiết lập Môi trường và Project:**
    *   Tạo giải pháp (Solution) Visual Studio.
    *   Tạo project ứng dụng WPF chính.
    *   Tạo project Library (.NET Standard hoặc .NET Core) để chứa các Models, DbContext, và Business Logic dùng chung.
    *   Cài đặt các NuGet package cần thiết vào các project tương ứng:
        *   `Microsoft.EntityFrameworkCore.SqlServer`
        *   `Microsoft.EntityFrameworkCore.Sqlite`
        *   `Microsoft.EntityFrameworkCore.Tools` (cho Migrations)
        *   Thư viện cho Hashing mật khẩu (ví dụ: `BCrypt.Net-Core` hoặc `Microsoft.AspNetCore.Cryptography.KeyDerivation`).

2.  **Thiết kế và Cài đặt Cơ sở dữ liệu (SQL Server):**
    *   Hoàn thiện thiết kế ERD cuối cùng (bao gồm các bảng, thuộc tính, PK/FK, Unique Constraints, đặc biệt là `IdNguoiQuanLy`, `IdTaiKhoanNguoiDung`, `VaiTroNguoiDung`, `PhanQuyenThuyenVien`).
    *   Thiết kế Models C# (`.cs` files) trong project Library, bao gồm Data Annotations và Navigation Properties.
    *   Thiết kế lớp `DbContext` (`ContextTauCaDb.cs`) trong project Library, định nghĩa `DbSet` và cấu hình mối quan hệ, khóa kết hợp, Unique Constraints, hành vi xóa trong `OnModelCreating`.
    *   Cấu hình SQL Server và tạo một database trống.
    *   Sử dụng Entity Framework Core Migrations:
        *   Cấu hình chuỗi kết nối SQL Server.
        *   Chạy lệnh `Add-Migration InitialCreate` trong Package Manager Console.
        *   Chạy lệnh `Update-Database` để tạo Schema database trên SQL Server.

3.  **Thiết lập Cơ sở dữ liệu cục bộ (SQLite):**
    *   Cấu hình chuỗi kết nối SQLite cho ứng dụng WPF.
    *   Viết logic kiểm tra sự tồn tại của file database SQLite cục bộ.
    *   Sử dụng EF Core API để tạo database SQLite từ cùng các Models/Migrations khi cần thiết (lần chạy đầu tiên hoặc khi file DB local bị thiếu).

---

## Giai đoạn 2: Hạ tầng và Chức năng Cốt lõi

4.  **Triển khai Data Access Layer (DAL) & Repository/Service:**
    *   Tạo các lớp Repository hoặc Service trong project Library để làm trung gian giữa DbContext và Business Logic.
    *   Viết các phương thức CRUD cơ bản (Add, Get, Update, Delete) cho từng loại entity, sử dụng cả SQL Server Context (khi online/sync) và SQLite Context (khi offline).

5.  **Triển khai Hệ thống Xác thực và Phân quyền:**
    *   Thêm logic Hashing mật khẩu khi đăng ký/cập nhật người dùng.
    *   Viết `AuthenticationService` xử lý đăng nhập (online/offline), đăng xuất, quản lý phiên người dùng hiện tại (ID, Vai trò).
    *   Viết `AuthorizationService` kiểm tra quyền:
        *   Xác định vai trò người dùng hiện tại (từ phiên đăng nhập).
        *   Kiểm tra quyền truy cập chức năng dựa trên vai trò chính.
        *   Kiểm tra quyền truy cập dữ liệu (lọc theo `IdNguoiQuanLy`).
        *   Kiểm tra quyền chi tiết cho Thuyền viên (`QuyenXem`, `QuyenThem`, ...) từ bảng `PhanQuyenThuyenVien`.

6.  **Xây dựng Cơ chế Offline-Sync:** (Giai đoạn phức tạp nhất, cần lập kế hoạch chi tiết hơn)
    *   Thiết kế kiến trúc Sync Engine (theo dõi thay đổi, truyền dữ liệu, xử lý xung đột).
    *   Triển khai theo dõi thay đổi ở cả SQL Server và SQLite.
    *   Xây dựng API trung gian (ví dụ: .NET Core Web API) để client giao tiếp với server DB.
    *   Triển khai Sync Logic phía Client (WPF): phát hiện mạng, thu thập/áp dụng thay đổi local, gọi API server.
    *   Triển khai Sync Logic phía Server (API): nhận/áp dụng thay đổi từ client, theo dõi/gửi thay đổi server về client, xử lý xung đột.
    *   Kiểm thử kỹ lưỡng các kịch bản sync.

7.  **Thiết lập Cấu trúc UI và Điều hướng (Navigation):**
    *   Thiết kế cấu trúc chính của ứng dụng WPF (MainWindow, sử dụng Frame/UserControl).
    *   Triển khai hệ thống điều hướng cơ bản (điều hướng giữa các màn hình/module).
    *   Áp dụng MVVM pattern và chọn MVVM framework (khuyến khích).

---

## Giai đoạn 3: Phát triển Chức năng theo Module (Core Entities)

(Trong giai đoạn này, tập trung xây dựng View, ViewModel và liên kết với DAL/BLL, đảm bảo áp dụng logic lọc dữ liệu và kiểm tra quyền.)

8.  **Module Quản lý Danh mục (Admin & Chủ tàu):**
    *   Phát triển UI (View/ViewModel) và logic (Command, Data Binding) cho các màn hình CRUD danh mục (VaiTro, ChucVu, NhaThuMua, NhaCungCap, Thuysan, SanPham).
    *   Áp dụng kiểm tra quyền Admin hoặc Chủ tàu phù hợp cho từng danh mục.

9.  **Module Quản lý Người dùng & Vai trò:**
    *   Phát triển UI/Logic cho Admin quản lý tất cả người dùng và gán vai trò (`VaiTroNguoiDung`).
    *   Phát triển UI/Logic cho Chủ tàu tạo tài khoản cho Thuyền viên của mình (tạo `NguoiDung` vai trò Thuyền viên và liên kết với `ThuyenVien` qua `IdTaiKhoanNguoiDung`).

10. **Module Quản lý Phân quyền Thuyền viên (Chủ tàu):**
    *   Phát triển UI/Logic cho Chủ tàu xem, thêm, sửa, xóa quyền chi tiết (`PhanQuyenThuyenVien`) cho Thuyền viên họ quản lý.

11. **Module Quản lý Tàu (Chủ tàu):**
    *   Phát triển UI/Logic cho Chủ tàu thêm, sửa, xóa, xem danh sách tàu do họ quản lý (sử dụng lọc theo `IdNguoiQuanLy`).

12. **Module Quản lý Thuyền viên (Chủ tàu):**
    *   Phát triển UI/Logic cho Chủ tàu thêm, sửa, xóa, xem danh sách thuyền viên do họ quản lý (sử dụng lọc theo `IdNguoiQuanLy`).
    *   Liên kết với chức năng tạo tài khoản và phân quyền chi tiết cho thuyền viên từ màn hình này.

13. **Module Quản lý Giấy tờ (Chủ tàu):**
    *   Phát triển UI/Logic cho Chủ tàu thêm, sửa, xóa, xem giấy tờ của tàu do họ quản lý (lọc qua liên kết Tàu và `IdNguoiQuanLy`).
    *   Triển khai chức năng upload/download file đính kèm.

14. **Module Quản lý Chuyến đi (Chủ tàu/Thuyền viên):**
    *   Phát triển UI/Logic cho Thêm/Sửa/Xóa/Xem chuyến đi.
    *   Áp dụng lọc dữ liệu theo `IdNguoiQuanLy` của Tàu cho Chủ tàu.
    *   Triển khai logic hiển thị danh sách thuyền viên tham gia chuyến đi (từ `ChiTietChuyenDi`) và chức năng phân công (thêm/xóa bản ghi `ChiTietChuyenDi`).

15. **Module Quản lý Phiếu Thu/Chi (Chủ tàu/Thuyền viên):**
    *   Phát triển UI/Logic cho Thêm/Sửa/Xóa/Xem phiếu thu/chi và chi tiết phiếu (sử dụng mô hình Header/Detail trong UI).
    *   Áp dụng lọc dữ liệu theo chuyến đi liên quan và từ đó theo `IdNguoiQuanLy` của Tàu cho Chủ tàu.
    *   Triển khai logic phê duyệt phiếu (Chủ tàu hoặc Thuyền viên được phân quyền).
    *   Triển khai chức năng tìm kiếm/lọc phiếu.

---

## Giai đoạn 4: Hoàn thiện Chức năng theo Vai trò và Cross-cutting Concerns

16. **Xây dựng Dashboards:**
    *   Thiết kế và phát triển Dashboard riêng cho từng vai trò (Admin, Chủ tàu) hiển thị thông tin tổng quan và liên kết nhanh đến các chức năng chính.

17. **Triển khai Báo cáo và Thống kê:**
    *   Phát triển UI hiển thị báo cáo và đồ thị (sử dụng thư viện WPF Chart).
    *   Triển khai chức năng xuất file báo cáo (DOCX, Excel, PDF).

18. **Triển khai Hệ thống Thông báo:**
    *   Viết BLL tạo các loại thông báo (giấy tờ hết hạn, phiếu mới, trạng thái sync).
    *   Phát triển UI hiển thị danh sách thông báo trong ứng dụng.

19. **Thêm Data Validation và Error Handling:**
    *   Áp dụng Validation ở tầng ViewModel/Model.
    *   Viết code xử lý các ngoại lệ và lỗi ở các tầng.
    *   Thiết kế UI hiển thị lỗi thân thiện.

20. **Điều chỉnh UI Responsive:**
    *   Tinh chỉnh thiết kế XAML để đảm bảo giao diện hiển thị tốt trên các độ phân giải và kích thước cửa sổ khác nhau.

---

## Giai đoạn 5: Kiểm thử và Triển khai

21. **Viết Unit Tests:** Tập trung vào các lớp BLL và Service logic nghiệp vụ.
22. **Viết Integration Tests:** Kiểm thử luồng dữ liệu giữa các tầng và các mối quan hệ database.
23. **Kiểm thử Chức năng và Phân quyền:** Thực hiện test case cho từng chức năng dưới các vai trò và kịch bản phân quyền khác nhau.
24. **Kiểm thử Offline-Sync:** Kiểm thử toàn diện các kịch bản đồng bộ (online -> offline -> online, xung đột, mất mạng đột ngột).
25. **Kiểm thử Hiệu năng:** Đo lường hiệu suất ứng dụng với tập dữ liệu lớn.
26. **Đóng gói Ứng dụng:** Chuẩn bị bộ cài đặt (MSIX, Squirrel, ClickOnce).
27. **Viết Tài liệu:** Hướng dẫn cài đặt, cấu hình, và sử dụng cho người dùng cuối và quản trị viên hệ thống.

---

## Giai đoạn 6: Cải tiến và Mở rộng Tương lai

*   Mở rộng Báo cáo và Thông báo nâng cao.
*   Phát triển API trung gian cho client mobile.
*   Phát triển ứng dụng Mobile (Android/iOS).
*   Triển khai giải pháp sao lưu dữ liệu lên Cloud.
*   Tích hợp GPS tracking, API thời tiết, v.v.
*   Tích hợp với phần mềm kế toán bên thứ 3.
*   Phát triển các tính năng nâng cao khác (AI, Chatbot, Analytics chuyên sâu).
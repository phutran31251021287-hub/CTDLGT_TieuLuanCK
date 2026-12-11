# THÔNG TIN SINH VIÊN

---

- **Đề tài:** So sánh các thuật toán sắp xếp trên nhiều dạng dữ liệu
- **Học phần:** Cấu trúc dữ liệu và giải thuật
- **Lớp học phần:** 26C1INF50900706
- **Chuyên ngành / Khóa:** DS0001 / K51
- **Giảng viên hướng dẫn:** TS. Nguyễn Thành Huy
- **Thành viên 1 (nhóm trưởng):** Trần Thiên Phú, MSSV 31251021287
- **Thành viên 2:** Nguyễn Gia Bảo Tường, MSSV 31251020414

# HƯỚNG DẪN BIÊN DỊCH VÀ CHẠY CHƯƠNG TRÌNH

---

**Yêu cầu:** Windows, Visual Studio hỗ trợ .NET 10 (bản 2026) hoặc .NET SDK 10.0 (dự án dùng `net10.0`).

1. Trong Visual Studio chọn **Git → Clone Repository**, dán link `https://github.com/phutran31251021287-hub/CTDLGT_TieuLuanCK` rồi bấm **Clone**.
2. Mở thư mục `SortingComparison` và mở tệp `SortingComparison.csproj`.
3. Đổi ô **Debug** trên thanh công cụ thành **Release** (để đo thời gian chính xác), rồi nhấn **Ctrl+F5**. Nếu dùng dòng lệnh: vào thư mục chứa `.csproj` và chạy `dotnet run -c Release`.
4. Chương trình hiện menu, nhập số rồi nhấn Enter (xem bảng chức năng bên dưới).

> **Lưu ý:** mục 3 chạy khoảng vài phút (một số tổ hợp rất chậm đã được bỏ qua). Mục 7 cần tệp `ketqua.csv` nằm cạnh tệp `.exe`, nên chạy mục 3 trước.

# CÁC CHỨC NĂNG CỦA CHƯƠNG TRÌNH

---

| Mục | Chức năng |
|---|---|
| 1 | Ví dụ chạy tay: mảng nhỏ, xem kết quả và số thao tác |
| 2 | Thực nghiệm với n tự chọn (5 dạng dữ liệu) và xuất CSV |
| 3 | Thực nghiệm đầy đủ n = 1.000 / 10.000 / 100.000 và xuất CSV |
| 4 | Trường hợp biên (rỗng, 1 phần tử, toàn bằng nhau, có số âm) |
| 5 | Chạy bộ test case |
| 6 | Tính ổn định của 5 thuật toán tự cài (bản ghi Tên, Điểm) |
| 7 | Bảng, biểu đồ kết quả (đọc `ketqua.csv`, tạo `bao_cao\ket_qua.html`) |
| 0 | Thoát |

# PHÂN CÔNG CÔNG VIỆC

---

| Thành viên | MSSV | Nhiệm vụ trong bài code | Nhiệm vụ trong báo cáo (gồm slide, video) | Mức độ hoàn thành |
|---|---|---|---|---|
| Trần Thiên Phú (nhóm trưởng) | 31251021287 | Cài Selection Sort và Insertion Sort; lớp đo thời gian, đếm thao tác và xuất CSV; so sánh với Array.Sort, List.Sort, OrderBy; chương trình chính (menu) và demo; chạy thực nghiệm n = 1.000 / 10.000 / 100.000 | Ch.1.1 Bài toán; Ch.1.2 Cấu trúc dữ liệu; Ch.1.3 và 1.4 (Selection, Insertion); Ch.2 Phân tích và thiết kế lớp; Ch.4.2 So sánh phương án, hạn chế; video dự phòng; rà soát báo cáo và mục lục | 100% |
| Nguyễn Gia Bảo Tường | 31251020414 | Lớp sinh dữ liệu theo từng dạng; cài Merge Sort; cài Quick Sort (hai phương án); bộ 21 test case; kiểm thử tính ổn định với bản ghi (Tên, Điểm); bảng và biểu đồ kết quả | Bìa, lời mở đầu; Ch.1.3 và 1.4 (Merge, Quick); Ch.3 Giao diện, chương trình chạy; Ch.4.1 Kiểm thử và kết quả; Ch.4.3 Hướng phát triển, kết luận; Phụ lục; khai báo AI và tài liệu tham khảo; slide thuyết trình; rà soát báo cáo và mục lục | 100% |

Hướng dẫn cài đặt và chạy: 
Yêu cầu: Windows, Visual Studio hỗ trợ .NET 10 (dự án dùng net10.0).
Trong Visual Studio chọn Git → Clone Repository, dán link GitHub ở mục 1 rồi bấm Clone.
Mở thư mục SortingComparison và mở tệp SortingComparison.csproj.
Đổi ô Debug trên thanh công cụ thành Release (để đo thời gian chính xác), rồi bấm Ctrl+F5. 
Chương trình hiện menu, gõ số rồi nhấn Enter:

Mục
Chức năng
1
Ví dụ chạy tay: mảng nhỏ, xem kết quả và số thao tác
2
Thực nghiệm với n tự chọn (5 dạng dữ liệu) và xuất CSV
3
Thực nghiệm đầy đủ n = 1.000 / 10.000 / 100.000 và xuất CSV
4
Trường hợp biên (rỗng, 1 phần tử, toàn bằng nhau, có số âm)
5
Chạy bộ test case
6
Tính ổn định: Array.Sort, List.Sort, OrderBy
7
Bảng, biểu đồ kết quả (đọc ketqua.csv, tạo bao_cao\ket_qua.html)
0
Thoát

Lưu ý: mục 3 chạy khoảng vài phút (một số tổ hợp rất chậm đã được bỏ qua). Mục 7 cần có tệp ketqua.cs, nên chạy mục 3 trước. 

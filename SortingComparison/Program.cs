using System;
using System.Collections.Generic;
using SortingComparison;

// Chương trình chính: menu để demo trong 3 phút (dữ liệu chuẩn + trường hợp biên).
// Gợi ý demo: chọn 1 (ví dụ chạy tay) -> 4 (trường hợp biên) -> 2 (thực nghiệm n = 1000).
Console.OutputEncoding = System.Text.Encoding.UTF8;

// 5 thuật toán tự cài (tên phải trùng với Benchmark.Names)
string[] own = { "Selection Sort", "Insertion Sort", "Merge Sort",
                 "Quick Sort (pivot cuối)", "Quick Sort (ngẫu nhiên + Stack)" };

while (true)
{
    Console.WriteLine();
    Console.WriteLine("===== SO SÁNH CÁC THUẬT TOÁN SẮP XẾP =====");
    Console.WriteLine("1. Ví dụ chạy tay: mảng nhỏ, xem kết quả và số thao tác");
    Console.WriteLine("2. Thực nghiệm với n tự chọn (5 dạng dữ liệu) và xuất CSV");
    Console.WriteLine("3. Thực nghiệm đầy đủ n = 1.000 / 10.000 / 100.000 và xuất CSV");
    Console.WriteLine("4. Trường hợp biên (rỗng, 1 phần tử, toàn bằng nhau, có số âm)");
    Console.WriteLine("5. Chạy bộ test case");
    Console.WriteLine("6. Tính ổn định của 5 thuật toán tự cài (bản ghi Tên, Điểm)");
    Console.WriteLine("7. Bảng, biểu đồ kết quả");
    Console.WriteLine("0. Thoát");
    Console.Write("Chọn: ");
    string? choice = Console.ReadLine();
    if (choice == null || choice.Trim() == "0") break;     // null: hết dữ liệu nhập

    Console.WriteLine();
    switch (choice.Trim())
    {
        case "1":
            ShowSmall("Ví dụ bài giảng", new int[] { 6, 5, 3, 1, 8, 7, 2, 4 });
            break;
        case "2":
            Console.Write("Nhập n (Enter = 1000): ");
            string? s = Console.ReadLine();
            int n;
            if (!int.TryParse(s, out n) || n < 1) n = 1000;
            Benchmark.Run(new int[] { n }, "ketqua_n" + n + ".csv");
            break;
        case "3":
            Benchmark.Run(new int[] { 1000, 10000, 100000 }, "ketqua.csv");
            break;
        case "4":
            ShowSmall("Mảng rỗng", new int[0]);
            ShowSmall("Một phần tử", new int[] { 42 });
            ShowSmall("Toàn bằng nhau", new int[] { 5, 5, 5, 5, 5 });
            ShowSmall("Có số âm và số 0", new int[] { 3, -1, 0, -7, 3, 2 });
            break;
        case "5":
            TestRunner.RunAll();
            Console.WriteLine();
            TestRunner.RunFuzz();
            break;
        case "6":
            StabilityTest.RunAll();
            break;
        case "7":
            ReportExporter.Run("ketqua.csv");
            break;
        default:
            Console.WriteLine("Lựa chọn không hợp lệ.");
            break;
    }
}

// Chạy mọi thuật toán tự cài trên một mảng nhỏ và in kết quả
void ShowSmall(string title, int[] data)
{
    Console.WriteLine("--- " + title + ": [" + string.Join(", ", data) + "]");
    foreach (string name in own)
    {
        int[] a = (int[])data.Clone();
        long cmp, mov;
        Benchmark.RunOne(name, a, out cmp, out mov);
        Console.WriteLine("  " + name.PadRight(32) + "[" + string.Join(", ", a) + "]"
            + "  so sánh = " + cmp + ", ghi mảng = " + mov);
    }
}

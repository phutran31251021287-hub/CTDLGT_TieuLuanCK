using System;
using System.Collections.Generic;
using System.Linq;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace SortingComparison
{
    // Đo thời gian + đếm thao tác của các thuật toán, in ra màn hình và xuất file CSV.
    public static class Benchmark
    {
        // Danh sách thuật toán cần đo. Muốn thêm thuật toán: thêm tên vào đây và thêm 1 "case" trong RunOne.
        public static string[] Names = { "Selection Sort", "Insertion Sort", "Merge Sort",
                                     "Quick Sort (pivot cuối)", "Quick Sort (ngẫu nhiên + Stack)",
                                     "Array.Sort", "List.Sort", "LINQ OrderBy" };

        // Chạy 1 thuật toán theo tên. cmp, mov = -1 nghĩa là thuật toán đó không đếm.
        public static void RunOne(string name, int[] a, out long cmp, out long mov)
        {
            cmp = -1; mov = -1;
            switch (name)
            {
                case "Selection Sort":
                    SelectionSort.Sort(a);
                    cmp = SelectionSort.Comparisons; mov = SelectionSort.Moves;
                    break;
                case "Insertion Sort":
                    InsertionSortAlgo.Sort(a);
                    cmp = InsertionSortAlgo.Comparisons; mov = InsertionSortAlgo.Moves;
                    break;
                case "Merge Sort":
                    MergeSortAlgo.Sort(a);
                    cmp = MergeSortAlgo.Comparisons; mov = MergeSortAlgo.Moves;
                    break;
                case "Quick Sort (pivot cuối)":
                    QuickSortAlgo.SortLast(a);
                    cmp = QuickSortAlgo.Comparisons; mov = QuickSortAlgo.Moves;
                    break;
                case "Quick Sort (ngẫu nhiên + Stack)":
                    QuickSortAlgo.SortRandomStack(a);
                    cmp = QuickSortAlgo.Comparisons; mov = QuickSortAlgo.Moves;
                    break;
                case "Array.Sort":                        // hàm .NET, không đếm được
                    Array.Sort(a);
                    break;
                case "List.Sort":                         // đã tính cả bước chép mảng <-> List
                    List<int> list = new List<int>(a);
                    list.Sort();
                    list.CopyTo(a);
                    break;
                case "LINQ OrderBy":                      // OrderBy tạo dãy mới (ổn định), chép lại vào a
                    int[] sorted = a.OrderBy(x => x).ToArray();
                    Array.Copy(sorted, a, a.Length);
                    break;
            }
        }

        // Thuật toán O(n^2) trên dữ liệu xấu mà n lớn thì quá lâu -> bỏ qua
        static bool TooSlow(string name, DataType type, int n)
        {
            if (n <= 20000) return false;
            if (name == "Selection Sort") return true;
            if (name == "Insertion Sort")
                return type == DataType.Random || type == DataType.Descending || type == DataType.ManyDuplicates;
            if (name == "Quick Sort (pivot cuối)")     // pivot cuối: xấu nhất O(n^2) khi mảng đã sắp / giảm dần
                return type == DataType.Ascending || type == DataType.Descending;
            return false;
        }

        // Chạy trong luồng có stack lớn (dùng lại hàm của Quick Sort):
        // Quick Sort pivot cuối đệ quy rất sâu trên dữ liệu xấu, stack mặc định sẽ bị tràn.
        public static void Run(int[] sizes, string csvPath)
        {
            QuickSortAlgo.RunWithBigStack(() => RunAll(sizes, csvPath));
        }

        static void RunAll(int[] sizes, string csvPath)
        {
#if DEBUG
            Console.WriteLine("CẢNH BÁO: đang chạy chế độ Debug nên thời gian bị chậm hơn thực tế.");
            Console.WriteLine("Khi lấy số liệu cho báo cáo hãy chạy:  dotnet run -c Release");
            Console.WriteLine();
#endif
            // Chạy thử mỗi thuật toán một lần để .NET biên dịch (JIT) xong, lần đo đầu không bị chậm giả tạo
            foreach (string name in Names)
            {
                long c, m;
                RunOne(name, DataGenerator.Generate(DataType.Random, 1000), out c, out m);
            }

            StringBuilder csv = new StringBuilder();
            csv.AppendLine("sep=,");   // để Excel tự tách cột
            csv.AppendLine("algorithm,data_type,n,time_us,comparisons,moves");

            foreach (int n in sizes)
            {
                foreach (DataType type in Enum.GetValues(typeof(DataType)))
                {
                    Console.WriteLine();
                    Console.WriteLine("== " + type + ", n = " + n + " ==");

                    int[] data = DataGenerator.Generate(type, n);
                    int[] expected = (int[])data.Clone();
                    Array.Sort(expected);                       // đáp án đúng để kiểm tra

                    foreach (string name in Names)
                    {
                        if (TooSlow(name, type, n))
                        {
                            Console.WriteLine(name + ": bỏ qua (quá chậm)");
                            continue;
                        }

                        int times = n <= 10000 ? 5 : 3;         // chạy nhiều lần rồi lấy trung bình (n lớn chạy 3 lần cho đỡ lâu)
                        long totalTicks = 0;
                        long cmp = -1, mov = -1;

                        for (int k = 0; k < times; k++)
                        {
                            int[] a = (int[])data.Clone();      // mỗi lần dùng một bản sao
                            Stopwatch sw = Stopwatch.StartNew();
                            RunOne(name, a, out cmp, out mov);
                            sw.Stop();
                            totalTicks += sw.ElapsedTicks;

                            for (int i = 0; i < n; i++)         // kiểm tra kết quả đúng
                                if (a[i] != expected[i])
                                    throw new Exception(name + " sắp xếp SAI");
                        }

                        // đổi sang micro giây (số nguyên cho Excel khỏi lỗi dấu phẩy)
                        long us = totalTicks * 1000000 / Stopwatch.Frequency / times;

                        Console.WriteLine(name + ": " + us + " µs, so sánh " + cmp + ", ghi mảng " + mov);
                        csv.AppendLine(name + "," + type + "," + n + "," + us + ","
                                       + (cmp < 0 ? "" : cmp.ToString()) + ","
                                       + (mov < 0 ? "" : mov.ToString()));
                    }
                }
            }

            File.WriteAllText(csvPath, csv.ToString(), new UTF8Encoding(true));
            Console.WriteLine();
            Console.WriteLine("Đã ghi file: " + Path.GetFullPath(csvPath));
        }
    }
}
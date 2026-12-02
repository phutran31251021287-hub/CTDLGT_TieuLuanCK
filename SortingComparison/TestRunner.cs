using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace SortingComparison
{
    // Một test case: dữ liệu vào, đáp án mong đợi, và các thuật toán bị bỏ qua
    public class TestCase
    {
        public string Id = "";
        public string Group = "";
        public string Name = "";
        public int[] Input = Array.Empty<int>();
        public int[]? Expected;                         // viết tay; null thì dùng Array.Sort
        public string[] Skip = Array.Empty<string>();   // tên các thuật toán bỏ qua
    }
    public static class TestRunner
    {
        // Các thuật toán được kiểm thử: (tên, hàm sắp xếp tại chỗ)
        private static readonly List<(string Name, Action<int[]> Run)> Algos = new()
        {
            ("Selection", a => SelectionSort.Sort(a)),   
            ("Insertion", a => InsertionSortAlgo.Sort(a)),   
            ("Merge",     a => MergeSortAlgo.Sort(a)),
            ("QuickPA1",  a =>
            {
                // mảng nhỏ chạy thẳng; mảng lớn chạy trong luồng có stack lớn để khỏi sập
                if (a.Length <= 2000) QuickSortAlgo.SortLast(a);
                else QuickSortAlgo.RunWithBigStack(() => QuickSortAlgo.SortLast(a));
            }),
            ("QuickPA2",  a => QuickSortAlgo.SortRandomStack(a)),
        };
        private static int[] Sorted(int[] a)
        {
            int[] c = (int[])a.Clone();
            Array.Sort(c);
            return c;
        }
        // Xây dựng toàn bộ danh sách test case
        private static List<TestCase> BuildTests()
        {
            List<TestCase> list = new List<TestCase>();
            void Add(string id, string group, string name, int[] input,
                     int[]? expected = null, string[]? skip = null)
            {
                list.Add(new TestCase
                {
                    Id = id,
                    Group = group,
                    Name = name,
                    Input = input,
                    Expected = expected,
                    Skip = skip ?? Array.Empty<string>()
                });
            }
            // ----- Nhóm THƯỜNG (đáp án viết tay) -----
            Add("T01", "Thường", "Ví dụ trong bài giảng",
                new[] { 6, 5, 3, 1, 8, 7, 2, 4 }, new[] { 1, 2, 3, 4, 5, 6, 7, 8 });
            Add("T02", "Thường", "Có số âm và số 0",
                new[] { -3, 0, 5, -1, 2, -8, 0 }, new[] { -8, -3, -1, 0, 0, 2, 5 });
            Add("T03", "Thường", "Nhiều giá trị trùng",
                new[] { 4, 2, 4, 1, 2, 4, 1 }, new[] { 1, 1, 2, 2, 4, 4, 4 });
            // ----- Nhóm BIÊN (đáp án viết tay) -----
            Add("T04", "Biên", "Mảng rỗng", new int[0], new int[0]);
            Add("T05", "Biên", "1 phần tử", new[] { 42 }, new[] { 42 });
            Add("T06", "Biên", "2 phần tử đúng thứ tự", new[] { 1, 2 }, new[] { 1, 2 });
            Add("T07", "Biên", "2 phần tử ngược thứ tự", new[] { 2, 1 }, new[] { 1, 2 });
            Add("T08", "Biên", "Toàn số bằng nhau",
                new[] { 5, 5, 5, 5, 5, 5 }, new[] { 5, 5, 5, 5, 5, 5 });
            Add("T09", "Biên", "Đã sắp xếp tăng (10)",
                Enumerable.Range(1, 10).ToArray(), Enumerable.Range(1, 10).ToArray());
            Add("T10", "Biên", "Giảm dần (10)",
                Enumerable.Range(1, 10).Reverse().ToArray(), Enumerable.Range(1, 10).ToArray());
            Add("T11", "Biên", "int.MinValue và int.MaxValue",
                new[] { int.MaxValue, 0, int.MinValue, -1, 1 },
                new[] { int.MinValue, -1, 0, 1, int.MaxValue });
            Add("T12", "Biên", "Hai giá trị xen kẽ",
                new[] { 1, 0, 1, 0, 1, 0 }, new[] { 0, 0, 0, 1, 1, 1 });
            // ----- Nhóm VỪA: n = 1000, 5 dạng dữ liệu (đáp án = Array.Sort) -----
            int id = 13;
            foreach (DataType t in Enum.GetValues(typeof(DataType)))
            {
                Add("T" + id, "Vừa", "n=1000, " + t, DataGenerator.Generate(t, 1000));
                id++;
            }
            // ----- Nhóm LỚN -----
            Add("T18", "Lớn", "n=100000, Random",
                DataGenerator.Generate(DataType.Random, 100000),
                null, new[] { "Selection", "Insertion" });
            Add("T19", "Lớn", "n=20000, nhiều trùng",
                DataGenerator.Generate(DataType.ManyDuplicates, 20000));
            Add("T20", "Lớn", "n=100000, giảm dần",
                DataGenerator.Generate(DataType.Descending, 100000),
                null, new[] { "Selection", "Insertion", "QuickPA1" });
            Add("T21", "Lớn", "n=20000, đã sắp xếp",
                DataGenerator.Generate(DataType.Ascending, 20000));
            return list;
        }
        // Chạy toàn bộ test case và in bảng kết quả
        public static void RunAll()
        {
            List<TestCase> tests = BuildTests();
            int pass = 0, fail = 0, skip = 0;
            string header = "ID".PadRight(5) + "Nhóm".PadRight(8) + "Mô tả".PadRight(28);
            foreach (var al in Algos) header += al.Name.PadRight(15);
            Console.WriteLine(header);
            Console.WriteLine(new string('-', header.Length));
            foreach (TestCase tc in tests)
            {
                int[] expected = tc.Expected ?? Sorted(tc.Input);
                string line = tc.Id.PadRight(5) + tc.Group.PadRight(8) + tc.Name.PadRight(30);
                foreach (var (name, run) in Algos)
                {
                    string cell;
                    if (tc.Skip.Contains(name))
                    {
                        cell = "BỎ QUA";
                        skip++;
                    }
                    else
                    {
                        int[] work = (int[])tc.Input.Clone();   // mỗi thuật toán một bản sao riêng
                        try
                        {
                            Stopwatch sw = Stopwatch.StartNew();
                            run(work);
                            sw.Stop();
                            bool ok = work.SequenceEqual(expected);
                            string time = tc.Input.Length >= 10000
                                ? " (" + sw.ElapsedMilliseconds + "ms)" : "";
                            cell = (ok ? "ĐÚNG" : "SAI") + time;
                            if (ok) pass++; else fail++;
                        }
                        catch (Exception e)
                        {
                            cell = "LỖI:" + e.GetType().Name;
                            fail++;
                        }
                    }
                    line += cell.PadRight(15);
                }
                Console.WriteLine(line);
            }
            Console.WriteLine(new string('-', header.Length));
            Console.WriteLine("Tổng kết: " + pass + " ĐÚNG | " + fail + " SAI/LỖI | " + skip + " BỎ QUA");
        }
        // Kiểm thử ngẫu nhiên: nhiều mảng nhỏ, so với Array.Sort
        public static void RunFuzz(int rounds = 500)
        {
            Random rnd = new Random(2026);          // seed cố định để lặp lại được
            int fail = 0;
            Dictionary<string, int> failBy = new Dictionary<string, int>();
            for (int r = 0; r < rounds; r++)
            {
                int n = rnd.Next(0, 31);
                int[] input = new int[n];
                for (int i = 0; i < n; i++) input[i] = rnd.Next(-10, 11);
                int[] expected = Sorted(input);
                foreach (var (name, run) in Algos)
                {
                    int[] work = (int[])input.Clone();
                    run(work);
                    if (!work.SequenceEqual(expected))
                    {
                        fail++;
                        failBy[name] = (failBy.ContainsKey(name) ? failBy[name] : 0) + 1;
                        if (failBy[name] <= 3)    // mỗi thuật toán in tối đa 3 ca
                        {
                            Console.WriteLine("  SAI: " + name);
                            Console.WriteLine("    Đầu vào : [" + string.Join(", ", input) + "]");
                            Console.WriteLine("    Kết quả : [" + string.Join(", ", work) + "]");
                            Console.WriteLine("    Đáp án  : [" + string.Join(", ", expected) + "]");
                        }
                    }
                }
            }
            Console.WriteLine("Kiểm thử ngẫu nhiên: " + rounds + " mảng x " + Algos.Count + " thuật toán, số lần sai = " + fail);
            foreach (var kv in failBy)
                Console.WriteLine("  " + kv.Key + ": " + kv.Value + " lần sai");
        }
    }
}
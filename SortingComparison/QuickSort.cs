using System;
using System.Collections.Generic;
using System.Threading;

namespace SortingComparison
{
    public static class QuickSortAlgo
    {
        // Bộ đếm để phân tích thực nghiệm (cùng tên với MergeSortAlgo)
        public static long Comparisons;   // số lần so sánh a[j] với pivot
        public static long Moves;         // số lần ĐỔI CHỖ thực sự
        private static void Swap(int[] a, int i, int j)
        {
            if (i == j) return;           // đổi chỗ với chính nó thì không tính
            int t = a[i]; a[i] = a[j]; a[j] = t;
            Moves+=2;
        }
        // Phân hoạch kiểu Lomuto, pivot = phần tử cuối a[hi]
        // Trả về vị trí cuối cùng của pivot 
        private static int PartitionLast(int[] a, int lo, int hi)
        {
            int pivot = a[hi];
            int i = lo;                  
            for (int j = lo; j < hi; j++)
            {
                Comparisons++;
                if (a[j] < pivot)
                {
                    Swap(a, i, j);
                    i++;
                }
            }
            Swap(a, i, hi);               // đưa pivot về đúng chỗ
            return i;
        }
        //  PHƯƠNG ÁN 1: pivot cuối + đệ quy 
        public static void SortLast(int[] a)
        {
            Comparisons = 0;
            Moves = 0;
            if (a == null || a.Length < 2) return;
            QuickLast(a, 0, a.Length - 1);
        }
        private static void QuickLast(int[] a, int lo, int hi)
        {
            if (lo >= hi) return;                  // điểm dừng: đoạn 0 hoặc 1 phần tử
            int p = PartitionLast(a, lo, hi);
            QuickLast(a, lo, p - 1);               // đoạn trái
            QuickLast(a, p + 1, hi);               // đoạn phải
        }
        //  PHƯƠNG ÁN 2: pivot ngẫu nhiên + khử đệ quy bằng Stack 
        public static void SortRandomStack(int[] a, int seed = 12345)
        {
            Comparisons = 0;
            Moves = 0;
            if (a == null || a.Length < 2) return;
            Random rnd = new Random(seed);
            Stack<(int lo, int hi)> stack = new Stack<(int lo, int hi)>();
            stack.Push((0, a.Length - 1));         // Cho cả mảng vào Stack
            while (stack.Count > 0)
            {
                var (lo, hi) = stack.Pop();        // lấy một đoạn cần xử lý
                if (lo >= hi) continue;
                int pivot1 = rnd.Next(lo, hi + 1);      // pivot ngẫu nhiên trong [lo..hi]
                Swap(a, pivot1, hi);                    // đưa pivot về cuối, dùng lại PartitionLast
                int p = PartitionLast(a, lo, hi);
                // Đoạn LỚN vào stack trước, đoạn NHỎ vào sau => đoạn nhỏ được xử lý trước
                if (p - lo > hi - p)
                {
                    stack.Push((lo, p - 1));       // trái (lớn)
                    stack.Push((p + 1, hi));       // phải (nhỏ)
                }
                else
                {
                    stack.Push((p + 1, hi));       // phải (lớn)
                    stack.Push((lo, p - 1));       // trái (nhỏ)
                }
            }
        }
        // Dùng cho Phương án 1 khi n lớn, để tránh StackOverflow
        public static void RunWithBigStack(Action action, int stackMB = 256)
        {
            Thread t = new Thread(() => action(), stackMB * 1024 * 1024);
            t.Start();
            t.Join();
        }
    }
}
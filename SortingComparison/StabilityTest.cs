using System;
using System.Collections.Generic;
using System.Text;

namespace SortingComparison
{
    // Bản ghi dùng để quan sát tính ổn định
    public class Student
    {
        public string Name;
        public int Score;    // khóa sắp xếp
        public int Order;    // vị trí ban đầu

        public Student(string name, int score, int order)
        {
            Name = name; Score = score; Order = order;
        }
        public override string ToString() => Name + "(" + Score + ")";
    }

    // Bản Student[] của 5 thuật toán. Chỉ so sánh theo Score,
    // giữ ĐÚNG phép so sánh của bản int[] (đây là thứ quyết định tính ổn định)
    public static class StabilityAlgos
    {
        private static void Swap(Student[] a, int i, int j)
        {
            Student t = a[i]; a[i] = a[j]; a[j] = t;
        }
        // ---- Selection: so sánh "<", đổi chỗ a[i] với a[min] ----
        public static void Selection(Student[] a)
        {
            for (int i = 0; i < a.Length - 1; i++)
            {
                int min = i;
                for (int j = i + 1; j < a.Length; j++)
                    if (a[j].Score < a[min].Score) min = j;
                if (min != i) Swap(a, i, min);
            }
        }
        // ---- Insertion: so sánh ">" nghiêm ngặt, gặp số bằng thì DỪNG ----
        public static void Insertion(Student[] a)
        {
            for (int i = 1; i < a.Length; i++)
            {
                Student x = a[i];
                int j = i - 1;
                while (j >= 0 && a[j].Score > x.Score)
                {
                    a[j + 1] = a[j];
                    j--;
                }
                a[j + 1] = x;
            }
        }
        // ---- Merge: so sánh "<=", bằng nhau thì lấy bên TRÁI trước ----
        public static void Merge(Student[] a)
        {
            if (a.Length < 2) return;
            MergeRec(a, new Student[a.Length], 0, a.Length - 1);
        }
        private static void MergeRec(Student[] a, Student[] temp, int left, int right)
        {
            if (left >= right) return;
            int mid = left + (right - left) / 2;
            MergeRec(a, temp, left, mid);
            MergeRec(a, temp, mid + 1, right);

            int i = left, j = mid + 1, k = left;
            while (i <= mid && j <= right)
            {
                if (a[i].Score <= a[j].Score) temp[k++] = a[i++];
                else temp[k++] = a[j++];
            }
            while (i <= mid) temp[k++] = a[i++];
            while (j <= right) temp[k++] = a[j++];
            for (int t = left; t <= right; t++) a[t] = temp[t];
        }
        // ---- Quick: phân hoạch Lomuto, pivot = phần tử cuối ----
        private static int PartitionLast(Student[] a, int lo, int hi)
        {
            int pivot = a[hi].Score;
            int i = lo;
            for (int j = lo; j < hi; j++)
                if (a[j].Score < pivot)
                {
                    Swap(a, i, j);
                    i++;
                }
            Swap(a, i, hi);
            return i;
        }
        // Phương án 1: pivot cuối + đệ quy
        public static void QuickLast(Student[] a)
        {
            QuickLastRec(a, 0, a.Length - 1);
        }

        private static void QuickLastRec(Student[] a, int lo, int hi)
        {
            if (lo >= hi) return;
            int p = PartitionLast(a, lo, hi);
            QuickLastRec(a, lo, p - 1);
            QuickLastRec(a, p + 1, hi);
        }
        // Phương án 2: pivot ngẫu nhiên + Stack
        public static void QuickRandom(Student[] a, int seed = 12345)
        {
            if (a.Length < 2) return;
            Random rnd = new Random(seed);
            Stack<(int lo, int hi)> stack = new Stack<(int lo, int hi)>();
            stack.Push((0, a.Length - 1));
            while (stack.Count > 0)
            {
                var (lo, hi) = stack.Pop();
                if (lo >= hi) continue;
                Swap(a, rnd.Next(lo, hi + 1), hi);
                int p = PartitionLast(a, lo, hi);
                if (p - lo > hi - p)
                {
                    stack.Push((lo, p - 1));
                    stack.Push((p + 1, hi));
                }
                else
                {
                    stack.Push((p + 1, hi));
                    stack.Push((lo, p - 1));
                }
            }
        }
    }
    public static class StabilityTest
    {
        // (tên, hàm sắp xếp, lý thuyết nói thuật toán này có ổn định không)
        private static readonly List<(string Name, Action<Student[]> Run, bool StableByTheory)> Algos = new()
        {
            ("Selection", a => StabilityAlgos.Selection(a),   false),
            ("Insertion", a => StabilityAlgos.Insertion(a),   true),
            ("Merge",     a => StabilityAlgos.Merge(a),       true),
            ("QuickPA1",  a => StabilityAlgos.QuickLast(a),   false),
            ("QuickPA2",  a => StabilityAlgos.QuickRandom(a), false),
        };
        // Đã sắp xếp đúng thứ tự điểm chưa?
        private static bool IsSortedByScore(Student[] a)
        {
            for (int i = 1; i < a.Length; i++)
                if (a[i - 1].Score > a[i].Score) return false;
            return true;
        }
        // Đếm số cặp ĐỨNG CẠNH NHAU, cùng điểm, nhưng bị đảo thứ tự ban đầu
        private static int CountBrokenPairs(Student[] a)
        {
            int count = 0;
            for (int i = 1; i < a.Length; i++)
                if (a[i - 1].Score == a[i].Score && a[i - 1].Order > a[i].Order)
                    count++;
            return count;
        } 
        private static Student[] MakeStudents(int n, int distinctScores, int seed)
        {
            Random rnd = new Random(seed);
            Student[] a = new Student[n];
            for (int i = 0; i < n; i++)
                a[i] = new Student("SV" + i, rnd.Next(0, distinctScores), i);
            return a;
        }
        public static void RunAll()
        {
            // ================= PHẦN 1: ví dụ nhỏ =================
            Console.WriteLine("=== PHẦN 1: ví dụ nhỏ (sắp xếp theo điểm tăng dần) ===");
            Student[] small =
            {
                new Student("An", 8, 0), new Student("Bình", 9, 1), new Student("Chi", 8, 2),
                new Student("Dũng", 7, 3), new Student("Em", 9, 4)
            };
            Console.WriteLine("Ban đầu".PadRight(11) + ": " + string.Join(" ", small));
            foreach (var (name, run, _) in Algos)
            {
                Student[] work = (Student[])small.Clone();
                run(work);
                int broken = CountBrokenPairs(work);
                Console.WriteLine(name.PadRight(11) + ": " + string.Join(" ", work)
                    + "  -> " + (broken == 0 ? "ổn định" : "KHÔNG ỔN ĐỊNH (" + broken + " cặp bị đảo)"));
            }
            // ================= PHẦN 2: dữ liệu lớn =================
            const int Rounds = 5;
            Console.WriteLine();
            Console.WriteLine("=== PHẦN 2: n = 1000, 10 mức điểm, " + Rounds + " bộ dữ liệu ===");
            Console.WriteLine("Thuật toán".PadRight(12) + "Sắp xếp".PadRight(11)
                + "Cặp bị đảo".PadRight(12) + "Thực nghiệm".PadRight(15)
                + "Lý thuyết".PadRight(16) + "Đối chiếu");
            Console.WriteLine(new string('-', 80));
            foreach (var (name, run, stableByTheory) in Algos)
            {
                bool allSorted = true;
                int totalBroken = 0;
                for (int seed = 1; seed <= Rounds; seed++)
                {
                    Student[] work = MakeStudents(1000, 10, seed);
                    run(work);
                    if (!IsSortedByScore(work)) allSorted = false;
                    totalBroken += CountBrokenPairs(work);
                }
                string empirical = totalBroken == 0 ? "Ổn định" : "Không ổn định";
                string theory = stableByTheory ? "Ổn định" : "Không ổn định";
                bool match = stableByTheory ? totalBroken == 0 : totalBroken > 0;

                Console.WriteLine(name.PadRight(12)
                    + (allSorted ? "ĐÚNG" : "SAI").PadRight(11)
                    + totalBroken.ToString().PadRight(12)
                    + empirical.PadRight(15)
                    + theory.PadRight(16)
                    + (match ? "KHỚP" : "CHƯA KHỚP"));
            }
        }
    }
}

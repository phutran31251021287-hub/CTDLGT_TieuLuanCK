using System;
using System.Collections.Generic;
using System.Linq;

namespace SortingComparison
{
    // Kiểm tra tính ổn định của các hàm sắp xếp có sẵn trong .NET bằng bản ghi (Tên, Điểm).
    // Ổn định = hai bản ghi cùng điểm vẫn giữ thứ tự ban đầu.
    /*public class Student
    {
        public string Name = "";
        public int Score;
        public int Order;      // thứ tự ban đầu, dùng để kiểm tra
    }

    public static class StabilityDemo
    {
        // Đếm số cặp liền kề cùng điểm mà thứ tự ban đầu bị đảo (0 = ổn định)
        static int CountBroken(Student[] a)
        {
            int broken = 0;
            for (int i = 1; i < a.Length; i++)
                if (a[i].Score == a[i - 1].Score && a[i].Order < a[i - 1].Order)
                    broken++;
            return broken;
        }

        static Student[] MakeData(int n)
        {
            Random rnd = new Random(12345);
            Student[] a = new Student[n];
            for (int i = 0; i < n; i++)
                a[i] = new Student { Name = "SV" + i, Score = rnd.Next(0, 10), Order = i };  // điểm 0..9: rất nhiều trùng
            return a;
        }

        public static void Run(int n = 1000)
        {
            Console.WriteLine("Ví dụ bài giảng (An 8, Bình 7, Chi 8, Dũng 7), sắp theo điểm tăng dần:");
            string[] names = { "An", "Bình", "Chi", "Dũng" };
            int[] scores = { 8, 7, 8, 7 };
            Student[] demo = new Student[4];
            for (int i = 0; i < 4; i++)
                demo[i] = new Student { Name = names[i], Score = scores[i], Order = i };
            Console.WriteLine("  OrderBy (ổn định): "
                + string.Join(", ", demo.OrderBy(s => s.Score).Select(s => s.Name + " " + s.Score)));
            Console.WriteLine("  Kết quả ổn định giữ Bình trước Dũng, An trước Chi.");
            Console.WriteLine();

            Console.WriteLine("Thử với " + n + " bản ghi, điểm 0..9 (số cặp cùng điểm bị đảo thứ tự, 0 = ổn định):");

            Student[] a1 = MakeData(n);
            Array.Sort(a1, (x, y) => x.Score.CompareTo(y.Score));
            Console.WriteLine("  Array.Sort : " + CountBroken(a1) + (CountBroken(a1) == 0 ? "  -> ổn định" : "  -> KHÔNG ổn định"));

            List<Student> list = MakeData(n).ToList();
            list.Sort((x, y) => x.Score.CompareTo(y.Score));
            int b2 = CountBroken(list.ToArray());
            Console.WriteLine("  List.Sort  : " + b2 + (b2 == 0 ? "  -> ổn định" : "  -> KHÔNG ổn định"));

            Student[] a3 = MakeData(n).OrderBy(s => s.Score).ToArray();
            int b3 = CountBroken(a3);
            Console.WriteLine("  OrderBy    : " + b3 + (b3 == 0 ? "  -> ổn định" : "  -> KHÔNG ổn định"));
        }
    }*/
}
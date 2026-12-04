using System;
using System.Linq;
using SortingComparison;
Console.OutputEncoding = System.Text.Encoding.UTF8;
// Data generate
/*foreach (DataType t in Enum.GetValues(typeof(DataType)))
{
    int[] a = DataGenerator.Generate(t, 20);
    Console.WriteLine(t.ToString().PadRight(15) + ": " + string.Join(", ", a));
}
int[] x = DataGenerator.Generate(DataType.Random, 1000, 1);
int[] y = DataGenerator.Generate(DataType.Random, 1000, 1);
Console.WriteLine("Cùng seed cho cùng dữ liệu: " + x.SequenceEqual(y));*/

// Merge Sort
// Test 1: ví dụ chạy tay trong giảng giải
/*int[] demo = { 6, 5, 3, 1, 8, 7, 2, 4 };
MergeSortAlgo.Sort(demo);
Console.WriteLine("Demo: " + string.Join(", ", demo));
Console.WriteLine();
// Test 2: kết quả phải giống Array.Sort trên cả 5 dạng dữ liệu
foreach (DataType t in Enum.GetValues(typeof(DataType)))
{
    int[] a = DataGenerator.Generate(t, 1000);
    int[] expected = (int[])a.Clone();
    Array.Sort(expected);                         
    MergeSortAlgo.Sort(a);
    bool ok = a.SequenceEqual(expected);
    Console.WriteLine(t.ToString().PadRight(15) + ": " + (ok ? "ĐÚNG" : "SAI")
        + " So sánh = " + MergeSortAlgo.Comparisons
        + " Ghi = " + MergeSortAlgo.Moves);
}
Console.WriteLine();
// Test 3: trường hợp biên
int[] empty = new int[0];
MergeSortAlgo.Sort(empty);
Console.WriteLine("Mảng rỗng: không lỗi");
int[] one = { 42 };
MergeSortAlgo.Sort(one);
Console.WriteLine("1 phần tử: " + one[0]);
int[] allSame = { 5, 5, 5, 5, 5 };
MergeSortAlgo.Sort(allSame);
Console.WriteLine("Toàn bằng nhau: " + string.Join(", ", allSame));
Console.WriteLine("So sánh= " + MergeSortAlgo.Comparisons + " Ghi= " + MergeSortAlgo.Moves);*/

//Quick Sort
// Test 1: ví dụ chạy tay
/*int[] qDemo1 = { 6, 5, 3, 1, 8, 7, 2, 4 };
QuickSortAlgo.SortLast(qDemo1);
Console.WriteLine("PA1 demo: " + string.Join(", ", qDemo1)
    + " | so sánh = " + QuickSortAlgo.Comparisons
    + " | đổi chỗ = " + QuickSortAlgo.Moves);
int[] qDemo2 = { 6, 5, 3, 1, 8, 7, 2, 4 };
QuickSortAlgo.SortRandomStack(qDemo2);
Console.WriteLine("PA2 demo: " + string.Join(", ", qDemo2));
// Test 2: đối chiếu Array.Sort trên 5 dạng dữ liệu (n = 1000)
foreach (DataType qt in Enum.GetValues(typeof(DataType)))
{
    int[] qSrc = DataGenerator.Generate(qt, 1000);
    int[] qExp = (int[])qSrc.Clone();
    Array.Sort(qExp);
    int[] qA1 = (int[])qSrc.Clone();
    QuickSortAlgo.SortLast(qA1);
    bool qOk1 = qA1.SequenceEqual(qExp);
    long qC1 = QuickSortAlgo.Comparisons;
    int[] qA2 = (int[])qSrc.Clone();
    QuickSortAlgo.SortRandomStack(qA2);
    bool qOk2 = qA2.SequenceEqual(qExp);
    long qC2 = QuickSortAlgo.Comparisons;
    Console.WriteLine(qt.ToString().PadRight(15)
        + ": PA1 " + (qOk1 ? "ĐÚNG" : "SAI") + " so sánh=" + qC1
        + " | PA2 " + (qOk2 ? "ĐÚNG" : "SAI") + " so sánh=" + qC2);
}
// Test 3: trường hợp biên
int[] qEmpty = new int[0];
QuickSortAlgo.SortLast(qEmpty);
QuickSortAlgo.SortRandomStack(qEmpty);
Console.WriteLine("Mảng rỗng: không lỗi");
int[] qOne = { 42 };
QuickSortAlgo.SortLast(qOne);
QuickSortAlgo.SortRandomStack(qOne);
Console.WriteLine("1 phần tử: " + qOne[0]);
int[] qSame = { 5, 5, 5, 5, 5 };
QuickSortAlgo.SortLast(qSame);
Console.WriteLine("Toàn bằng nhau PA1: " + string.Join(", ", qSame));
// Test 4: PA2 với n lớn, dữ liệu giảm dần
int[] qBig = DataGenerator.Generate(DataType.Descending, 100000);
QuickSortAlgo.SortRandomStack(qBig);
bool qOkBig = qBig.SequenceEqual(DataGenerator.Generate(DataType.Ascending, 100000));
Console.WriteLine("PA2, n = 100000, giảm dần: " + (qOkBig ? "ĐÚNG" : "SAI")
    + " | so sánh = " + QuickSortAlgo.Comparisons);
// Test 5: PA1 trên dữ liệu xấu, chạy trong luồng có stack lớn
int[] qBad = DataGenerator.Generate(DataType.Ascending, 20000);
long qBadCmp = 0;
QuickSortAlgo.RunWithBigStack(() =>
{
    QuickSortAlgo.SortLast(qBad);
    qBadCmp = QuickSortAlgo.Comparisons;
});
Console.WriteLine("PA1, n = 20000, đã sắp xếp: so sánh = " + qBadCmp
    + " (lý thuyết n(n-1)/2 = " + (20000L * 19999 / 2) + ")");*/
//TestRunner.RunAll();
//Console.WriteLine();
//TestRunner.RunFuzz();
StabilityTest.RunAll();
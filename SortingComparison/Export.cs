using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace SortingComparison
{
    // Đọc ketqua.csv (do lớp Benchmark xuất) rồi tạo bảng + biểu đồ để đưa vào báo cáo.
    // Không cần thư viện ngoài: biểu đồ vẽ bằng SVG (văn bản), bảng bằng HTML.
    public static class ReportExporter
    {
        private class Row
        {
            public long TimeUs;
            public long? Comparisons;
        }

        // Tên thuật toán đúng như trong file CSV của Phú
        private static readonly string[] Algs =
        {
            "Selection Sort", "Insertion Sort", "Merge Sort",
            "Quick Sort (pivot cuối)", "Quick Sort (ngẫu nhiên + Stack)", "Array.Sort"
        };
        private static readonly string[] Short =
            { "Selection", "Insertion", "Merge", "Quick PA1", "Quick PA2", "Array.Sort" };
        private static readonly string[] Labels =
            { "Selection", "Insertion", "Merge", "Quick PA1 (chốt cuối)",
              "Quick PA2 (ngẫu nhiên + Stack)", "Array.Sort (tham chiếu)" };
        private static readonly string[] Colors =
            { "#D55E00", "#E69F00", "#0072B2", "#009E73", "#CC79A7", "#555555" };
        private static readonly string[] Types =
            { "Random", "Ascending", "Descending", "NearlySorted", "ManyDuplicates" };
        private static readonly string[] TypeNames =
            { "Ngẫu nhiên", "Tăng dần", "Giảm dần", "Gần như đã sắp xếp", "Nhiều giá trị trùng" };
        private static readonly string[] TypeLines =
            { "Ngẫu|nhiên", "Tăng|dần", "Giảm|dần", "Gần như|sắp xếp", "Nhiều giá|trị trùng" };
        private static readonly int[] Sizes = { 1000, 10000, 100000 };

        private static readonly Dictionary<(string alg, string type, int n), Row> Data = new();

        // ---------- Đọc CSV ----------
        private static void Load(string csvPath)
        {
            Data.Clear();
            foreach (string raw in File.ReadLines(csvPath, Encoding.UTF8))
            {
                string line = raw.Trim().TrimStart('\uFEFF');
                if (line.Length == 0) continue;
                if (line.StartsWith("sep=", StringComparison.Ordinal)) continue;        // dòng "sep=,"
                if (line.StartsWith("algorithm,", StringComparison.Ordinal)) continue;  // dòng tiêu đề

                string[] p = line.Split(',');   // algorithm,data_type,n,time_us,comparisons,moves
                if (p.Length < 5) continue;

                Row r = new Row();
                r.TimeUs = long.Parse(p[3], CultureInfo.InvariantCulture);
                if (p[4].Length > 0) r.Comparisons = long.Parse(p[4], CultureInfo.InvariantCulture);
                Data[(p[0], p[1], int.Parse(p[2], CultureInfo.InvariantCulture))] = r;
            }
        }

        private static double? GetTimeMs(string alg, string type, int n)
        {
            if (Data.TryGetValue((alg, type, n), out Row r)) return r.TimeUs / 1000.0;
            return null;
        }

        private static double? GetCmp(string alg, string type, int n)
        {
            if (Data.TryGetValue((alg, type, n), out Row r) && r.Comparisons.HasValue)
                return r.Comparisons.Value;
            return null;
        }

        // ---------- Định dạng số kiểu Việt Nam: 1.234,567 ----------
        private static string Vn(string s) => s.Replace(',', '#').Replace('.', ',').Replace('#', '.');
        private static string FmtMs(double ms) => Vn(ms.ToString("N3", CultureInfo.InvariantCulture));
        private static string FmtInt(double v) => Vn(v.ToString("N0", CultureInfo.InvariantCulture));
        private static string F(double v) => v.ToString("0.##", CultureInfo.InvariantCulture); // tọa độ SVG

        // ---------- Bảng HTML ----------
        private static string TimeTable(int n, string caption)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("<p><b>" + caption + "</b></p>");
            sb.AppendLine("<table>");
            sb.Append("<tr><th>Dạng dữ liệu</th>");
            foreach (string s in Short) sb.Append("<th>" + s + "</th>");
            sb.AppendLine("</tr>");
            for (int t = 0; t < Types.Length; t++)
            {
                sb.Append("<tr><td>" + TypeNames[t] + "</td>");
                for (int a = 0; a < Algs.Length; a++)
                {
                    double? v = GetTimeMs(Algs[a], Types[t], n);
                    sb.Append("<td>" + (v.HasValue ? FmtMs(v.Value) : "—") + "</td>");
                }
                sb.AppendLine("</tr>");
            }
            sb.AppendLine("</table>");
            return sb.ToString();
        }

        // ---------- Vẽ biểu đồ SVG (trục logarit) ----------
        // Độ cao (pixel) của giá trị v trên trục log từ min đến max; 0 ở đáy, size ở đỉnh
        private static double LogPos(double v, double min, double max, double size)
        {
            double t = (Math.Log10(Math.Max(v, min)) - Math.Log10(min)) / (Math.Log10(max) - Math.Log10(min));
            return t * size;
        }

        private static void YAxis(StringBuilder sb, double left, double top, double pw, double ph,
                                  double yMin, double yMax, string yLabel)
        {
            int e0 = (int)Math.Round(Math.Log10(yMin));
            int e1 = (int)Math.Round(Math.Log10(yMax));
            for (int e = e0; e <= e1; e++)
            {
                double v = Math.Pow(10, e);
                double y = top + ph - LogPos(v, yMin, yMax, ph);
                string txt = v >= 1 ? FmtInt(v) : Vn(v.ToString("0.####", CultureInfo.InvariantCulture));
                sb.AppendLine($"<line x1=\"{F(left)}\" y1=\"{F(y)}\" x2=\"{F(left + pw)}\" y2=\"{F(y)}\" stroke=\"#ddd\" stroke-dasharray=\"2 3\"/>");
                sb.AppendLine($"<text x=\"{F(left - 8)}\" y=\"{F(y + 4)}\" text-anchor=\"end\" font-size=\"12\">{txt}</text>");
            }
            double lx = left - 92, ly = top + ph / 2;
            sb.AppendLine($"<text x=\"{F(lx)}\" y=\"{F(ly)}\" text-anchor=\"middle\" font-size=\"13\" transform=\"rotate(-90 {F(lx)} {F(ly)})\">{yLabel}</text>");
            sb.AppendLine($"<line x1=\"{F(left)}\" y1=\"{F(top)}\" x2=\"{F(left)}\" y2=\"{F(top + ph)}\" stroke=\"#333\"/>");
            sb.AppendLine($"<line x1=\"{F(left)}\" y1=\"{F(top + ph)}\" x2=\"{F(left + pw)}\" y2=\"{F(top + ph)}\" stroke=\"#333\"/>");
        }

        // Biểu đồ đường: thời gian hoặc số phép so sánh theo n (dữ liệu ngẫu nhiên)
        private static void LineChart(StringBuilder sb, double ox, double oy, string title, string yLabel,
                                      bool useTime, double yMin, double yMax)
        {
            double left = ox + 105, top = oy + 40, pw = 400, ph = 280;
            sb.AppendLine($"<text x=\"{F(ox + 10)}\" y=\"{F(oy + 22)}\" font-size=\"15\" font-weight=\"bold\">{title}</text>");
            YAxis(sb, left, top, pw, ph, yMin, yMax, yLabel);

            double x0 = 2.8, x1 = 5.2;     // trục x logarit: 10^2,8 đến 10^5,2 (chừa lề hai bên)
            foreach (int n in Sizes)
            {
                double x = left + (Math.Log10(n) - x0) / (x1 - x0) * pw;
                sb.AppendLine($"<line x1=\"{F(x)}\" y1=\"{F(top)}\" x2=\"{F(x)}\" y2=\"{F(top + ph)}\" stroke=\"#eee\"/>");
                sb.AppendLine($"<text x=\"{F(x)}\" y=\"{F(top + ph + 18)}\" text-anchor=\"middle\" font-size=\"12\">{FmtInt(n)}</text>");
            }
            sb.AppendLine($"<text x=\"{F(left + pw / 2)}\" y=\"{F(top + ph + 42)}\" text-anchor=\"middle\" font-size=\"13\">Số phần tử n</text>");

            for (int a = 0; a < Algs.Length; a++)
            {
                if (!useTime && a == 5) continue;      // Array.Sort không đếm số phép so sánh
                List<string> pts = new List<string>();
                foreach (int n in Sizes)
                {
                    double? v = useTime ? GetTimeMs(Algs[a], "Random", n) : GetCmp(Algs[a], "Random", n);
                    if (!v.HasValue) continue;         // tổ hợp bị bỏ qua: không có điểm
                    double x = left + (Math.Log10(n) - x0) / (x1 - x0) * pw;
                    double y = top + ph - LogPos(v.Value, yMin, yMax, ph);
                    pts.Add(F(x) + "," + F(y));
                }
                string dash = a == 5 ? " stroke-dasharray=\"7 4\"" : "";
                sb.AppendLine("<polyline points=\"" + string.Join(" ", pts) + "\" fill=\"none\" stroke=\"" + Colors[a] + "\" stroke-width=\"2.5\"" + dash + "/>");
                foreach (string p in pts)
                {
                    string[] xy = p.Split(',');
                    sb.AppendLine("<circle cx=\"" + xy[0] + "\" cy=\"" + xy[1] + "\" r=\"4.5\" fill=\"" + Colors[a] + "\"/>");
                }
            }
        }

        // Biểu đồ cột nhóm: theo 5 dạng dữ liệu ở một giá trị n
        private static void BarChart(StringBuilder sb, double ox, double oy, string title, string yLabel,
                                     bool useTime, double yMin, double yMax, int n)
        {
            double left = ox + 105, top = oy + 40, pw = 400, ph = 280;
            sb.AppendLine($"<text x=\"{F(ox + 10)}\" y=\"{F(oy + 22)}\" font-size=\"15\" font-weight=\"bold\">{title}</text>");
            YAxis(sb, left, top, pw, ph, yMin, yMax, yLabel);

            int algCount = useTime ? 6 : 5;
            double groupW = pw / Types.Length;
            double barW = groupW * 0.84 / algCount;
            for (int t = 0; t < Types.Length; t++)
            {
                double gx = left + t * groupW + groupW * 0.08;
                for (int a = 0; a < algCount; a++)
                {
                    double? v = useTime ? GetTimeMs(Algs[a], Types[t], n) : GetCmp(Algs[a], Types[t], n);
                    if (!v.HasValue) continue;
                    double h = LogPos(v.Value, yMin, yMax, ph);
                    sb.AppendLine($"<rect x=\"{F(gx + a * barW)}\" y=\"{F(top + ph - h)}\" width=\"{F(barW - 1)}\" height=\"{F(h)}\" fill=\"{Colors[a]}\"/>");
                }
                string[] ln = TypeLines[t].Split('|');
                double cx = left + t * groupW + groupW / 2;
                sb.AppendLine($"<text x=\"{F(cx)}\" y=\"{F(top + ph + 18)}\" text-anchor=\"middle\" font-size=\"12\">{ln[0]}</text>");
                sb.AppendLine($"<text x=\"{F(cx)}\" y=\"{F(top + ph + 33)}\" text-anchor=\"middle\" font-size=\"12\">{ln[1]}</text>");
            }
        }

        private static void Legend(StringBuilder sb, double x, double y)
        {
            for (int a = 0; a < Labels.Length; a++)
            {
                double lx = x + (a % 3) * 330, ly = y + (a / 3) * 22;
                sb.AppendLine($"<rect x=\"{F(lx)}\" y=\"{F(ly - 11)}\" width=\"14\" height=\"14\" fill=\"{Colors[a]}\"/>");
                sb.AppendLine($"<text x=\"{F(lx + 20)}\" y=\"{F(ly)}\" font-size=\"13\">{Labels[a]}</text>");
            }
        }

        private static string Figure41()      // Hình 4.1: tăng trưởng theo n
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"1100\" height=\"460\" viewBox=\"0 0 1100 460\" font-family=\"Arial, sans-serif\">");
            sb.AppendLine("<rect width=\"1100\" height=\"460\" fill=\"white\"/>");
            LineChart(sb, 0, 0, "(a) Thời gian chạy", "Thời gian (ms)", true, 0.01, 1000);
            LineChart(sb, 550, 0, "(b) Số phép so sánh", "Số phép so sánh", false, 1000, 100000000);
            Legend(sb, 60, 395);
            sb.AppendLine("</svg>");
            return sb.ToString();
        }

        private static string Figure42()      // Hình 4.2: theo dạng dữ liệu, n = 10.000
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"1100\" height=\"460\" viewBox=\"0 0 1100 460\" font-family=\"Arial, sans-serif\">");
            sb.AppendLine("<rect width=\"1100\" height=\"460\" fill=\"white\"/>");
            BarChart(sb, 0, 0, "(a) Thời gian chạy, n = 10.000", "Thời gian (ms)", true, 0.01, 1000, 10000);
            BarChart(sb, 550, 0, "(b) Số phép so sánh, n = 10.000", "Số phép so sánh", false, 1000, 100000000, 10000);
            Legend(sb, 60, 395);
            sb.AppendLine("</svg>");
            return sb.ToString();
        }

        // ---------- Hàm chính ----------
        public static void Run(string csvPath = "ketqua.csv", string outDir = "bao_cao")
        {
            if (!File.Exists(csvPath))
            {
                Console.WriteLine("Không tìm thấy file: " + Path.GetFullPath(csvPath));
                return;
            }
            Load(csvPath);
            Directory.CreateDirectory(outDir);

            string fig1 = Figure41(), fig2 = Figure42();
            UTF8Encoding utf8 = new UTF8Encoding(false);
            string xmlHead = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n";
            File.WriteAllText(Path.Combine(outDir, "hinh_4_1.svg"), xmlHead + fig1, utf8);
            File.WriteAllText(Path.Combine(outDir, "hinh_4_2.svg"), xmlHead + fig2, utf8);

            StringBuilder html = new StringBuilder();
            html.AppendLine("<!DOCTYPE html><html lang=\"vi\"><head><meta charset=\"utf-8\"><title>Kết quả thực nghiệm</title>");
            html.AppendLine("<style>body{font-family:Arial,sans-serif;margin:24px} table{border-collapse:collapse;margin-bottom:24px} " +
                            "th,td{border:1px solid #888;padding:4px 10px;text-align:right} th{background:#eee} " +
                            "td:first-child,th:first-child{text-align:left}</style></head><body>");
            html.AppendLine("<h2>Kết quả thực nghiệm</h2>");
            html.AppendLine(TimeTable(10000, "Bảng 4.1. Thời gian chạy ở n = 10.000 (ms)"));
            html.AppendLine(TimeTable(100000, "Bảng 4.2. Thời gian chạy ở n = 100.000 (ms); dấu — là tổ hợp bị bỏ qua vì quá chậm"));
            html.AppendLine("<p><b>Hình 4.1.</b> Thời gian chạy (a) và số phép so sánh (b) theo n trên dữ liệu ngẫu nhiên (thang logarit hai trục).</p>");
            html.AppendLine(fig1);
            html.AppendLine("<p><b>Hình 4.2.</b> Thời gian chạy (a) và số phép so sánh (b) ở n = 10.000 theo dạng dữ liệu (thang logarit trục dọc).</p>");
            html.AppendLine(fig2);
            html.AppendLine("</body></html>");

            string htmlPath = Path.Combine(outDir, "ket_qua.html");
            File.WriteAllText(htmlPath, html.ToString(), utf8);
            Console.WriteLine("Đã tạo: " + Path.GetFullPath(htmlPath));
        }
    }
}
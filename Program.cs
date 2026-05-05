using System;
using System.Collections.Generic;
using System.Linq;

namespace StatisticsAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. البيانات المطلوبة
            int[] data = { 115, 182, 191, 31, 196, 1099, 5, 172, 10, 179,
                           83, 21, 20, 21, 186, 177, 195, 193, 188, 199,
                           62, 109, 105, 183, 110 };
            List<double> values = data.Select(x => (double)x).ToList();
            values.Sort(); // الترتيب ضروري للوسيط والربيعيات

            int n = values.Count;

            // 2. دوال مساعدة
            double Mean(List<double> list) => list.Average();

            double Median(List<double> list)
            {
                int count = list.Count;
                if (count % 2 == 0)
                    return (list[count / 2 - 1] + list[count / 2]) / 2;
                else
                    return list[count / 2];
            }

            List<double> GetModes(List<double> list)
            {
                var freq = list.GroupBy(x => x).ToDictionary(g => g.Key, g => g.Count());
                int maxFreq = freq.Values.Max();
                return freq.Where(kv => kv.Value == maxFreq).Select(kv => kv.Key).ToList();
            }

            double Variance(List<double> list, double mean)
            {
                return list.Sum(x => Math.Pow(x - mean, 2)) / list.Count;
            }

            double Percentile(List<double> list, double p) // p من 0 إلى 100
            {
                double index = (p / 100.0) * (list.Count - 1);
                int lower = (int)Math.Floor(index);
                int upper = (int)Math.Ceiling(index);
                if (lower == upper) return list[lower];
                return list[lower] + (index - lower) * (list[upper] - list[lower]);
            }

            // 3. الحسابات
            double mean = Mean(values);
            var modes = GetModes(values);
            double median = Median(values);
            double variance = Variance(values, mean);
            double stdDev = Math.Sqrt(variance);
            double range = values.Max() - values.Min();
            double p20 = Percentile(values, 20);
            double p50 = Percentile(values, 50); // أو median
            double q1 = Percentile(values, 25);
            double q3 = Percentile(values, 75);
            double iqr = q3 - q1;
            // "Summation of divisions" - assumed sum of (x - mean)
            double sumOfDeviations = values.Sum(x => x - mean);

            // 4. طباعة النتائج
            Console.WriteLine("===== Part 1: Statistics =====");
            Console.WriteLine($"Mean                  : {mean:F4}");
            Console.WriteLine($"Mode(s)               : {string.Join(", ", modes)}");
            Console.WriteLine($"Median                : {median:F4}");
            Console.WriteLine($"Variance              : {variance:F4}");
            Console.WriteLine($"P20                   : {p20:F4}");
            Console.WriteLine($"P50                   : {p50:F4}");
            Console.WriteLine($"Third Quartile (Q3)   : {q3:F4}");
            Console.WriteLine($"Second Quartile (Q2)  : {median:F4}");
            Console.WriteLine($"Range                 : {range:F4}");
            Console.WriteLine($"Interquartile Range   : {iqr:F4}");
            Console.WriteLine($"Standard Deviation    : {stdDev:F4}");
            Console.WriteLine($"Sum of Deviations     : {sumOfDeviations:F4}");

            // 5. الجزء الثاني - اكتشاف Outlier
            Console.WriteLine("\n===== Part 2: Outlier Check =====");
            double lowerBound = q1 - 1.5 * iqr;
            double upperBound = q3 + 1.5 * iqr;

            Console.WriteLine($"Lower bound (Q1 - 1.5*IQR): {lowerBound:F4}");
            Console.WriteLine($"Upper bound (Q3 + 1.5*IQR): {upperBound:F4}");
            Console.WriteLine("\nChecking each number:");
            foreach (double val in values)
            {
                bool isOutlier = (val < lowerBound || val > upperBound);
                Console.WriteLine($"{val,6:F0} -> {(isOutlier ? "Outlier" : "Not outlier")}");
            }

            // 6. إدخال رقم للفحص (اختياري)
            Console.Write("\nEnter any number to check if outlier: ");
            if (double.TryParse(Console.ReadLine(), out double userVal))
            {
                bool isOut = (userVal < lowerBound || userVal > upperBound);
                Console.WriteLine($"{userVal} is {(isOut ? "an Outlier" : "NOT an outlier")}");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}

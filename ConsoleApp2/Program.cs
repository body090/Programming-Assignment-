using System;
using System.Collections.Generic;
using System.Linq;

class StatisticsProgram
{
    static void Main()
    {
        // Input data from the assignment
        double[] data = { 115, 182, 191, 31, 196, 1099, 5, 172, 10, 179, 83, 21, 20, 21, 186, 177, 195, 193, 188, 199, 62, 109, 105, 183, 110 };

        // Sorting is required for Median, Percentiles, and Quartiles
        Array.Sort(data);
        int n = data.Length;

        // 1. Basic Statistics Calculations
        double mean = data.Average();
        double median = GetMedian(data);
        double mode = data.GroupBy(x => x).OrderByDescending(g => g.Count()).First().Key;
        double range = data.Max() - data.Min();

        // 2. Variance and Standard Deviation
        double sumOfSquares = data.Select(val => Math.Pow(val - mean, 2)).Sum();
        double variance = sumOfSquares / n;
        double stdDev = Math.Sqrt(variance);

        // 3. Percentiles and Quartiles
        double p20 = GetPercentile(data, 20);
        double p50 = GetPercentile(data, 50);
        double q1 = GetPercentile(data, 25);
        double q2 = p50;
        double q3 = GetPercentile(data, 75);
        double iqr = q3 - q1;

        // 4. Output Results for Assignment 1
        Console.WriteLine("--- Assignment 1: Statistical Results ---");
        Console.WriteLine($"(i)    Mean: {mean:F2}");
        Console.WriteLine($"(ii)   Mode: {mode}");
        Console.WriteLine($"(iii)  Median: {median}");
        Console.WriteLine($"(iv)   Variance: {variance:F2}");
        Console.WriteLine($"(v)    P20: {p20}");
        Console.WriteLine($"(vi)   P50: {p50}");
        Console.WriteLine($"(vii)  Third Quartile: {q3}");
        Console.WriteLine($"(viii) Second Quartile: {q2}");
        Console.WriteLine($"(ix)   Third Quartile: {q3}"); // Repeated as per instructions
        Console.WriteLine($"(x)    Range: {range}");
        Console.WriteLine($"(xi)   Interquartile Range: {iqr}");
        Console.WriteLine($"(xii)  Standard Deviation: {stdDev:F2}");
        Console.WriteLine($"(xiii) Summation of Deviations: {data.Sum(x => x - mean):F2}");

        // 5. Assignment 2: Outlier Detection
        Console.WriteLine("\n--- Assignment 2: Outlier Check ---");
        double lowerBound = q1 - 1.5 * iqr;
        double upperBound = q3 + 1.5 * iqr;

        Console.WriteLine($"Lower Bound: {lowerBound:F2}");
        Console.WriteLine($"Upper Bound: {upperBound:F2}\n");

        foreach (var val in data)
        {
            bool isOutlier = val < lowerBound || val > upperBound;
            string status = isOutlier ? "OUTLIER" : "Normal";
            Console.WriteLine($"Value: {val,5} -> Status: {status}");
        }
    }

    // Helper method to calculate Median
    static double GetMedian(double[] sortedData)
    {
        int size = sortedData.Length;
        int mid = size / 2;
        if (size % 2 != 0)
            return sortedData[mid];
        return (sortedData[mid - 1] + sortedData[mid]) / 2.0;
    }

    // Helper method to calculate any Percentile
    static double GetPercentile(double[] sortedData, double percentile)
    {
        int n = sortedData.Length;
        double index = (percentile / 100.0) * (n - 1);
        int low = (int)Math.Floor(index);
        int high = (int)Math.Ceiling(index);
        if (low == high) return sortedData[low];
        return sortedData[low] + (index - low) * (sortedData[high] - sortedData[low]);
    }
}
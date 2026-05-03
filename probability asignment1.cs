using System;
using System.Data;
using System.Linq;

class StatisticalAssignment
{
    static void Main()
    {
        double[] data = { 115, 182, 191, 31, 196, 1099, 5, 172, 10, 179, 83, 21, 20, 21, 186, 177, 195, 193, 188, 199, 62, 109, 105, 183, 110 };
        int n = data.Length;

        for(int i = 0; i<n-1; i++)
        {
            for(int j = 0; j<n-1; j++)
            {
                if (data[j] > data[j + 1])
                {
                    double temp = data[j];
                    data[j] = data[j + 1];
                    data[j + 1] = temp;
                }
            }
        }
        double sum = 0;
        foreach (double x in data) sum += x;
        double mean = sum / n;

        double mode = data[0];
        int maxCount = 0;
        for(int i=0; i<n; i++)
        {
            int count = 0;
            for(int j=0; j<n; j++)
            {
                if (data[j] == data[i]) count++;
            }
            if (count > maxCount)
            {
                maxCount = count;
                mode = data[i];
            }
        }
        double median;
        if (n % 2 == 0) median = (data[n / 2 - 1] + data[n / 2]) / 2.0;
        else median = data[n / 2];

        double sumSqDiff = 0;
        double sumDiff = 0;
        foreach (double x in data)
        {
            sumSqDiff += Math.Pow(x - mean, 2);
            sumSqDiff += (x - mean);
        }
        double variance = sumSqDiff / n;
        double stdDev = Math.Sqrt(variance);

        double p20Rank = 0.20 * (n - 1);
        double p20 = data[(int)p20Rank] + (p20Rank - (int)p20Rank) * (data[(int)p20Rank + 1] - data[(int)p20Rank]);

        double p50Rank = 0.50 * (n - 1);
        double p50 = data[(int)p50Rank] + (p50Rank - (int)p50Rank) * (data[(int)p50Rank + 1] - data[(int)p50Rank]);

        double q2Rank = 0.50 * (n - 1);
        double q2 = data[(int)q2Rank] + (q2Rank - (int)q2Rank) * (data[(int)q2Rank + 1] - data[(int)q2Rank]);

        double q3Rank = 0.75 * (n - 1);
        double q3 = data[(int)q3Rank] + (q3Rank - (int)q3Rank) * (data[(int)q3Rank + 1] - data[(int)q3Rank]);

        double q1Rank = 0.25 * (n - 1);
        double q1 = data[(int)q1Rank] + (q1Rank - (int)q1Rank) * (data[(int)q1Rank + 1] - data[(int)q1Rank]);

        double range = data[n - 1] - data[0];
        double iqr = q3 - q1;

        Console.WriteLine("Mean: " + mean); 
        Console.WriteLine("Mode: " + mode); 
        Console.WriteLine("Median: " + median); 
        Console.WriteLine("Variance: " + variance); 
        Console.WriteLine("P20: " + p20); 
        Console.WriteLine("P50: " + p50); 
        Console.WriteLine("Third Quartile: " + q3); 
        Console.WriteLine("Second Quartile: " + q2);
        Console.WriteLine("Third Quartile: " + q3); 
        Console.WriteLine("Range: " + range); 
        Console.WriteLine("Interquartile Range: " + iqr); 
        Console.WriteLine("Standard Division: " + stdDev);
        Console.WriteLine("Summation of Divisions: " + sumDiff); 
    
}
}
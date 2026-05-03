using System;

class Outlier
{
    static void Main()
    {

        double[] data =
            {115, 182,191,31,
             196, 1099, 5, 172,
             10,179,83,21,
             20,21,186,177,
             195,193,188,199,
             62,109,105,183,
              110};
        int n= data.Length;
        for(int i= 0; i < n - 1; i++)
        {
            for(int j=0; j < n - i - 1; j++)
            {
                if (data[j] > data[j + 1])
                {
                    double temp = data[j];
                    data[j]= data[j + 1];
                    data[j+1]= temp;
                }
            }
        }

        double q1Rank = 0.25 * (n - 1);
        int q1Idx = (int)q1Rank;
        double q1 = data[q1Idx] + (q1Rank - q1Idx) * (data[q1Idx + 1] - data[q1Idx]);

        double q3Rank = 0.75 * (n - 1);
        int q3Idx = (int)q3Rank;
        double q3 = data[q3Idx] + (q3Rank - q3Idx) * (data[q3Idx + 1] - data[q3Idx]);

        double iqr = q3 - q1;

        double lowerBound = q1 - (1.5 * iqr);
        double upperBound = q3 + (1.5 * iqr);

        Console.WriteLine("Lower bound:" + lowerBound);
        Console.WriteLine("Upper bound:" + upperBound);
        Console.WriteLine("\n---Outlier Check---");

        for(int i=0; i<n; i++)
        {
            if (data[i]<lowerBound|| data[i] > upperBound)
            {
                Console.WriteLine(data[i] + " is an outlier");
            }
            else
            {
                Console.WriteLine(data[i] + " is not an outlier");
            }
        }
    }
}
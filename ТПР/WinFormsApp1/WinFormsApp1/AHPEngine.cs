using System;
using System.Collections.Generic;

namespace WinFormsApp1
{
    public class Criterion
    {
        public string Name { get; set; }
        public List<string> SubCriteria { get; set; } = new List<string>();
        public bool HasSubs => SubCriteria.Count > 0;
    }

    public class AHPEngine
    {
        private static readonly double[] RI = { 0, 0, 0.58, 0.90, 1.12, 1.24, 1.32, 1.41, 1.45, 1.49 };

        public static double[] ComputeWeights(double[,] matrix, int n)
        {
            double[] gm = new double[n];
            for (int i = 0; i < n; i++)
            {
                double prod = 1.0;
                for (int j = 0; j < n; j++)
                    prod *= matrix[i, j];
                gm[i] = Math.Pow(prod, 1.0 / n);
            }
            double sum = 0;
            foreach (var v in gm) sum += v;
            double[] w = new double[n];
            for (int i = 0; i < n; i++) w[i] = gm[i] / sum;
            return w;
        }

        public static (double cr, double ci, double lmax) CheckConsistency(double[,] matrix, int n, double[] weights)
        {
            double lmax = 0;
            for (int i = 0; i < n; i++)
            {
                double s = 0;
                for (int j = 0; j < n; j++)
                    s += matrix[i, j] * weights[j];
                lmax += s / weights[i];
            }
            lmax /= n;
            double ci = (lmax - n) / (n - 1);
            double ri = n <= RI.Length ? RI[n - 1] : 1.59;
            double cr = ri == 0 ? 0 : ci / ri;
            return (cr, ci, lmax);
        }
    }
}

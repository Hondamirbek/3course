using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Rapoznovanie_peshehoda
{
    [Serializable]
    public class Annotation
    {
        public string FileName { get; set; }
        public int Y0 { get; set; }
        public int X0 { get; set; }
        public int Y1 { get; set; }
        public int X1 { get; set; }
    }

    [Serializable]
    public class Detection
    {
        public string FileName { get; set; }
        public int Y0 { get; set; }
        public int X0 { get; set; }
        public int Y1 { get; set; }
        public int X1 { get; set; }
        public float Score { get; set; }
    }

    public static class DataLoader
    {
        public static List<Annotation> LoadAnnotations(string filename)
        {
            var result = new List<Annotation>();

            foreach (var line in File.ReadAllLines(filename))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                var parts = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 5)
                {
                    result.Add(new Annotation
                    {
                        FileName = parts[0],
                        Y0 = int.Parse(parts[1]),
                        X0 = int.Parse(parts[2]),
                        Y1 = int.Parse(parts[3]),
                        X1 = int.Parse(parts[4])
                    });
                }
            }

            return result;
        }

        public static void SaveDetections(string filename, List<Detection> detections)
        {
            using var writer = new StreamWriter(filename);

            foreach (var det in detections)
            {
                writer.WriteLine($"{det.FileName} {det.Y0} {det.X0} {det.Y1} {det.X1}");
            }
        }

        public static List<Detection> LoadDetections(string filename)
        {
            var result = new List<Detection>();

            foreach (var line in File.ReadAllLines(filename))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                var parts = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 5)
                {
                    result.Add(new Detection
                    {
                        FileName = parts[0],
                        Y0 = int.Parse(parts[1]),
                        X0 = int.Parse(parts[2]),
                        Y1 = int.Parse(parts[3]),
                        X1 = int.Parse(parts[4]),
                        Score = 0
                    });
                }
            }

            return result;
        }
    }
}
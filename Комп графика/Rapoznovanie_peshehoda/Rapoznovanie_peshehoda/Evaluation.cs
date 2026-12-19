using System;
using System.Collections.Generic;
using System.Linq;

namespace Rapoznovanie_peshehoda
{
    public class Evaluation
    {
        public (float precision, float recall) ComputeMetrics(
            List<Detection> detections,
            List<Annotation> groundtruth)
        {
            var usedGt = new HashSet<Annotation>();
            var tpDetections = new List<Detection>();
            var fpDetections = new List<Detection>();

            var sortedDetections = detections.OrderByDescending(d => d.Score).ToList();

            foreach (var det in sortedDetections)
            {
                bool foundMatch = false;

                foreach (var gt in groundtruth.Where(g => g.FileName == det.FileName))
                {
                    if (usedGt.Contains(gt)) continue;

                    int overlap = GetOverlap(det, gt);
                    if (overlap >= 40)
                    {
                        foundMatch = true;
                        usedGt.Add(gt);
                        break;
                    }
                }

                if (foundMatch)
                {
                    tpDetections.Add(det);
                }
                else
                {
                    fpDetections.Add(det);
                }
            }

            int totalGt = groundtruth.Count;
            int tpCount = usedGt.Count;
            int tpDetCount = tpDetections.Count;
            int fpCount = fpDetections.Count;

            float precision = tpDetCount > 0 ? (float)tpDetCount / (tpDetCount + fpCount) : 0;
            float recall = totalGt > 0 ? (float)tpCount / totalGt : 0;

            return (precision, recall);
        }

        private int GetOverlap(Detection det, Annotation gt)
        {
            return Math.Abs(det.X0 - gt.X0);
        }
    }
}
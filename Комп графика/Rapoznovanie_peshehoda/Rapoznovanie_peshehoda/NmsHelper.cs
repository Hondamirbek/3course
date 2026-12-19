using System;
using System.Collections.Generic;
using System.Linq;

namespace Rapoznovanie_peshehoda
{
    public static class NmsHelper
    {
        public static List<(int x, float score)> Apply(
            List<(int x, float score)> rawDetections,
            float threshold = 0f,
            int suppressRadius = 40)
        {
            if (rawDetections == null || rawDetections.Count == 0)
                return new List<(int x, float score)>();

            // Копируем в словарь x -> score для удобного зануления
            var scores = rawDetections.ToDictionary(d => d.x, d => d.score);
            var result = new List<(int x, float score)>();

            while (true)
            {
                // Найти текущий максимум
                var best = scores.OrderByDescending(kv => kv.Value).First();

                if (best.Value <= threshold)
                    break;

                result.Add((best.Key, best.Value));

                // Обнулить окрестность
                var toRemove = scores.Keys
                    .Where(x => Math.Abs(x - best.Key) <= suppressRadius)
                    .ToList();

                foreach (var x in toRemove)
                    scores.Remove(x);

                if (scores.Count == 0)
                    break;
            }

            return result;
        }
    }
}
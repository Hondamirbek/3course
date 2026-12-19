using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;

namespace Rapoznovanie_peshehoda
{
    [Serializable]
    public class SvmClassifier
    {
        public float[] Weights { get; private set; }
        public float Bias { get; private set; }

        public void Train(List<float[]> positive, List<float[]> negative)
        {
            int featureDim = positive[0].Length;

            // Балансировка классов: берем одинаковое количество положительных и отрицательных
            int posCount = positive.Count;
            int negCount = Math.Min(negative.Count, posCount * 3); // Соотношение 1:3

            Console.WriteLine($"Балансировка: {posCount} положительных, {negCount} отрицательных");

            var allData = new List<float[]>();
            var labels = new List<float>();

            // Добавляем все положительные
            foreach (var p in positive)
            {
                allData.Add(p);
                labels.Add(1f);
            }

            // Добавляем только часть отрицательных (случайно)
            var rnd = new Random(42);
            var shuffledNegative = negative.OrderBy(x => rnd.Next()).ToList();
            for (int i = 0; i < negCount && i < shuffledNegative.Count; i++)
            {
                allData.Add(shuffledNegative[i]);
                labels.Add(-1f);
            }

            Weights = new float[featureDim];
            Bias = 0f;

            // Улучшенные параметры обучения
            float learningRate = 0.0005f;
            float lambda = 0.0005f;
            int epochs = 300;

            Console.WriteLine($"Начало обучения SVM: {allData.Count} примеров, {featureDim} признаков");

            for (int epoch = 0; epoch < epochs; epoch++)
            {
                float totalLoss = 0;
                int correctPredictions = 0;

                // Перемешивание данных
                var indices = Enumerable.Range(0, allData.Count).ToList();
                indices = indices.OrderBy(x => rnd.Next()).ToList();

                for (int i = 0; i < indices.Count; i++)
                {
                    int idx = indices[i];
                    var x = allData[idx];
                    float y = labels[idx];

                    float dot = Dot(Weights, x) + Bias;
                    float prediction = dot > 0 ? 1 : -1;
                    if (prediction == y) correctPredictions++;

                    float hinge = Math.Max(0, 1 - y * dot);

                    if (hinge > 0)
                    {
                        // Градиентный спуск для hinge loss
                        for (int j = 0; j < featureDim; j++)
                        {
                            Weights[j] -= learningRate * (lambda * Weights[j] - y * x[j]);
                        }
                        Bias -= learningRate * (-y);
                        totalLoss += hinge;
                    }
                    else
                    {
                        // Только регуляризация
                        for (int j = 0; j < featureDim; j++)
                        {
                            Weights[j] -= learningRate * lambda * Weights[j];
                        }
                    }
                }

                float accuracy = (float)correctPredictions / allData.Count * 100;

                if (epoch % 50 == 0 || epoch == epochs - 1)
                {
                    Console.WriteLine($"Эпоха {epoch}/{epochs}, Loss: {totalLoss / allData.Count:F4}, Accuracy: {accuracy:F1}%");
                }
            }

            Console.WriteLine("Обучение SVM завершено!");
        }

        public float PredictScore(float[] features)
        {
            return Dot(Weights, features) + Bias;
        }

        public int Predict(float[] features)
        {
            return PredictScore(features) > 0 ? 1 : -1;
        }

        private float Dot(float[] a, float[] b)
        {
            float sum = 0;
            for (int i = 0; i < a.Length; i++)
            {
                sum += a[i] * b[i];
            }
            return sum;
        }

        public void Save(string filename)
        {
            using var stream = new FileStream(filename, FileMode.Create);
            var formatter = new BinaryFormatter();
            formatter.Serialize(stream, this);
        }

        public static SvmClassifier Load(string filename)
        {
            using var stream = new FileStream(filename, FileMode.Open);
            var formatter = new BinaryFormatter();
            return (SvmClassifier)formatter.Deserialize(stream);
        }
    }
}
using System;
using System.Drawing;
using System.Linq;

namespace Rapoznovanie_peshehoda
{
    public class HogFeatureExtractor
    {
        private readonly int _height;
        private readonly int _width;
        private readonly int _cellSize = 8;
        private readonly int _numBins = 9;

        public HogFeatureExtractor(int height, int width)
        {
            _height = height;
            _width = width;
        }

        public float[] Compute(Bitmap image)
        {
            var gray = ConvertToGray(image);
            var (mag, ang) = ComputeGradients(gray);

            int cellsX = _width / _cellSize;
            int cellsY = _height / _cellSize;

            var cellHistograms = new float[cellsY, cellsX, _numBins];

            for (int y = 0; y < _height; y++)
            {
                for (int x = 0; x < _width; x++)
                {
                    int cellY = y / _cellSize;
                    int cellX = x / _cellSize;

                    if (cellY >= cellsY || cellX >= cellsX) continue;

                    float angle = ang[y, x];
                    float magnitude = mag[y, x];

                    float binStep = 180.0f / _numBins;
                    float binFloat = angle / binStep;
                    int bin0 = (int)Math.Floor(binFloat) % _numBins;
                    int bin1 = (bin0 + 1) % _numBins;
                    float weight1 = binFloat - bin0;
                    float weight0 = 1 - weight1;

                    cellHistograms[cellY, cellX, bin0] += magnitude * weight0;
                    cellHistograms[cellY, cellX, bin1] += magnitude * weight1;
                }
            }

            int blocksX = cellsX - 1;
            int blocksY = cellsY - 1;
            int blockFeatures = 2 * 2 * _numBins;
            var features = new float[blocksX * blocksY * blockFeatures];

            int featureIdx = 0;
            for (int by = 0; by < blocksY; by++)
            {
                for (int bx = 0; bx < blocksX; bx++)
                {
                    var block = new float[blockFeatures];
                    int idx = 0;
                    for (int cy = 0; cy < 2; cy++)
                    {
                        for (int cx = 0; cx < 2; cx++)
                        {
                            for (int b = 0; b < _numBins; b++)
                            {
                                block[idx++] = cellHistograms[by + cy, bx + cx, b];
                            }
                        }
                    }

                    float norm = (float)Math.Sqrt(block.Sum(x => x * x) + 1e-6f);
                    for (int i = 0; i < block.Length; i++)
                    {
                        features[featureIdx++] = block[i] / norm;
                    }
                }
            }

            return features;
        }

        private float[,] ConvertToGray(Bitmap image)
        {
            var gray = new float[_height, _width];
            for (int y = 0; y < _height; y++)
            {
                for (int x = 0; x < _width; x++)
                {
                    var pixel = image.GetPixel(x, y);
                    gray[y, x] = 0.299f * pixel.R + 0.587f * pixel.G + 0.114f * pixel.B;
                }
            }
            return gray;
        }

        private (float[,] mag, float[,] ang) ComputeGradients(float[,] gray)
        {
            var mag = new float[_height, _width];
            var ang = new float[_height, _width];

            for (int y = 1; y < _height - 1; y++)
            {
                for (int x = 1; x < _width - 1; x++)
                {
                    float gx = gray[y, x + 1] - gray[y, x - 1];
                    float gy = gray[y + 1, x] - gray[y - 1, x];

                    mag[y, x] = (float)Math.Sqrt(gx * gx + gy * gy);
                    float angle = (float)(Math.Atan2(gy, gx) * 180.0 / Math.PI);
                    if (angle < 0) angle += 180;
                    ang[y, x] = angle;
                }
            }

            return (mag, ang);
        }
    }
}
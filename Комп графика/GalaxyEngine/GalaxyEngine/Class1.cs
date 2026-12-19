using System;
using System.Drawing;

namespace GalaxyEngine
{
    public class GalaxyParams
    {
        public int Width { get; set; } = 600;
        public int Height { get; set; } = 600;
        public int Radius { get; set; } = 200;
        public int ArmCount { get; set; } = 6;
        public double BaseArmWidth { get; set; } = 0.05;
        public double ArmWidthGrowth { get; set; } = 0.06;
        public double TwistStrength { get; set; } = 0.65;
        public bool AddBackgroundStars { get; set; } = true;
        public double BackgroundDensity { get; set; } = 0.0003;
        public Color StarColor { get; set; } = Color.White;
        public bool UseGradient { get; set; } = true;
        public int Seed { get; set; } = 42;
        public double CentralBulgeSize { get; set; } = 25;
        public double CentralDensity { get; set; } = 0.5;
        public double ArmDensityDecay { get; set; } = 0.5;
    }

    public class GalaxyGenerator
    {
        private Random _random;

        public Bitmap GenerateSpiral(GalaxyParams p)
        {
            if (p.Seed >= 0) _random = new Random(p.Seed);
            else _random = new Random();

            Bitmap bmp = new Bitmap(p.Width, p.Height);
            int centerX = p.Width / 2;
            int centerY = p.Height / 2;

            for (int x = 0; x < p.Width; x++)
                for (int y = 0; y < p.Height; y++)
                    bmp.SetPixel(x, y, Color.Black);

            for (int x = 0; x < p.Width; x++)
            {
                for (int y = 0; y < p.Height; y++)
                {
                    int dx = x - centerX;
                    int dy = y - centerY;
                    double distance = Math.Sqrt(dx * dx + dy * dy);

                    if (distance > p.Radius * 1.15)
                        continue;

                    double angle = Math.Atan2(dy, dx);
                    double distanceRatio = distance / p.Radius;

                    double edgeFade = 1.0 - Math.Pow(Math.Max(0, distanceRatio - 0.7) / 0.45, 2);
                    edgeFade = Math.Max(0.1, edgeFade);

                    double centralDensity = CalculateCentralDensity(distance, p);
                    double armProbability = CalculateArmsProbability(angle, distance, p, distanceRatio, edgeFade);

                    double totalProbability = centralDensity * 0.6 + armProbability * edgeFade;
                    totalProbability = Math.Min(1.0, totalProbability);

                    if (_random.NextDouble() <= totalProbability)
                    {
                        Color starColor = GetStarColor(distance, p);
                        bmp.SetPixel(x, y, starColor);
                    }
                }
            }

            if (p.AddBackgroundStars)
            {
                AddScatteredBackgroundStars(bmp, p, centerX, centerY);
            }

            return bmp;
        }

        private double CalculateCentralDensity(double distance, GalaxyParams p)
        {
            double bulgeFactor = Math.Exp(-distance * distance / (p.CentralBulgeSize * p.CentralBulgeSize));
            double diskFactor = Math.Exp(-distance / (p.Radius * 0.2)) * 0.15;
            return p.CentralDensity * bulgeFactor + diskFactor;
        }

        private double CalculateArmsProbability(double angle, double distance, GalaxyParams p, double distanceRatio, double edgeFade)
        {
            double maxProb = 0;

            for (int i = 0; i < p.ArmCount; i++)
            {
                double armBaseAngle = (2 * Math.PI * i) / p.ArmCount;

                // Очень слабая в центре, быстро усиливается к середине:
                double twistFactor = p.TwistStrength * Math.Pow(distanceRatio, 0.6);
                double spiralAngle = armBaseAngle + distanceRatio * 2 * Math.PI * twistFactor;
                double angleDiff = angle - spiralAngle;

                while (angleDiff > Math.PI) angleDiff -= 2 * Math.PI;
                while (angleDiff < -Math.PI) angleDiff += 2 * Math.PI;

                double currentArmWidth = p.BaseArmWidth + p.ArmWidthGrowth * distanceRatio;

                double armProb = Math.Exp(-Math.Pow(angleDiff, 2) / Math.Pow(currentArmWidth, 2));

                double lengthDecay = Math.Exp(-distance / (p.Radius * p.ArmDensityDecay));

                armProb *= lengthDecay;

                if (armProb > maxProb)
                    maxProb = armProb;
            }

            return maxProb;
        }

        private void AddScatteredBackgroundStars(Bitmap bmp, GalaxyParams p, int centerX, int centerY)
        {
            int width = bmp.Width;
            int height = bmp.Height;

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    Color current = bmp.GetPixel(x, y);
                    if (current.R != 0 || current.G != 0 || current.B != 0)
                        continue;

                    int dx = x - centerX;
                    int dy = y - centerY;
                    double distance = Math.Sqrt(dx * dx + dy * dy);

                    double bgProbability = p.BackgroundDensity;

                    if (distance < p.Radius * 1.5)
                        bgProbability *= 1.2;

                    if (_random.NextDouble() < bgProbability)
                    {
                        int brightness = _random.Next(100, 180);
                        int variation = _random.Next(-5, 5);
                        bmp.SetPixel(x, y, Color.FromArgb(
                            Math.Max(0, Math.Min(255, brightness + variation)),
                            Math.Max(0, Math.Min(255, brightness + variation)),
                            Math.Max(0, Math.Min(255, brightness + 25 + variation))
                        ));
                    }
                }
            }
        }

        private Color GetStarColor(double distance, GalaxyParams p)
        {
            if (!p.UseGradient) return p.StarColor;

            double ratio = distance / p.Radius;
            int r, g, b;

            // САМЫЙ ЦЕНТР: чисто белый (без жёлтого!)
            if (ratio < 0.10)
            {
                r = 255;
                g = 255;
                b = 255;  // Чистый белый
            }
            // Переход от белого к светло-голубому
            else if (ratio < 0.25)
            {
                double t = (ratio - 0.10) / 0.15;
                r = 255;
                g = 255;
                b = 255;
            }
            // Светло-голубой
            else if (ratio < 0.40)
            {
                double t = (ratio - 0.25) / 0.15;
                r = (int)(255 - t * 30);
                g = (int)(255 - t * 20);
                b = 255;
            }
            // Голубой → ярко-голубой
            else if (ratio < 0.60)
            {
                double t = (ratio - 0.40) / 0.20;
                r = (int)(225 - t * 50);
                g = (int)(235 - t * 40);
                b = 255;
            }
            // Ярко-голубой → голубовато-синий (без фиолетового!)
            else if (ratio < 0.80)
            {
                double t = (ratio - 0.60) / 0.20;
                r = (int)(175 - t * 50);
                g = (int)(195 - t * 50);
                b = 255;
            }
            // Края: голубовато-синий (яркий, не фиолетовый!)
            else
            {
                double t = (ratio - 0.80) / 0.20;
                r = (int)(125 - t * 40);
                g = (int)(145 - t * 40);
                b = (int)(255 - t * 30);
            }

            // Добавляем случайности
            int noise = _random.Next(-10, 10);
            r = Math.Max(0, Math.Min(255, r + noise));
            g = Math.Max(0, Math.Min(255, g + noise));
            b = Math.Max(0, Math.Min(255, b + noise));

            return Color.FromArgb(r, g, b);
        }
    }
}
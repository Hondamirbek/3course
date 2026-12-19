using System;
using System.Collections.Generic;
using GalaxyEngine.Models;

namespace GalaxyEngine
{
    public class SpiralGalaxyEngine
    {
        private GalaxyParameters _params;
        private List<Star> _stars;
        private Random _random;
        private bool _stopped;
        private double _progress;

        public event Action<double>? ProgressChanged;
        public event Action<string>? MessageLogged;

        public SpiralGalaxyEngine()
        {
            _params = new GalaxyParameters();
            _stars = new List<Star>();
            _random = new Random(_params.Seed);
            _stopped = false;
            _progress = 0.0;
        }

        public void SetParameters(GalaxyParameters parameters)
        {
            _params = parameters;
            _random = new Random(_params.Seed);
        }

        public GalaxyParameters GetParameters() => _params;
        public List<Star> GetStars() => _stars;
        public int ImageWidth => _params.Width;
        public int ImageHeight => _params.Height;
        public double Progress => _progress;
        public void Stop() => _stopped = true;

        private double CalculateArmDensity(double distanceFromCenter, double angleDeviation)
        {
            // Узкие чёткие рукава
            double effectiveWidth = _params.ArmWidth * (0.4 + distanceFromCenter / _params.GalaxyRadius * 0.6);
            double normalizedDeviation = angleDeviation / effectiveWidth;
            return Math.Exp(-3.0 * normalizedDeviation * normalizedDeviation);
        }

        // Более тугая спираль как на референсе
        private double GetSpiralAngle(double distanceFromCenter)
        {
            double spiralTightness = 4.0; // Ещё туже
            return (distanceFromCenter / _params.GalaxyRadius) * spiralTightness * Math.PI * 2;
        }

        private void RotatePoint(ref double x, ref double y, double angle)
        {
            double cosA = Math.Cos(angle);
            double sinA = Math.Sin(angle);
            double newX = x * cosA - y * sinA;
            double newY = x * sinA + y * cosA;
            x = newX;
            y = newY;
        }

        // ✨ Сине-фиолетовая гамма как на референсе
        private (int r, int g, int b) GenerateStarColor(double brightness, double distanceFromCenter)
        {
            int r, g, b;
            double normalizedDistance = distanceFromCenter / _params.GalaxyRadius;

            if (normalizedDistance < 0.08)
            {
                // Центр - ярко-белый с жёлтым оттенком
                r = 255;
                g = 250 + _random.Next(0, 6);
                b = 240 + _random.Next(0, 16);
            }
            else if (normalizedDistance < 0.2)
            {
                // Внутренняя область - белый
                r = 245 + _random.Next(0, 11);
                g = 245 + _random.Next(0, 11);
                b = 255;
            }
            else if (normalizedDistance < 0.4)
            {
                // Средняя часть - светло-голубой
                r = 200 + _random.Next(0, 40);
                g = 220 + _random.Next(0, 36);
                b = 255;
            }
            else if (normalizedDistance < 0.65)
            {
                // Внешняя часть - голубой с фиолетовым
                r = 160 + _random.Next(0, 60);
                g = 180 + _random.Next(0, 60);
                b = 255;
            }
            else
            {
                // Периферия - сине-фиолетовый
                r = 130 + _random.Next(0, 50);
                g = 140 + _random.Next(0, 60);
                b = 230 + _random.Next(0, 26);
            }

            double intensity = Math.Min(1.0, brightness * 2.5);
            r = (int)(r * intensity);
            g = (int)(g * intensity);
            b = (int)(b * intensity);

            return (Math.Min(255, r), Math.Min(255, g), Math.Min(255, b));
        }

        private void GenerateSpiralArm(double baseAngle)
        {
            double centerX = _params.Width / 2.0;
            double centerY = _params.Height / 2.0;

            // Ещё больше звёзд для плотности
            int starsPerArm = (int)(_params.GalaxyRadius * 35);

            for (int i = 0; i < starsPerArm && !_stopped; i++)
            {
                double t = i / (double)starsPerArm;
                double distance;

                // Ещё больше концентрации к центру
                if (_random.NextDouble() < 0.5)
                {
                    distance = _random.NextDouble() * _params.GalaxyRadius * 0.35;
                }
                else
                {
                    distance = _params.GalaxyRadius * 0.35 + _random.NextDouble() * _params.GalaxyRadius * 0.65;
                }

                distance = Math.Max(3, Math.Min(distance, _params.GalaxyRadius));

                // СПИРАЛЬНЫЙ УГОЛ
                double spiralAngle = GetSpiralAngle(distance);
                double totalAngle = baseAngle + spiralAngle;

                // Очень узкое распределение поперёк рукава
                double armWidthFactor = 0.15 + (distance / _params.GalaxyRadius) * 0.35;
                double armOffset = _random.NextGaussian(0, _params.ArmWidth * armWidthFactor);

                // Позиция вдоль спирали
                double x = distance * Math.Cos(totalAngle);
                double y = distance * Math.Sin(totalAngle);

                // Смещение поперёк рукава
                double perpAngle = totalAngle + Math.PI / 2;
                x += armOffset * Math.Cos(perpAngle);
                y += armOffset * Math.Sin(perpAngle);

                double finalX = centerX + x;
                double finalY = centerY + y;

                if (finalX < 0 || finalX >= _params.Width || finalY < 0 || finalY >= _params.Height)
                    continue;

                // Отклонение от спирали
                double angleFromArm = Math.Atan2(y, x) - (baseAngle + spiralAngle);
                while (angleFromArm > Math.PI) angleFromArm -= 2 * Math.PI;
                while (angleFromArm < -Math.PI) angleFromArm += 2 * Math.PI;

                double density = CalculateArmDensity(distance, Math.Abs(angleFromArm));

                // Высокая плотность звёзд
                double centerFactor = 1.0 - distance / _params.GalaxyRadius * 0.5;
                double probability = density * _params.StarDensity * 120 * centerFactor;

                if (_random.NextDouble() < probability)
                {
                    double brightness = density * centerFactor;
                    brightness += _random.NextDouble() * 0.3;

                    var color = GenerateStarColor(brightness, distance);

                    _stars.Add(new Star(finalX, finalY, Math.Max(0.1, brightness), color.r, color.g, color.b));
                }

                _progress = (double)(i + 1) / starsPerArm;
                ProgressChanged?.Invoke(_progress);
            }
        }

        // ✨ Очень яркое и плотное ядро
        private void GenerateBulge()
        {
            double centerX = _params.Width / 2.0;
            double centerY = _params.Height / 2.0;
            int bulgeStars = (int)(_params.GalaxyRadius * 25);

            for (int i = 0; i < bulgeStars && !_stopped; i++)
            {
                double angle = _random.NextDouble() * 2 * Math.PI;
                // Очень плотное ядро
                double distance = Math.Abs(_random.NextGaussian(0, _params.GalaxyRadius * 0.08));

                double x = centerX + distance * Math.Cos(angle);
                double y = centerY + distance * Math.Sin(angle);

                if (x < 0 || x >= _params.Width || y < 0 || y >= _params.Height)
                    continue;

                // Очень яркие звёзды
                double brightness = (1.0 - distance / (_params.GalaxyRadius * 0.1)) * 1.5;
                brightness += _random.NextDouble() * 0.4;

                var color = GenerateStarColor(brightness, distance);

                _stars.Add(new Star(x, y, Math.Max(0.4, brightness), color.r, color.g, color.b));
            }
        }

        // Фоновые звёзды
        private void GenerateHalo()
        {
            double centerX = _params.Width / 2.0;
            double centerY = _params.Height / 2.0;
            int haloStars = (int)(_params.Width * _params.Height * 0.00008);

            for (int i = 0; i < haloStars && !_stopped; i++)
            {
                double angle = _random.NextDouble() * 2 * Math.PI;
                double distance = _params.GalaxyRadius * 0.4 + _random.NextDouble() * _params.GalaxyRadius * 0.9;

                double x = centerX + distance * Math.Cos(angle);
                double y = centerY + distance * Math.Sin(angle);

                if (x < 0 || x >= _params.Width || y < 0 || y >= _params.Height)
                    continue;

                double brightness = _random.NextDouble() * 0.3;
                // Сине-фиолетовые фоновые звёзды
                int r = 140 + _random.Next(0, 80);
                int g = 150 + _random.Next(0, 70);
                int b = 220 + _random.Next(0, 36);

                _stars.Add(new Star(x, y, brightness, r, g, b));
            }
        }

        public void Generate()
        {
            _stopped = false;
            _stars.Clear();
            _progress = 0.0;
            _random = new Random(_params.Seed);

            LogMessage($"🌌 Generating spiral galaxy with {_params.NumArms} arms...");
            LogMessage($"Image size: {_params.Width}x{_params.Height}");
            LogMessage($"Galaxy radius: {_params.GalaxyRadius}");

            LogMessage("Generating bright central bulge...");
            GenerateBulge();

            double armStep = 2.0 * Math.PI / _params.NumArms;
            for (int i = 0; i < _params.NumArms && !_stopped; i++)
            {
                double armAngle = i * armStep;
                LogMessage($"Generating spiral arm {i + 1}/{_params.NumArms}...");
                GenerateSpiralArm(armAngle);
            }

            LogMessage("Adding stellar halo...");
            GenerateHalo();

            if (!_stopped)
                LogMessage($"✨ Generation complete! Total stars: {_stars.Count}");
            else
                LogMessage("Generation stopped by user.");

            _progress = 1.0;
            ProgressChanged?.Invoke(_progress);
        }

        private void LogMessage(string message) => MessageLogged?.Invoke(message);
    }

    public static class RandomExtensions
    {
        private static double? _spare;

        public static double NextGaussian(this Random random, double mean = 0, double stdDev = 1)
        {
            if (_spare.HasValue)
            {
                double result = mean + _spare.Value * stdDev;
                _spare = null;
                return result;
            }

            double u, v, s;
            do
            {
                u = random.NextDouble() * 2 - 1;
                v = random.NextDouble() * 2 - 1;
                s = u * u + v * v;
            } while (s >= 1 || s == 0);

            double multiplier = Math.Sqrt(-2.0 * Math.Log(s) / s);
            _spare = v * multiplier;
            return mean + u * multiplier * stdDev;
        }
    }
}
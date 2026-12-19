using System;
using System.Drawing;
using System.IO;
using GalaxyEngine;

namespace GalaxyConsole
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Генератор Спиральной Галактики ===\n");

            var p = new GalaxyParams
            {
                Width = 800,
                Height = 800,
                Radius = 120,
                ArmCount = 8,
                BaseArmWidth = 0.25,
                ArmWidthGrowth = 0.001,
                TwistStrength = 0.2,
                CentralBulgeSize = 5,
                CentralDensity = 0.5,
                ArmDensityDecay = 0.5,
                AddBackgroundStars = true,
                BackgroundDensity = 0.01,
                UseGradient = true,
                Seed = 42
            };

            Console.WriteLine($"Генерация {p.Width}x{p.Height}...");
            Console.WriteLine($"Параметры:");
            Console.WriteLine($"  - {p.ArmCount} спиральных рукавов");
            Console.WriteLine($"  - Ширина: {p.BaseArmWidth:F2} → {p.BaseArmWidth + p.ArmWidthGrowth:F2} (1:{(p.BaseArmWidth + p.ArmWidthGrowth) / p.BaseArmWidth:F1})");
            Console.WriteLine($"  - Плотность центра: {p.CentralDensity}");
            Console.WriteLine($"  - Фон: {p.BackgroundDensity}");

            var engine = new GalaxyGenerator();
            Bitmap bmp = engine.GenerateSpiral(p);

            string fileName = "galaxy.bmp";
            bmp.Save(fileName);

            string fullPath = Path.GetFullPath(fileName);
            Console.WriteLine($"\n✓ Готово!");
            Console.WriteLine($"✓ Файл: {fullPath}");
            Console.WriteLine("\nНажмите любую клавишу...");
            Console.ReadKey();
        }
    }
}
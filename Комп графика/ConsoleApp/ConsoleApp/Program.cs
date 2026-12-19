using System;
using System.IO;
using GalaxyEngine;
using GalaxyEngine.Models;

namespace ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===== SPIRAL GALAXY CONSOLE GENERATOR =====\n");

            var engine = new SpiralGalaxyEngine();
            var parameters = engine.GetParameters();
            string? outputFile = null;
            bool autoGenerate = false;

            // Обработка аргументов командной строки
            for (int i = 0; i < args.Length; i++)
            {
                switch (args[i])
                {
                    case "-o" when i + 1 < args.Length:
                        outputFile = args[++i];
                        autoGenerate = true;
                        break;
                    case "-w" when i + 1 < args.Length:
                        parameters.Width = int.Parse(args[++i]);
                        break;
                    case "-h" when i + 1 < args.Length:
                        parameters.Height = int.Parse(args[++i]);
                        break;
                    case "-arms" when i + 1 < args.Length:
                        parameters.NumArms = int.Parse(args[++i]);
                        break;
                    case "-seed" when i + 1 < args.Length:
                        parameters.Seed = int.Parse(args[++i]);
                        break;
                    case "--help":
                        ShowHelp();
                        return;
                }
            }

            engine.SetParameters(parameters);

            // Подписка на события
            engine.ProgressChanged += OnProgressChanged;
            engine.MessageLogged += OnMessageLogged;

            if (autoGenerate && outputFile != null)
            {
                Console.WriteLine("Running in automatic mode...\n");
                engine.Generate();
                SaveToPpm(outputFile, engine);
            }
            else
            {
                InteractiveMode(engine, parameters);
            }
        }

        static void InteractiveMode(SpiralGalaxyEngine engine, GalaxyParameters parameters)
        {
            int choice;
            do
            {
                ShowMenu();
                string? input = Console.ReadLine();

                if (!int.TryParse(input, out choice))
                {
                    Console.WriteLine("Invalid option!\n");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        Console.Write("Enter output filename (PPM): ");
                        string? filename = Console.ReadLine();
                        if (!string.IsNullOrEmpty(filename))
                        {
                            if (!filename.EndsWith(".ppm", StringComparison.OrdinalIgnoreCase))
                                filename += ".ppm";

                            engine.Generate();
                            SaveToPpm(filename, engine);
                        }
                        break;
                    case 2:
                        SetParameters(parameters);
                        engine.SetParameters(parameters);
                        break;
                    case 3:
                        ShowParameters(parameters);
                        break;
                    case 4:
                        Console.WriteLine("Exiting...\n");
                        break;
                    default:
                        Console.WriteLine("Invalid option!\n");
                        break;
                }
            } while (choice != 4);
        }

        static void ShowMenu()
        {
            Console.WriteLine("\n========== SPIRAL GALAXY GENERATOR ==========");
            Console.WriteLine("1. Generate galaxy and save to PPM file");
            Console.WriteLine("2. Set parameters");
            Console.WriteLine("3. Show current parameters");
            Console.WriteLine("4. Exit");
            Console.WriteLine("===============================================");
            Console.Write("Select option: ");
        }

        static void SetParameters(GalaxyParameters p)
        {
            Console.WriteLine("\n--- Setting Parameters ---");

            Console.Write($"Image width [{p.Width}]: ");
            if (int.TryParse(Console.ReadLine(), out int val) && val > 0) p.Width = val;

            Console.Write($"Image height [{p.Height}]: ");
            if (int.TryParse(Console.ReadLine(), out val) && val > 0) p.Height = val;

            Console.Write($"Number of arms [{p.NumArms}]: ");
            if (int.TryParse(Console.ReadLine(), out val) && val >= 1 && val <= 10) p.NumArms = val;

            Console.Write($"Arm width [{p.ArmWidth}]: ");
            if (double.TryParse(Console.ReadLine(), out double dval) && dval > 0) p.ArmWidth = dval;

            Console.Write($"Arm length [{p.ArmLength}]: ");
            if (double.TryParse(Console.ReadLine(), out dval) && dval > 0) p.ArmLength = dval;

            Console.Write($"Galaxy radius [{p.GalaxyRadius}]: ");
            if (double.TryParse(Console.ReadLine(), out dval) && dval > 0) p.GalaxyRadius = dval;

            Console.Write($"Star density (0.001-0.1) [{p.StarDensity}]: ");
            if (double.TryParse(Console.ReadLine(), out dval) && dval > 0 && dval <= 0.1) p.StarDensity = dval;

            Console.Write($"Rotation factor (0.1-0.5) [{p.RotationFactor}]: ");
            if (double.TryParse(Console.ReadLine(), out dval) && dval > 0) p.RotationFactor = dval;

            Console.Write($"Random seed [{p.Seed}]: ");
            if (int.TryParse(Console.ReadLine(), out int seed)) p.Seed = seed;

            Console.WriteLine("Parameters updated!\n");
        }

        static void ShowParameters(GalaxyParameters p)
        {
            Console.WriteLine("\n--- Current Parameters ---");
            Console.WriteLine($"Image size: {p.Width}x{p.Height}");
            Console.WriteLine($"Number of arms: {p.NumArms}");
            Console.WriteLine($"Arm width: {p.ArmWidth}");
            Console.WriteLine($"Arm length: {p.ArmLength}");
            Console.WriteLine($"Galaxy radius: {p.GalaxyRadius}");
            Console.WriteLine($"Star density: {p.StarDensity}");
            Console.WriteLine($"Rotation factor: {p.RotationFactor}");
            Console.WriteLine($"Random seed: {p.Seed}\n");
        }

        static void SaveToPpm(string filename, SpiralGalaxyEngine engine)
        {
            Console.WriteLine($"\nSaving to {filename}...");

            int width = engine.ImageWidth;
            int height = engine.ImageHeight;
            var stars = engine.GetStars();

            // Создаем буфер изображения [height, width, 3]
            byte[,,] image = new byte[height, width, 3];

            // Рисуем звезды
            foreach (var star in stars)
            {
                int x = (int)Math.Round(star.X);
                int y = (int)Math.Round(star.Y);

                if (x >= 0 && x < width && y >= 0 && y < height)
                {
                    image[y, x, 0] = (byte)Math.Min(255, image[y, x, 0] + star.ColorR * star.Brightness);
                    image[y, x, 1] = (byte)Math.Min(255, image[y, x, 1] + star.ColorG * star.Brightness);
                    image[y, x, 2] = (byte)Math.Min(255, image[y, x, 2] + star.ColorB * star.Brightness);
                }
            }

            // Применяем размытие
            ApplyGlow(image, width, height);

            // Записываем PPM файл
            using (var file = new FileStream(filename, FileMode.Create))
            using (var writer = new BinaryWriter(file))
            {
                string header = $"P6\n{width} {height}\n255\n";
                writer.Write(System.Text.Encoding.ASCII.GetBytes(header));

                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        writer.Write(image[y, x, 0]);
                        writer.Write(image[y, x, 1]);
                        writer.Write(image[y, x, 2]);
                    }
                }
            }

            Console.WriteLine("File saved successfully!\n");
        }

        static void ApplyGlow(byte[,,] image, int width, int height)
        {
            byte[,,] blurred = (byte[,,])image.Clone();
            int radius = 2;

            for (int y = radius; y < height - radius; y++)
            {
                for (int x = radius; x < width - radius; x++)
                {
                    int totalR = 0, totalG = 0, totalB = 0, count = 0;

                    for (int dy = -radius; dy <= radius; dy++)
                    {
                        for (int dx = -radius; dx <= radius; dx++)
                        {
                            if (image[y + dy, x + dx, 0] > 0 ||
                                image[y + dy, x + dx, 1] > 0 ||
                                image[y + dy, x + dx, 2] > 0)
                            {
                                totalR += image[y + dy, x + dx, 0];
                                totalG += image[y + dy, x + dx, 1];
                                totalB += image[y + dy, x + dx, 2];
                                count++;
                            }
                        }
                    }

                    if (count > 1)
                    {
                        blurred[y, x, 0] = (byte)Math.Max(image[y, x, 0], totalR / count / 2);
                        blurred[y, x, 1] = (byte)Math.Max(image[y, x, 1], totalG / count / 2);
                        blurred[y, x, 2] = (byte)Math.Max(image[y, x, 2], totalB / count / 2);
                    }
                }
            }

            // Копируем обратно
            Buffer.BlockCopy(blurred, 0, image, 0, image.Length);
        }

        static void OnProgressChanged(double progress)
        {
            int barWidth = 30;
            int filled = (int)(progress * barWidth);
            Console.Write($"\r[{new string('█', filled)}{new string('░', barWidth - filled)}] {progress * 100:F1}%");
        }

        static void OnMessageLogged(string message)
        {
            Console.WriteLine($"\n{message}");
        }

        static void ShowHelp()
        {
            Console.WriteLine("Usage: ConsoleApp [options]");
            Console.WriteLine("Options:");
            Console.WriteLine("  -o <file>    Output PPM file");
            Console.WriteLine("  -w <width>   Image width (default: 800)");
            Console.WriteLine("  -h <height>  Image height (default: 800)");
            Console.WriteLine("  -arms <n>    Number of arms (default: 4)");
            Console.WriteLine("  -seed <n>    Random seed (default: 42)");
            Console.WriteLine("  --help       Show this help");
        }
    }
}
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;

namespace ArrowPathFinder
{
    public class ConnectedComponent
    {
        public int Label;
        public List<Point> Pixels = new List<Point>();
        public int MinX, MaxX, MinY, MaxY;
        public double CentroidX, CentroidY;
        public int Area => Pixels.Count;
        public Color MeanColor;
        public double Angle;
        public PointF Tip;
        public bool IsArrow;
        public bool IsStartArrow;
        public bool IsTreasure;
        public int RedPixelCount;
        public int WhitePixelCount;

        public void ComputeStats(byte[] rgbData, int width)
        {
            if (Pixels.Count == 0) return;
            MinX = int.MaxValue; MaxX = int.MinValue;
            MinY = int.MaxValue; MaxY = int.MinValue;
            double sumX = 0, sumY = 0;
            RedPixelCount = 0; WhitePixelCount = 0;

            foreach (var p in Pixels)
            {
                if (p.X < MinX) MinX = p.X; if (p.X > MaxX) MaxX = p.X;
                if (p.Y < MinY) MinY = p.Y; if (p.Y > MaxY) MaxY = p.Y;
                sumX += p.X; sumY += p.Y;

                int idx = (p.Y * width + p.X) * 3;
                int b = rgbData[idx], g = rgbData[idx + 1], r = rgbData[idx + 2];
                int maxCh = Math.Max(r, Math.Max(g, b));
                int minCh = Math.Min(r, Math.Min(g, b));

                if (r > 100 && r > g * 2.0 && r > b * 1.6) RedPixelCount++;
                if (minCh > 100 && (maxCh - minCh) < 60) WhitePixelCount++;
            }

            CentroidX = sumX / Pixels.Count;
            CentroidY = sumY / Pixels.Count;

            double m20 = 0, m02 = 0, m11 = 0;
            foreach (var p in Pixels)
            {
                double dx = p.X - CentroidX, dy = p.Y - CentroidY;
                m20 += dx * dx; m02 += dy * dy; m11 += dx * dy;
            }
            Angle = 0.5 * Math.Atan2(2.0 * m11, m20 - m02);

            long rS = 0, gS = 0, bS = 0;
            foreach (var p in Pixels)
            {
                int idx = (p.Y * width + p.X) * 3;
                bS += rgbData[idx]; gS += rgbData[idx + 1]; rS += rgbData[idx + 2];
            }
            int cnt = Pixels.Count;
            MeanColor = Color.FromArgb((int)(rS / cnt), (int)(gS / cnt), (int)(bS / cnt));
        }

        public void EstimateTip()
        {
            double cos = Math.Cos(Angle), sin = Math.Sin(Angle);
            double maxProj = double.MinValue, minProj = double.MaxValue;
            Point maxPt = Pixels[0], minPt = Pixels[0];

            foreach (var p in Pixels)
            {
                double proj = (p.X - CentroidX) * cos + (p.Y - CentroidY) * sin;
                if (proj > maxProj) { maxProj = proj; maxPt = p; }
                if (proj < minProj) { minProj = proj; minPt = p; }
            }

            const int R = 20;
            int countMax = 0, countMin = 0;
            foreach (var p in Pixels)
            {
                int dxM = p.X - maxPt.X, dyM = p.Y - maxPt.Y;
                int dxN = p.X - minPt.X, dyN = p.Y - minPt.Y;
                if (dxM * dxM + dyM * dyM < R * R) countMax++;
                if (dxN * dxN + dyN * dyN < R * R) countMin++;
            }

            Tip = countMax < countMin
                ? new PointF(maxPt.X, maxPt.Y)
                : new PointF(minPt.X, minPt.Y);
        }
    }

    public class ImageProcessor
    {
        private readonly Bitmap _src;
        private readonly int _w, _h;
        private byte[] _rgb;
        private bool[] _binary;
        private int[] _labels;
        private int _labelCount;

        public int ArrowCount { get; private set; }
        public bool TreasureFound { get; private set; }

        public ImageProcessor(Bitmap src)
        {
            _src = src; _w = src.Width; _h = src.Height;
            ReadPixels();
        }

        private void ReadPixels()
        {
            _rgb = new byte[_w * _h * 3];
            var bmpData = _src.LockBits(new Rectangle(0, 0, _w, _h),
                ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            int stride = bmpData.Stride;
            byte[] row = new byte[stride];
            for (int y = 0; y < _h; y++)
            {
                Marshal.Copy(bmpData.Scan0 + y * stride, row, 0, stride);
                for (int x = 0; x < _w; x++)
                {
                    int s = x * 3, d = (y * _w + x) * 3;
                    _rgb[d] = row[s]; _rgb[d + 1] = row[s + 1]; _rgb[d + 2] = row[s + 2];
                }
            }
            _src.UnlockBits(bmpData);
        }
        public void Binarize()
        {
            _binary = new bool[_w * _h];
            int total = _w * _h;
            int[] hist = new int[256];
            for (int i = 0; i < total; i++)
            {
                int idx = i * 3;
                hist[Math.Max(_rgb[idx], Math.Max(_rgb[idx + 1], _rgb[idx + 2]))]++;
            }
            double sumAll = 0;
            for (int t = 0; t < 256; t++) sumAll += t * hist[t];
            double sumB = 0, wB = 0, maxVar = 0;
            int threshold = 0;
            for (int t = 0; t < 256; t++)
            {
                wB += hist[t]; if (wB == 0) continue;
                double wF = total - wB; if (wF == 0) break;
                sumB += t * hist[t];
                double mB = sumB / wB, mF = (sumAll - sumB) / wF;
                double v = wB * wF * (mB - mF) * (mB - mF);
                if (v > maxVar) { maxVar = v; threshold = t; }
            }
            for (int i = 0; i < total; i++)
            {
                int idx = i * 3;
                _binary[i] = Math.Max(_rgb[idx], Math.Max(_rgb[idx + 1], _rgb[idx + 2])) > threshold;
            }
        }
        public List<ConnectedComponent> FindComponents()
        {
            if (_binary == null) Binarize();
            _labels = new int[_w * _h];
            int[] parent = new int[_w * _h / 2 + 2];
            int nextLabel = 1;

            int Find(int x) { while (parent[x] != x) { parent[x] = parent[parent[x]]; x = parent[x]; } return x; }
            void Union(int a, int b) { int ra = Find(a), rb = Find(b); if (ra != rb) parent[ra] = rb; }
            for (int i = 0; i < parent.Length; i++) parent[i] = i;

            for (int y = 0; y < _h; y++)
                for (int x = 0; x < _w; x++)
                {
                    int i = y * _w + x;
                    if (!_binary[i]) { _labels[i] = 0; continue; }
                    int above = y > 0 ? _labels[(y - 1) * _w + x] : 0;
                    int left = x > 0 ? _labels[i - 1] : 0;
                    if (above == 0 && left == 0) _labels[i] = nextLabel++;
                    else if (above != 0 && left == 0) _labels[i] = above;
                    else if (above == 0) _labels[i] = left;
                    else { _labels[i] = above; Union(above, left); }
                }

            var labelMap = new Dictionary<int, int>();
            int compact = 1;
            for (int i = 0; i < _w * _h; i++)
            {
                if (_labels[i] == 0) continue;
                int root = Find(_labels[i]);
                if (!labelMap.ContainsKey(root)) labelMap[root] = compact++;
                _labels[i] = labelMap[root];
            }
            _labelCount = compact - 1;

            var comps = new Dictionary<int, ConnectedComponent>();
            for (int lbl = 1; lbl <= _labelCount; lbl++)
                comps[lbl] = new ConnectedComponent { Label = lbl };
            for (int y = 0; y < _h; y++)
                for (int x = 0; x < _w; x++)
                { int lbl = _labels[y * _w + x]; if (lbl > 0) comps[lbl].Pixels.Add(new Point(x, y)); }

            var result = new List<ConnectedComponent>();
            foreach (var kv in comps) { kv.Value.ComputeStats(_rgb, _w); result.Add(kv.Value); }
            return result;
        }

        public List<ConnectedComponent> DetectObjects(List<ConnectedComponent> components)
        {
            int imgArea = _w * _h;
            var candidates = components.Where(c => c.Area > 200 && c.Area < imgArea * 0.35).ToList();
            if (candidates.Count == 0) return candidates;

            var sorted = candidates.OrderByDescending(c => c.Area).ToList();
            int topN = Math.Min(20, sorted.Count);
            double refArea = sorted.Take(topN).OrderBy(c => c.Area).ToList()[topN / 2].Area;
            var objects = candidates.Where(c => c.Area >= refArea * 0.25).ToList();

            foreach (var comp in objects)
            {
                comp.EstimateTip();

                double redRatio = (double)comp.RedPixelCount / comp.Area;
                double whiteRatio = (double)comp.WhitePixelCount / comp.Area;
                float mr = comp.MeanColor.R, mg = comp.MeanColor.G, mb = comp.MeanColor.B;

                if (redRatio > 0.15)
                    comp.IsStartArrow = comp.IsArrow = true;
                else if (whiteRatio > 0.15)
                    comp.IsArrow = true;
                else if (mb > mr && mb > mg)
                    comp.IsTreasure = true;
            }

            var reds = objects.Where(c => c.IsStartArrow).OrderByDescending(c => c.Area).ToList();
            for (int i = 1; i < reds.Count; i++)
            {
                reds[i].IsStartArrow = false;
                reds[i].IsArrow = false;
                reds[i].IsTreasure = true;
            }

            if (!objects.Any(c => c.IsStartArrow) && objects.Count > 0)
            {
                var best = objects.OrderByDescending(c => c.RedPixelCount).First();
                best.IsStartArrow = true; best.IsArrow = true; best.IsTreasure = false;
            }

            return objects;
        }

        public List<ConnectedComponent> BuildPath(List<ConnectedComponent> objects)
        {
            var start = objects.FirstOrDefault(c => c.IsStartArrow);
            if (start == null) return new List<ConnectedComponent>();

            var arrows = objects.Where(c => c.IsArrow && !c.IsStartArrow).ToList();
            var treasures = objects.Where(c => c.IsTreasure).ToList();

            var path = new List<ConnectedComponent> { start };
            var current = start;

            for (int step = 0; step < 200; step++)
            {
                int bestArrowIdx = -1;
                double minArrowDist = double.MaxValue;
                for (int i = 0; i < arrows.Count; i++)
                {
                    double d = Dist(current.Tip,
                        new PointF((float)arrows[i].CentroidX, (float)arrows[i].CentroidY));
                    if (d < minArrowDist) { minArrowDist = d; bestArrowIdx = i; }
                }
                int bestTreasureIdx = -1;
                double minTreasureDist = double.MaxValue;
                for (int i = 0; i < treasures.Count; i++)
                {
                    double d = Dist(current.Tip,
                        new PointF((float)treasures[i].CentroidX, (float)treasures[i].CentroidY));
                    if (d < minTreasureDist) { minTreasureDist = d; bestTreasureIdx = i; }
                }

                if (bestTreasureIdx >= 0 && (bestArrowIdx < 0 || minTreasureDist <= minArrowDist))
                {
                    path.Add(treasures[bestTreasureIdx]);
                    break;
                }

                if (bestArrowIdx < 0) break;

                current = arrows[bestArrowIdx];
                arrows.RemoveAt(bestArrowIdx);
                path.Add(current);
            }

            return path;
        }

        public Bitmap RenderResult(List<ConnectedComponent> path, List<ConnectedComponent> allObjects)
        {
            var result = new Bitmap(_src);
            using var g = Graphics.FromImage(result);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            if (path.Count >= 2)
            {
                var pen = new Pen(Color.Yellow, 3f) { EndCap = System.Drawing.Drawing2D.LineCap.ArrowAnchor };
                for (int i = 0; i < path.Count - 1; i++)
                    g.DrawLine(pen,
                        new PointF((float)path[i].CentroidX, (float)path[i].CentroidY),
                        new PointF((float)path[i + 1].CentroidX, (float)path[i + 1].CentroidY));
                pen.Dispose();
            }

            var treasure = path.LastOrDefault(c => c.IsTreasure);
            if (treasure != null)
            {
                int m = 6;
                var pen = new Pen(Color.Lime, 3f);
                g.DrawRectangle(pen, treasure.MinX - m, treasure.MinY - m,
                    treasure.MaxX - treasure.MinX + 2 * m,
                    treasure.MaxY - treasure.MinY + 2 * m);
                pen.Dispose();
                using var font = new Font("Arial", 12, FontStyle.Bold);
                g.DrawString("КЛАД", font, Brushes.Lime, treasure.MinX - m, treasure.MinY - m - 20);
            }

            if (path.Count > 0)
            {
                using var font = new Font("Arial", 10, FontStyle.Bold);
                g.DrawString("START", font, Brushes.Red,
                    (float)path[0].CentroidX - 20, (float)path[0].CentroidY - 22);
            }

            return result;
        }

        public Bitmap Process()
        {
            Binarize();
            var components = FindComponents();
            var objects = DetectObjects(components);
            var path = BuildPath(objects);
            ArrowCount = objects.Count(c => c.IsArrow);
            TreasureFound = path.Any(c => c.IsTreasure);
            return RenderResult(path, objects);
        }

        public Bitmap GetBinaryBitmap()
        {
            if (_binary == null) Binarize();
            var bmp = new Bitmap(_w, _h, PixelFormat.Format24bppRgb);
            var bd = bmp.LockBits(new Rectangle(0, 0, _w, _h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
            int stride = bd.Stride; byte[] row = new byte[stride];
            for (int y = 0; y < _h; y++)
            {
                Array.Clear(row, 0, stride);
                for (int x = 0; x < _w; x++) { byte v = _binary[y * _w + x] ? (byte)255 : (byte)0; row[x * 3] = v; row[x * 3 + 1] = v; row[x * 3 + 2] = v; }
                Marshal.Copy(row, 0, bd.Scan0 + y * stride, stride);
            }
            bmp.UnlockBits(bd); return bmp;
        }

        public Bitmap GetLabeledBitmap()
        {
            if (_labels == null) FindComponents();
            var colors = new Color[_labelCount + 1];
            var rnd = new Random(42); colors[0] = Color.Black;
            for (int i = 1; i <= _labelCount; i++)
                colors[i] = Color.FromArgb(rnd.Next(80, 255), rnd.Next(80, 255), rnd.Next(80, 255));
            var bmp = new Bitmap(_w, _h, PixelFormat.Format24bppRgb);
            var bd = bmp.LockBits(new Rectangle(0, 0, _w, _h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
            int stride = bd.Stride; byte[] row = new byte[stride];
            for (int y = 0; y < _h; y++)
            {
                for (int x = 0; x < _w; x++) { int lbl = _labels[y * _w + x]; Color c = lbl > 0 && lbl <= _labelCount ? colors[lbl] : Color.Black; row[x * 3] = c.B; row[x * 3 + 1] = c.G; row[x * 3 + 2] = c.R; }
                Marshal.Copy(row, 0, bd.Scan0 + y * stride, stride);
            }
            bmp.UnlockBits(bd); return bmp;
        }

        private static double Dist(PointF a, PointF b)
        { double dx = a.X - b.X, dy = a.Y - b.Y; return Math.Sqrt(dx * dx + dy * dy); }
    }
}
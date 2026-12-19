namespace GalaxyEngine.Models
{
    public class Star
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Brightness { get; set; }
        public int ColorR { get; set; }
        public int ColorG { get; set; }
        public int ColorB { get; set; }

        public Star(double x = 0, double y = 0, double brightness = 1.0,
            int r = 255, int g = 255, int b = 255)
        {
            X = x;
            Y = y;
            Brightness = brightness;
            ColorR = r;
            ColorG = g;
            ColorB = b;
        }
    }
}
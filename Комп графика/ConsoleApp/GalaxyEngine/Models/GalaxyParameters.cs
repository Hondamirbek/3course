namespace GalaxyEngine.Models
{
    public class GalaxyParameters
    {
        public int Width { get; set; }
        public int Height { get; set; }
        public int NumArms { get; set; }
        public double ArmWidth { get; set; }
        public double ArmLength { get; set; }
        public double GalaxyRadius { get; set; }
        public double StarDensity { get; set; }
        public double RotationFactor { get; set; }
        public int Seed { get; set; }

        public GalaxyParameters()
        {
            Width = 800;
            Height = 800;
            NumArms = 4;
            ArmWidth = 50.0;
            ArmLength = 300.0;
            GalaxyRadius = 350.0;
            StarDensity = 0.01;
            RotationFactor = 0.2;
            Seed = 42;
        }
    }
}

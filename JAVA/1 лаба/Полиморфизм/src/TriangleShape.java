public class TriangleShape implements Shape {
    public double base;
    public double height;

    public TriangleShape(double base, double height) {
        this.base = base;
        this.height = height;
    }

    public double calculatearea() {
        return 0.5 * base * height;
    }
}

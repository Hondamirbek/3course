public class Circle implements Shape {
    public double radius;

    public Circle(double radius) {
        this.radius = radius;
    }

    public double calculatearea(double radius) {
        return Math.PI * radius * 2;
    }
    @Override
    public double calculatearea() {
        return Math.PI * radius * 2;
    }
}

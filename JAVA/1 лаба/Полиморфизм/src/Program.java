public class Program {

    public static void main(String[] args) {
        Shape[] shapes = {new Circle(5), new Rectangle(4, 6), new TriangleShape(3, 4)};
        ((Circle) shapes[0]).calculatearea(5);

        double totalArea = 0;
        for (Shape shape : shapes) {
            totalArea += shape.calculatearea();
            System.out.println(shape.getClass().getSimpleName() + " Area: " + shape.calculatearea());
        }
        System.out.println("Total Area: " + totalArea);
    }
}


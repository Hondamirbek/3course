import java.util.*;

public class Main {
    public static void main(String[] args) {

        List<Product> catalog = new ArrayList<>();

        catalog.add(new Product("Laptop", 1000, 4.5));
        catalog.add(new Product("Phone", 700, 4.8));
        catalog.add(new Product("Tablet", 500, 4.2));
        catalog.add(new Product("Monitor", 300, 4.6));

        // 🔥 универсальный метод сортировки
        sortAndPrint(catalog, "name", false);
        System.out.println();

        sortAndPrint(catalog, "price", true);
        System.out.println();

        sortAndPrint(catalog, "rating", false);
    }

    // метод с лямбдой
    public static void sortAndPrint(List<Product> list, String sortBy, boolean reverse) {

        Comparator<Product> comparator;

        switch (sortBy) {
            case "name":
                comparator = (p1, p2) -> p1.getName().compareTo(p2.getName());
                break;
            case "price":
                comparator = (p1, p2) -> Double.compare(p1.getPrice(), p2.getPrice());
                break;
            case "rating":
                comparator = (p1, p2) -> Double.compare(p1.getRating(), p2.getRating());
                break;
            default:
                return;
        }

        if (reverse) {
            comparator = comparator.reversed();
        }

        Collections.sort(list, comparator);
        
        for (Product p : list) {
            System.out.println(p);
        }
    }
}
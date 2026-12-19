import java.util.*;

class ProductService {
    private List<Product> products = new ArrayList<>();

    public ProductService() {
        products.add(new Product("Ноутбук", 1000, 4.5, 5));
        products.add(new Product("Телефон", 700, 4.7, 10));
        products.add(new Product("Наушники", 150, 4.2, 3));
    }

    public void showAll() {
        for (int i = 0; i < products.size(); i++) {
            System.out.println(i + ". " + products.get(i));
        }
    }

    public List<Product> getProducts() {
        return products;
    }

    public void sort(Comparator<Product> comparator) {
        products.sort(comparator);
    }

    public static Comparator<Product> BY_NAME =
            (p1, p2) -> p1.getName().compareTo(p2.getName());

    public static Comparator<Product> BY_PRICE =
            (p1, p2) -> Double.compare(p1.getPrice(), p2.getPrice());

    public static Comparator<Product> BY_RATING =
            (p1, p2) -> Double.compare(p1.getRating(), p2.getRating());
}
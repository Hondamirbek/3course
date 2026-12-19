import java.util.*;

class Cart {
    private Map<Product, Integer> items = new HashMap<>();

    public void add(Product product, int amount) {
        items.put(product, items.getOrDefault(product, 0) + amount);
    }

    public void show() {
        if (items.isEmpty()) {
            System.out.println("Корзина пустая");
            return;
        }

        items.forEach((product, count) -> {
            System.out.println(product.getName() + " x " + count + " = " + (product.getPrice() * count));
        });

        System.out.println("ИТОГО: " + getTotal());
    }

    public double getTotal() {
        return items.entrySet().stream()
                .mapToDouble(e -> e.getKey().getPrice() * e.getValue())
                .sum();
    }

    public Map<Product, Integer> getItems() {
        return items;
    }

    public void clear() {
        items.clear();
    }
}
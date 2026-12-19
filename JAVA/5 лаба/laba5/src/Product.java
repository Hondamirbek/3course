public class Product {
    String name;
    String category;
    double price;

    public Product(String name, String category, double price)
    {
        this.name = name;
        this.category = category;
        this.price = price;
    }
    public String getName() {
        return name;
    }
    public String getCategory() {
        return category;
    }
    public double getPrice() {
        return price;
    }

    @Override
    public String toString() {
        return "Имя " + name + " Категория " + category + " Цена " + price;
    }
}

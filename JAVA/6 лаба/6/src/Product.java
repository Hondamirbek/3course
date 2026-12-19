public class Product {
    private String name;
    private String category;
    private double price;
    private double costPrice;
    private int quantity;
    private String arrivalMonth;

    public Product(String name, String category, double price, double costPrice,
                   int quantity, String arrivalMonth) {
        this.name = name;
        this.category = category;
        this.price = price;
        this.costPrice = costPrice;
        this.quantity = quantity;
        this.arrivalMonth = arrivalMonth;
    }

    public String getName()         { return name; }
    public String getCategory()     { return category; }
    public double getPrice()        { return price; }
    public double getCostPrice()    { return costPrice; }
    public int getQuantity()        { return quantity; }
    public String getArrivalMonth() { return arrivalMonth; }

    @Override
    public String toString() {
        return "Product{name='" + name + "', category='" + category + "', price=" + price + "}";
    }
}
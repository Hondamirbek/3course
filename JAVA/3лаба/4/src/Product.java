class Product {
    private String name;
    private double price;
    private double rating;
    private int quantity; // 🔥 новое поле

    public Product(String name, double price, double rating, int quantity) {
        this.name = name;
        this.price = price;
        this.rating = rating;
        this.quantity = quantity;
    }

    public String getName() { return name; }
    public double getPrice() { return price; }
    public double getRating() { return rating; }
    public int getQuantity() { return quantity; }

    public void decreaseQuantity(int amount) {
        quantity -= amount;
    }

    public void increaseQuantity(int amount) {
        quantity += amount;
    }

    @Override
    public String toString() {
        return name + " | Цена: " + price + " | Рейтинг: " + rating + " | Остаток: " + quantity;
    }
}
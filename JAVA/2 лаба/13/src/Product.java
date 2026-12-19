class Product {
    private String name;
    private double price;
    private String category;
    private int ageRating;
    
    public Product(String name, double price, String category, int ageRating) {
        this.name = name;
        this.price = price;
        this.category = category;
        this.ageRating = ageRating;
    }
    
    public String getName() {
        return name;
    }
    
    public double getPrice() {
        return price;
    }
    
    public String getCategory() {
        return category;
    }
    
    public int getAgeRating() {
        return ageRating;
    }
    
    @Override
    public String toString() {
        return String.format("Product{name='%s', price=%.2f, category='%s', ageRating=%d}",
                name, price, category, ageRating);
    }
}
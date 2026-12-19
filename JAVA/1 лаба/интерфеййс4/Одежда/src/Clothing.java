public abstract class Clothing {
    private Size size;
    private double price;
    private String color;
    
    public Clothing(Size size, double price, String color) {
        this.size = size;
        this.price = price;
        this.color = color;
    }
    
    public Size getSize() {
        return size;
    }
    
    public double getPrice() {
        return price;
    }
    
    public String getColor() {
        return color;
    }
    
    @Override
    public String toString() {
        return getClass().getSimpleName() + ": размер " + size + 
               " (" + size.getDescription() + ", EU " + size.getEuroSize() + 
               "), цвет " + color + ", цена " + price + " руб.";
    }
}
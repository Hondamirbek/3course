public class Dress extends Clothing implements WomenClothing, Kid_clothes {
    
    public Dress(Size size, double price, String color) {
        super(size, price, color);
    }
    
    @Override
    public void dressWomen() {
        System.out.println("Платье: " + this);
    }

    @Override
    public void dressKid() {
        System.out.println("Детское платье: " + this);
    }
}
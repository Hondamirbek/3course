public class Pants extends Clothing implements MenClothing, WomenClothing, Kid_clothes {
    
    public Pants(Size size, double price, String color) {
        super(size, price, color);
    }
    
    @Override
    public void dressMan() {
        System.out.println("Мужские штаны: " + this);
    }
    
    @Override
    public void dressWomen() {
        System.out.println("Женские штаны: " + this);
    }

    @Override
    public void dressKid() {
        System.out.println("Детские штаны: " + this);
    }
}
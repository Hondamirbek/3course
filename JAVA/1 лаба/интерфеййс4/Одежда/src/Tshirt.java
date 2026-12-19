public class Tshirt extends Clothing implements MenClothing, WomenClothing, Kid_clothes {
    
    public Tshirt(Size size, double price, String color) {
        super(size, price, color);
    }
    
    @Override
    public void dressMan() {
        System.out.println("Мужская футболка: " + this);
    }
    
    @Override
    public void dressWomen() {
        System.out.println("Женская футболка: " + this);
    }

    @Override
    public void dressKid() {
        System.out.println("Детская футболка: " + this);
    }
}

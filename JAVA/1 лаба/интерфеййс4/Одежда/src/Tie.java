public class Tie extends Clothing implements MenClothing, Kid_clothes {
    
    public Tie(Size size, double price, String color) {
        super(size, price, color);
    }
    
    @Override
    public void dressMan() {
        System.out.println("Мужской галстук: " + this);
    }

    @Override
    public void dressKid() {
        System.out.println("Детский галстук: " + this);
    }
}
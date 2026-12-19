public class Category {
    private int id;
    private String name;
    private Product[] products;
    public Category(int id, String name, Product[] products) {
        this.id = id;
        this.name = name;
        this.products = products;
    }
    
    public int getId() { return id; }
    public String getName() { return name; }
    public Product[] geProducts() {return products;}
    
    public boolean updateProductQuanity(int productid, int newQuantity) {
        for (int i = 0; i < products.length; i++) {
            if (products[i].getId() == productid) {
                if (products[i] instanceof electronicsproduct) {
                    ((electronicsproduct)products[i]).setquantity(newQuantity);
                }
                else if (products[i] instanceof bookproduct) {
                    ((bookproduct)products[i]).setquantity(newQuantity);
                }
                else if (products[i] instanceof clothingproduct) {
                    ((clothingproduct)products[i]).setquantity(newQuantity);
                }
                return true;
            }
        }
        return false;
    }

    public int getProductQuantity(int productid){
        for (int i = 0; i < products.length; i++) {
            if (products[i].getId() == productid) {
                if (products[i] instanceof electronicsproduct) {
                    return ((electronicsproduct)products[i]).getquantity();
                }
                else if (products[i] instanceof bookproduct) {
                    return ((bookproduct)products[i]).getquantity();
                }
                else if (products[i] instanceof clothingproduct) {
                    return ((clothingproduct)products[i]).getquantity();
                }
            }
        }
        return 0;
    }
    @Override
    public String toString() {
        return id + ". " + name;
    }
}
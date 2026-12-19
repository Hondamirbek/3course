public class clothingproduct extends Product {
    
    private String size;
    private String materials;
    private int quantity;

    public clothingproduct(int id, String name, double price, String size, String materials, int quantity){
        super(id, name, price);
        this.size = size;
        this.materials = materials;
        this.quantity = quantity;
    }

    public String getsize(){
        return size;
    }
    public String getmaterials(){
        return materials;
    }
    public int getquantity(){
        return quantity;
    }
    public void setquantity(int quantity){
        this.quantity = quantity;
    }
    
    @Override
    public String toString() {
        return super.toString() + "(Размер " + size +", " + materials + "материал.) - в наличии: " + quantity + " шт.";
    }
}

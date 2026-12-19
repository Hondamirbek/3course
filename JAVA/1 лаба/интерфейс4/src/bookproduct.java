public class bookproduct extends Product {
    private String author;
    private int pages;
    private int quantity;

    public bookproduct(int id, String name, double price, String author,int pages, int quantity){
        super(id, name, price);
        this.author = author;
        this.pages = pages;
        this.quantity = quantity;
    }

    public String getauthor(){
        return author;
    }
    public int getpages(){
        return pages;
    }
    public int getquantity(){
        return quantity;
    }
    public void setquantity(int quantity){
        this.quantity = quantity;
    }
    
    @Override
    public String toString() {
        return super.toString() + "(автор " + author +", " + pages + "стр.) - в наличии: " + quantity + " шт.";
    }
}

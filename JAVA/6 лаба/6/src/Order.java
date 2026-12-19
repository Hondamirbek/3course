public class Order {
    private Product product;
    private int qty;
    private String month;
    private String status;

    public Order(Product product, int qty, String month, String status) {
        this.product = product;
        this.qty = qty;
        this.month = month;
        this.status = status;
    }

    public Product getProduct() { return product; }
    public int getQty()         { return qty; }
    public String getMonth()    { return month; }
    public String getStatus()   { return status; }
}
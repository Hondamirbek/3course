public class electronicsproduct extends Product {
    private int WarranryMonths;
    private int quantity;

    public electronicsproduct(int id, String name, double price, int WarranryMonths, int quantity){
        super(id,name,price);
        this.WarranryMonths = WarranryMonths;
        this.quantity = quantity;
    }

    public int getWarranryMonths(){
        return WarranryMonths;
    }
        public int getquantity (){
        return quantity;
    }

    public void setquantity(int quantity){
        this.quantity = quantity;
    }

    @Override
    public String toString() {
        return super.toString() + "(гарантия " + WarranryMonths + "месяц.) - в наличии: " + quantity + " шт.";
    }
}

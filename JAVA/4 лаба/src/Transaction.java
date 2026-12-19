public class Transaction {
   double amount;
    

    public Transaction(double amount){
        this.amount = amount;
    }

    public double getAmount() {
        return amount;
    }

    @Override
    public String toString() {
        return " Cумма операции" + amount;
    }
}

public class Computer extends Appliance {
    public Computer(String name, int power) {
        super(name, power);
    }
    @Override
    public String getType() {
        return "Computer";
    }

    public void compute() {
        System.out.println("Computing...");
    }
}

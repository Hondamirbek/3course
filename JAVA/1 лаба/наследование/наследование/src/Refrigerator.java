public class Refrigerator extends Appliance {
    public Refrigerator(String name, int power) {
        super(name, power);
    }
    @Override
    public String getType() {
        return "Refrigerator";
    }

    public void cool() {
        System.out.println("Cooling food...");
    }
}

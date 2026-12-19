public class TV extends Appliance {
    public TV(String name, int power) {
        super(name, power);
    }
    @Override
    public String getType() {
        return "TV";
    }
    public void watch() {
        System.out.println("Watching TV...");
    }
}

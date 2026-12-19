public abstract class Appliance {
    protected String name;
    protected int power;
    protected boolean pluggedIn;

    public Appliance(String name, int power) {
        this.name = name;
        this.power = power;
        this.pluggedIn = false;
    }
    public void plugIn() {
        pluggedIn = true;
        System.out.println(name + " is now plugged in.");
    }
    public void unplug() {
        pluggedIn = false;
        System.out.println(name + " is now unplugged.");
    }
    public int getPower() {
        return power;
    }   
    public boolean isPluggedIn() {
        return pluggedIn;
    }
    public String getName() {
        return name;
    }
    public abstract String getType();
}

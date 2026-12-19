public class HeavyBox {
    
    private String name;
    private int weight; 

    public HeavyBox(String name, int weight) {
        this.name = name;
        this.weight = weight;
    }

    public int getWeight() {
        return weight;
    }
    public String getName(){
        return name;
    }

    @Override
    public String toString() {
        return name + " (" + weight + "g)";
    }
}

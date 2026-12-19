
class HeavyBox {
    private int weight;
    private String name;
    
    public HeavyBox(int weight, String name) {
        this.weight = weight;
        this.name = name;
    }
    
    public int getWeight() {
        return weight;
    }
    
    public void setWeight(int weight) {
        this.weight = weight;
    }
    
    public String getName() {
        return name;
    }
    
    @Override
    public String toString() {
        return "HeavyBox{name='" + name + "', weight=" + weight + "}";
    }
}

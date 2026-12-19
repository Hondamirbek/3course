class Fruit{
    String name;
    int weight;
    public Fruit(String name, int weight){
        this.name = name;
        this.weight = weight;
    }

    @Override
    public int hashCode(){
        return name.hashCode() + weight;
    }

    @Override
    public boolean equals(Object obj){
        Fruit f = (Fruit) obj;
        return name.equals(f.name) && weight == f.weight;    
    }

    @Override
    public String toString(){
        return name + weight;
    }

}
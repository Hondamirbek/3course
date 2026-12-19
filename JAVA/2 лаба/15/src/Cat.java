class Cat extends Pet {
    private boolean isIndoor; // домашняя кошка или уличная
    
    public Cat(String name, int age, String color, boolean isIndoor) {
        super(name, age, color);
        this.isIndoor = isIndoor;
    }
    
    @Override
    public String makeSound() {
        return "Мяу-мяу";
    }
    
    public boolean isIndoor() {
        return isIndoor;
    }
    
    public void purr() {
        System.out.println(name + " мурлыкает: Мур-мур-мур...");
    }
}
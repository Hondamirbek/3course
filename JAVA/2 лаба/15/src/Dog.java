
class Dog extends Pet {
    private String breed; // порода
    
    public Dog(String name, int age, String color, String breed) {
        super(name, age, color);
        this.breed = breed;
    }
    
    @Override
    public String makeSound() {
        return "Гав-гав";
    }
    
    public String getBreed() {
        return breed;
    }
    
    public void wagTail() {
        System.out.println(name + " виляет хвостом!");
    }
}

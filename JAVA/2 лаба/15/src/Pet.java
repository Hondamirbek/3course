

abstract class Pet {
    protected String name;
    protected int age;
    protected String color;
    
    public Pet(String name, int age, String color) {
        this.name = name;
        this.age = age;
        this.color = color;
    }
    
    public String getName() {
        return name;
    }
    
    public int getAge() {
        return age;
    }
    
    public String getColor() {
        return color;
    }
    
    // Абстрактный метод, который будут реализовывать наследники
    public abstract String makeSound();
    
    @Override
    public String toString() {
        return String.format("%s{name='%s', age=%d, color='%s', sound='%s'}",
                getClass().getSimpleName(), name, age, color, makeSound());
    }
}


// Дополнительный класс для демонстрации различных способов работы с Map

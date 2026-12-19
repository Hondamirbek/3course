import java.util.Objects;

public class Person {
    String name;
    int age;

    public Person(String name, int age){
        this.name = name;
        this.age = age;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof Person)) return false;

        Person p = (Person) o;
        return age == p.age && name.equals(p.name);
    }
    @Override
    public int hashCode() {
        return Objects.hash(name,age);
    }

    public String getName() {
        return name;
    }

    public int getAge() {
        return age;
    }

    @Override
    public String toString() {
        return "Имя " + name + " Возраст " + age;
    }
}

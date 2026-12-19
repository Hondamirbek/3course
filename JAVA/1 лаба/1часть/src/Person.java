public class Person {

    private String fullName;
    private int age;
    private String address;

    public Person() {
        this.fullName = "Исмадияр Джамалиддиний";
        this.age = 20;
        this.address = "ул. Ленина, д. 10";
    }

    public Person(String fullName, int age, String address) {
        this.fullName = fullName;
        this.age = age;
        this.address = address;
    }

    public String getAddress() {
        return address;
    }
    public void setAddress(String address) {
        this.address = address;
    }
    public String getFullName() {
        return fullName;
    }
    public void setFullName(String fullName) {
        this.fullName = fullName;
    }   
    public int getAge() {
        return age;
    }
    public void setAge(int age) {
        this.age = age;
    }
    public void move() {
        System.out.println(fullName + " двигается");
    }

    public void talk() {
        System.out.println(fullName + " говорит");
    }

    public void main(String[] args) {

        Person person1 = new Person();
        Person person2 = new Person("Эгамов Хондамир", 20, "ул. Пушкина, д. 5");
        
        System.out.println("Имя: " + person1.getFullName() + ", Возраст: " + person1.getAge() + ", Адрес: " + person1.getAddress());
        System.out.println("Имя: " + person2.getFullName() + ", Возраст: " + person2.getAge() + ", Адрес: " + person2.getAddress());
        person1.move();
        person1.talk();

        person2.move();
        person2.talk();
    }
}

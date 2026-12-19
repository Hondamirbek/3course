public class programs {
    public static void main(String [] args) {
        Person person1 = new Person();
        Person person2 = new Person("Эгамов Хондамир", 20, "ул. Пушкина, д. 5");
        
        person1.setFullName("Барзуев Актан");
        person1.setAge(19);
        person1.setAddress("ул. Ленина, д. 15");
        System.out.println("Имя: " + person1.getFullName() + ", Возраст: " + person1.getAge() + ", Адрес: " + person1.getAddress());
        System.out.println("Имя: " + person2.getFullName() + ", Возраст: " + person2.getAge() + ", Адрес: " + person2.getAddress());
        person1.move();
        person1.talk();

        person2.move();
        person2.talk();
    }
}

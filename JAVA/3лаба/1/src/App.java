import java.util.ArrayList;
import java.util.List;
import java.util.Random;
import java.util.function.BiFunction;
import java.util.function.Consumer;
import java.util.function.Function;
import java.util.function.Predicate;
import java.util.function.Supplier;

public class App {
    public static void main(String[] args) throws Exception {
        Predicate<Person> isAdult = p -> p.getAge() < 20;
        Supplier<Person> randomSupplier = () -> new Person("Tima7", new Random().nextInt(50));
        BiFunction<Person, Person, Integer> adder = (p1, p2) -> p1.getAge() + p2.getAge();
        Function<Person, Integer> length = (s) -> {
            int len = s.getName().length();
            return len;
        };

        Person p1 = new Person("Tima", 18);
        System.out.println(isAdult.test(p1));

        List<Person> persons = new ArrayList<>();
        persons.add(new Person("Tima1", 20));
        persons.add(new Person("Tima2", 18));
        persons.add(new Person("Tima3", 19));
        persons.add(new Person("Tima4", 22));
        
        List<Person> person = new ArrayList<>();
        
        for (Person personss : persons) {
            if (isAdult.test(personss)) {
                person.add(personss);
            }
        }
        System.out.println("\n1: Вывод четных возрастов \n");
        System.out.println(person);
        //___________________________________________________________
        Consumer<Person> greeter = p -> System.out.println("Подходит " + p.getName() + p.getAge()+"!");

        System.out.println("\n2: Вывод приветствий \n");
        greeter.accept(p1);
        //_________________________________________________________________________

        System.out.println("Random age "+randomSupplier.get());
        
        //_____________________________________
        
        System.out.println("4: Сложение двух возрастов\n");
        Integer result = adder.apply(persons.get(0), persons.get(1));
        System.out.println(persons.get(0).getAge() + " + " + persons.get(1).getAge() + " = " + result + "\n");
        //______________________________________________________

        System.out.println("5: Длина Имени");
        System.out.println(length.apply(p1));


        for (int i = 0; i < 5; i++) {
            Person p = randomSupplier.get();
            if(isAdult.test(p)){
                greeter.accept(p);
            }
            else{
                System.out.println("Не пододит по критерии " + p);
            }
        }

    }
}

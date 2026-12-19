import java.util.*;
import java.util.stream.Collectors;
import java.util.function.*;
import java.util.stream.Collector;


class Main {
    public static void main() {
        //1
        List<String> list = List.of("Java", "Stream", "API");
        List<Person> persons = List.of(
                new Person("User1", 20),
                new Person("User15", 30),
                new Person("User2", 33),
                new Person("User15", 50),
                new Person("User18", 20),
                new Person("User18", 20),
                new Person("User1", 20)
        );

        List<Person> result = persons.stream()
                .collect(Collectors.toList());
        System.out.println(result);
        //--------------------------------
        //2

        Set<Person> uniq = persons.stream()
                                .collect(Collectors.toSet());
        System.out.println("Уникальные persons :" + uniq);
        //---------------------------------------------
        //3
        String list2 = persons.stream()
                .map(x -> x.getName().toUpperCase() + " "+x.getAge())
                .collect(Collectors.joining(" ,"));
        System.out.println(list2);
        //--------------------------------------------
        //4
        IntSummaryStatistics statistics = persons.stream()
                .collect(Collectors.summarizingInt(Person::getAge));
        System.out.println("Сумма " + statistics.getSum());
        System.out.println("Max " + statistics.getMax());
        System.out.println("Min " + statistics.getMin());
        System.out.println("Average " + statistics.getAverage());
        System.out.println("Count " + statistics.getCount());
        //--------------------------------------------------
        //5
        Person[] str = persons.stream()
                .toArray(Person[]::new);
        System.out.println(Arrays.toString(str));
        System.out.println(str[0]);
        //--------------------------------------------------
        //6

        List<Product> products = List.of(
                new Product("Laptop", "Electronics", 1200),
                new Product("Phone", "Electronics", 800),
                new Product("Bread", "Food", 80),
                new Product("Bread", "Food", 60),
                new Product("Milk", "Food", 110),
                new Product("Milk", "Food", 80),
                new Product("T-Shirt", "Clothing", 2000),
                new Product("T-Shirt", "Clothing", 200)
        );
        Map<String, List<Product>> group = products.stream()
                .collect(Collectors.groupingBy(Product::getCategory,
                        Collectors.collectingAndThen(
                                Collectors.toList(),
                                x -> {
                                    x.sort(Comparator.comparing(Product::getPrice));
                                return x;
                                }
                        )));
        group.forEach((category, listx) -> {
            System.out.println(category + ": " + listx);
        });
        //------------------------------------------------------------------------
        //7

        long count = persons.stream()
                        .collect(Collectors.filtering(x -> x.getAge() > 30, Collectors.counting()));
        System.out.println("Количество людей у которых возраст больше 30 " + count);

        //---------------------------------------------------------------------------------
        //8
        Map<String, Product> result1 = products.stream()
                .collect(Collectors.groupingBy(Product::getCategory, Collectors.collectingAndThen(Collectors.maxBy(Comparator.comparing(Product::getPrice)),Optional::get)));
        System.out.println(result1);

        Map<Integer, List<String>> resultt = persons.stream()
                .collect(Collectors.groupingBy(Person::getAge, Collectors.mapping(Person::getName, Collectors.toList())));

        resultt.forEach((age, name) -> System.out.println(age + ":" + name));

        Map<String, Person> map = persons.stream()
                .collect(Collectors.toMap(
                        Person::getName,
                        u -> u,
                        (u1, u2) -> u1
                ));
        //----------------------------------------------------------------------------------
        //9
        Map<Integer, List<String>> pers = persons.stream()
                .collect(Collectors.groupingBy(
                        Person::getAge,
                        Collectors.mapping(
                                Person::getName,
                                Collectors.toList()
                        )
                ));
        System.out.println(pers);
    //---------------------------------------------------------------------------------------
        //10
        Map<Boolean, List<Person>> resulte = persons.stream()
                .collect(Collectors.partitioningBy(n -> n.getAge() % 2 == 0));
        System.out.println(resulte);
        //----------------------------------------------------------------
        //11
        Map<String, Integer> map1 = persons.stream()
                .collect(Collectors.toMap(
                        Person::getName,
                        Person::getAge,
                        Integer::max
                ));
        System.out.println(map1);
        //--------------------------------------------------------------------
        //12
        List<String> words = List.of("Hello", "world", "HELLO", "Java", "java");

        int resulttt = map.values().stream()
                .collect(uniquePersonCount());

        System.out.println(resulttt);
        //-----------------------------------------------------------------------
        //13
        List<Event> events = List.of(
                new Event(3000, "ERROR_500"),
                new Event(1000, "INFO_200"),
                new Event(2000, "WARN_300")
        );

        List<String> result2 = events.stream()
                .sorted(Comparator.comparing(Event::getTimestamp)) // сортировка
                .map(Event::getData)                               // преобразование
                .collect(Collectors.toList());                     // сбор

        System.out.println(result2);

    }
    public static Collector<Person, Set<Person>, Integer> uniquePersonCount() {
        return new Collector<>() {

            public Supplier<Set<Person>> supplier() {
                return HashSet::new;
            }

            public BiConsumer<Set<Person>, Person> accumulator() {
                return Set::add;
            }

            public BinaryOperator<Set<Person>> combiner() {
                return (s1, s2) -> {
                    s1.addAll(s2);
                    return s1;
                };
            }

            public Function<Set<Person>, Integer> finisher() {
                return Set::size;
            }

            public Set<Characteristics> characteristics() {
                return Set.of();
            }
        };
    }
}
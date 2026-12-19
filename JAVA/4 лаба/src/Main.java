import java.text.Collator;
import java.util.Arrays;
import java.util.Comparator;
import java.util.List;
import java.util.Optional;
import java.util.stream.Collectors;
import java.util.stream.IntStream;
import java.util.stream.Stream;
import java.util.*;
import java.nio.file.*;
import java.io.IOException;

public class Main {
    public static void main(String[] args) {
//1
        List<Integer> number = Arrays.asList(1,2,3,4,5,6,7,8);

        int Sum = number.stream()
                    .filter(n -> n % 2 == 0 && n > 3)
                    .map(n -> n * n)
                    .peek(System.out::println)
                    .reduce(0, Integer::sum);
        System.out.println("Summ " + Sum);

         List<Person> persons = Arrays.asList(new Person("Atayyyy", 31),new Person("Aktannn", 34),new Person("Ismadiyar", 31),new Person("Urmat", 21),new Person("Nadim",21));
        List<Person> persons2 = Arrays.asList(new Person("Atay", 22),new Person("Aktan", 22),new Person("Ismadiyar", 21),new Person("Urmat", 21),new Person("Nadim",21));

         persons.stream()
                 .filter(x -> x.age > 20)
                 .map(x -> x.name.startsWith("A")
                         ? new  Person(x.name.toLowerCase(),x.age + 5)
                         : new  Person(x.name.toUpperCase(),x.age + 1))
                 .forEach(System.out::println);
//__________________________________________________________________
//2
         Person max1 = persons.stream()
                     .max(Comparator.comparing(Person::getAge))
                     .orElseThrow();
         System.out.println("max"+max1);

// //___________________________________________________________________
//3
        List<String> words =
        Arrays.asList("aple", "bana", "chry", "date","aple", "bana", "chry", "date");

        List<String> words2 =
        Arrays.asList("aplee", "vbana", "chry", "date","apele", "banaa", "chry", "date");

         persons.stream()
                 .map(x -> x.name.toUpperCase())
                 .filter(x -> x.length() > 5)
                 .limit(3)
                 .forEach(System.out::println);
// //____________________________________________________________
//4
                 persons.stream()
                 .sorted(Comparator.comparing(Person::getAge))
                 .limit(3)
                 .forEach(System.out::println);
//___________________________________________________________
//5-6
        List<Transaction> transactions = Arrays.asList(new Transaction(2000),new Transaction(2500),new Transaction(1200));

        persons.stream()
                 .map(x -> x.name.contains("Atay")
                          ? x.name.replace("Atay", "atay")
                          : x)
                 .forEach(System.out::println);

         List<Person> result = Stream.concat(persons.stream(), persons2.stream())
                                         .distinct()
                                         .sorted(Comparator.comparing(Person::getName))
                                         .toList();
         System.out.println("Result" + result);

//         Map<Person,Transaction> result1 = transactions.stream()
//                 .collect(Collectors.toMap(x -> x.person, x -> x,(x1, x2) -> x2));
//        System.out.println("Map " + result1);

        Map<Person, Transaction> result3 =
                IntStream.range(0, Math.min(persons.size(), transactions.size()))
                        .boxed()
                        .collect(Collectors.toMap(
                                i -> persons.get(i),
                                i -> transactions.get(i)
                        ));
        System.out.println("Map " + result3);
//_____________________________________________________
//7
        Double summ = transactions.stream()
                        .map(Transaction::getAmount)
                        .reduce(0.0, Double::sum);
        System.out.println("Сумма транзакции"+summ);

        Transaction min = transactions.stream()
                        .min(Comparator.comparing(Transaction::getAmount))
                        .orElse(null);
        System.out.println("Min транзакция "+min);

        Transaction max = transactions.stream()
                .max(Comparator.comparing(Transaction::getAmount))
                .orElse(null);
        System.out.println("Max транзакция "+max);

        double avg = transactions.stream()
                .mapToDouble(Transaction::getAmount)
                .average()
                .orElse(0);
        System.out.println("Средняя транзакция "+avg);

        DoubleSummaryStatistics res = transactions.stream()
                .mapToDouble(Transaction::getAmount)
                .summaryStatistics();
        System.out.println("Сумма: " + res.getSum());
        System.out.println("Мин: " + res.getMin());
        System.out.println("Макс: " + res.getMax());
        System.out.println("Среднее: " + res.getAverage());
        System.out.println("Количество: " + res.getCount());

//_______________________________________________________________________
//8
        List<String> list =
        Arrays.asList("aple", "bana", "chry", null,"aple",null, "bana", null, "date");

        list.stream()
                .map(s -> Optional.ofNullable(s))
                .filter(Optional::isPresent)
                .map(Optional::get)
                .filter(s -> !s.isEmpty())
                .forEach(System.out::println);

        Optional<Person> personss = persons.stream()
                .filter(x -> x.name.length() >= 7 &&  x.age >= 30)
                .findAny();
        System.out.println("Result " + personss.orElse(null));

        List<Person> resultt = persons2.stream()
                .filter(x -> x.name.length() >= 7 && x.age >= 30)
                .toList();
        resultt.forEach(System.out::println);

        Person personsss = persons.stream()
                .filter(x -> x.name.length() >= 7 && x.age >= 30)
                .findAny()
                .orElse(null);
        System.out.println(personsss);

//_____________________________________________________________________________________
//9
        List<List<Integer>> listOfLists = Arrays.asList(
        Arrays.asList(1, 2, 3),
        Arrays.asList(4, 5),
        Arrays.asList(6, 7, 8)
            );
        listOfLists.stream()
        .flatMap(List::stream)
        .forEach(System.out::println);

//10
        try(var lines = Files.lines(Path.of("text.txt"))) {
            long count = lines
                    .map(String::toLowerCase)
                    .mapToLong(line -> line.split("optional",-1).length - 1)
                    .sum();
            System.out.println("Количество " + summ);
        }
        catch (IOException e) {
            e.printStackTrace();
        }

    }
}

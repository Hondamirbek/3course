import java.util.function.Supplier;
import java.util.function.Predicate;
import java.util.*;

public class LazyList<T> {

    private final T head;
    private final Supplier<LazyList<T>> tail;

    public LazyList(T head, Supplier<LazyList<T>> tail) {
        this.head = head;
        this.tail = tail;
    }

    public T head() {
        return head;
    }

    public LazyList<T> tail() {
        return tail.get();
    }

    public T get(int index) {
        if (index == 0) return head;
        return tail().get(index - 1);
    }

    public LazyList<T> filter(Predicate<T> predicate) {
        if (predicate.test(head)) {
            return new LazyList<>(
                head,
                () -> tail().filter(predicate)
            );
        } else {
            return tail().filter(predicate);
        }
    }

    public static void main(String[] args) {
        
        List<Person> list = Arrays.asList(
        new Person("Ali", 25),
        new Person("Bekzod", 30),
        new Person("John", 18),
        new Person("Anna", 22),
        new Person("Alibek", 25),
        new Person("Bekzod1", 35),
        new Person("John1", 28),
        new Person("Anna1", 22)
        );

        LazyList<Person> personList = fromList(list, 0);
        LazyList<Person> evens = personList.filter(x -> x.name.length() <= 5 && x.age >20 );

        System.out.println(evens.get(0));
        System.out.println(evens.get(1));
        System.out.println(evens.get(2));
        System.out.println(evens.get(3));
        List<String> words = new ArrayList<>(Arrays.asList(
            "banana", "apple", "cherry", "date"
        ));

        words.sort(String::compareTo);
        System.out.println(words);
    }

    public static <T> LazyList<T> fromList(List<T> list, int index) {
    if (index >= list.size()) return null;

    return new LazyList<>(
        list.get(index),
        () -> fromList(list, index + 1)
    );
}

}
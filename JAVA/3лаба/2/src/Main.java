import java.util.*;
import java.util.function.*;

public class Main {

    public static void main(String[] args) {

        List<Student> students = new ArrayList<>();

        students.add(new Student("Ali", "A1", 1, Arrays.asList(4, 5, 3)));
        students.add(new Student("Bek", "A1", 1, Arrays.asList(2, 3, 2)));
        students.add(new Student("John", "A2", 2, Arrays.asList(5, 5, 5)));
        students.add(new Student("Sara", "A2", 2, Arrays.asList(3, 3, 3)));

        students.removeIf(s -> {
            if (s.getAverage() < 3) {
                return true;
            } else {
                s.nextCourse();
                return false;
            }
        });

        BiConsumer<List<Student>, Integer> printStudents = (list, course) -> {
            for (Student s : list) {
                if (s.getCourse() == course) {
                    System.out.println(s.getName());
                }
            }
        };

        System.out.println("Студенты 2 курса:");
        printStudents.accept(students, 2);
    }
}

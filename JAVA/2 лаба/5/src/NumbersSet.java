import java.util.HashSet;
import java.util.Set;
import java.util.Random;

public class NumbersSet {
    public static void main(String[] args) {
        Set<Integer> numbersSet = new HashSet<>();
        Random random = new Random();

        while (numbersSet.size() < 20) {
            int number = random.nextInt(50) + 1;
            numbersSet.add(number);
        }

        System.out.println("Исходное множество (20 чисел):");
        System.out.println(numbersSet);
        System.out.println("Размер: " + numbersSet.size());

        numbersSet.removeIf(number -> number > 10);

        System.out.println("\nМножество после удаления чисел > 10:");
        System.out.println(numbersSet);
        System.out.println("Размер: " + numbersSet.size());

        boolean allLessOrEqual10 = true;
        for (int n : numbersSet) {
            if (n > 10) {
                allLessOrEqual10 = false;
                break;
            }
        }

        System.out.println("Все числа <= 10: " + allLessOrEqual10);
    }
}
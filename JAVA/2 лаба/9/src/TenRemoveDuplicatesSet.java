import java.util.Arrays;
import java.util.LinkedHashSet;
import java.util.Set;
import java.util.Scanner;

public class TenRemoveDuplicatesSet {
    public static void main(String[] args) {
        Scanner scanner = new Scanner(System.in);
        
        System.out.println("Введите набор чисел через запятую (например: 1, 2, 3, 4, 4, 5):");
        String input = scanner.nextLine();
        
        // Разделяем строку по запятой с возможными пробелами
        String[] numbersArray = input.split("\\s*,\\s*");
        
        // Используем LinkedHashSet для сохранения порядка и удаления дубликатов
        Set<String> uniqueNumbers = new LinkedHashSet<>(Arrays.asList(numbersArray));
        
        // Преобразуем обратно в строку
        String result = String.join(", ", uniqueNumbers);
        
        System.out.println("Результат после удаления повторений:");
        System.out.println(result);
        
        scanner.close();
    }
}
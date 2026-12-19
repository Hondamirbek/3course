import java.util.ArrayList;
import java.util.List;

public class HeavyBoxDemo {
    public static void main(String[] args) {
        List<HeavyBox> boxes = new ArrayList<>();

        boxes.add(new HeavyBox(10, "Ящик №1"));
        boxes.add(new HeavyBox(20, "Ящик №2"));
        boxes.add(new HeavyBox(30, "Ящик №3"));
        boxes.add(new HeavyBox(40, "Ящик №4"));
        boxes.add(new HeavyBox(50, "Ящик №5"));
        
        System.out.println("=== 1. ИСХОДНЫЙ СПИСОК ===");
        printBoxes(boxes);
    
        if (!boxes.isEmpty()) {
            HeavyBox firstBox = boxes.get(0);
            firstBox.setWeight(1);
            System.out.println("\n=== 2. ПОСЛЕ ИЗМЕНЕНИЯ ВЕСА ПЕРВОГО ЯЩИКА ===");
            System.out.println("Первый ящик теперь: " + firstBox);
        }
        
        if (!boxes.isEmpty()) {
            HeavyBox removedBox = boxes.remove(boxes.size() - 1);
            System.out.println("\n=== 3. ПОСЛЕ УДАЛЕНИЯ ПОСЛЕДНЕГО ЯЩИКА ===");
            System.out.println("Удален: " + removedBox);
            System.out.println("Осталось ящиков: " + boxes.size());
            printBoxes(boxes);
        }
        
        
        System.out.println("\n=== 4. ПОЛУЧЕНИЕ МАССИВА ТРЕМЯ СПОСОБАМИ ===");
        
        System.out.println("\n--- Способ 1: toArray(new HeavyBox[0]) ---");
        HeavyBox[] array1 = boxes.toArray(new HeavyBox[0]);
        System.out.println("Массив получен, длина: " + array1.length);
        System.out.println("Элементы массива:");
        for (HeavyBox box : array1) {
            System.out.println("  " + box);
        }
        
        System.out.println("\n--- Способ 2: toArray(new HeavyBox[boxes.size()]) ---");
        HeavyBox[] array2 = boxes.toArray(new HeavyBox[boxes.size()]);
        System.out.println("Массив получен, длина: " + array2.length);
        System.out.println("Элементы массива:");
        for (HeavyBox box : array2) {
            System.out.println("  " + box);
        }
        
        System.out.println("\n--- Способ 3: Ручное копирование с помощью цикла ---");
        HeavyBox[] array3 = new HeavyBox[boxes.size()];
        for (int i = 0; i < boxes.size(); i++) {
            array3[i] = boxes.get(i);
        }
        System.out.println("Массив получен, длина: " + array3.length);
        System.out.println("Элементы массива:");
        for (HeavyBox box : array3) {
            System.out.println("  " + box);
        }
        
        System.out.println("\n=== 5. УДАЛЕНИЕ ВСЕХ ЯЩИКОВ ===");
        System.out.println("Размер до удаления: " + boxes.size());
        
        boxes.clear();
        System.out.println("Размер после clear(): " + boxes.size());
        
        System.out.println("Список пуст? " + boxes.isEmpty());
    }
    
    public static void printBoxes(List<HeavyBox> boxes) {
        if (boxes.isEmpty()) {
            System.out.println("Список ящиков пуст");
            return;
        }
        
        System.out.println("Содержимое списка (" + boxes.size() + " ящиков):");
        for (HeavyBox box : boxes) {
            System.out.println("  " + box);
        }
    }
}

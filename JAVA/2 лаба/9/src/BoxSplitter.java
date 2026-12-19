import java.util.ArrayList;
import java.util.List;
//12
public class BoxSplitter {
    
    public static void main(String[] args) {
        List<HeavyBox> allBoxes = new ArrayList<>();
        
        allBoxes.add(new HeavyBox(150, "Коробка №1"));
        allBoxes.add(new HeavyBox(320, "Коробка №2"));
        allBoxes.add(new HeavyBox(280, "Коробка №3"));
        allBoxes.add(new HeavyBox(450, "Коробка №4"));
        allBoxes.add(new HeavyBox(120, "Коробка №5"));
        allBoxes.add(new HeavyBox(500, "Коробка №6"));
        allBoxes.add(new HeavyBox(90, "Коробка №7"));
        allBoxes.add(new HeavyBox(350, "Коробка №8"));
        allBoxes.add(new HeavyBox(200, "Коробка №9"));
        allBoxes.add(new HeavyBox(600, "Коробка №10"));
        
        System.out.println("ИСХОДНАЯ КОЛЛЕКЦИЯ (все коробки):");
        printBoxes(allBoxes, "  ");
        
        List<HeavyBox> lightBoxes = new ArrayList<>();
        List<HeavyBox> heavyBoxes = new ArrayList<>();
        
        splitByWeight(allBoxes, lightBoxes, heavyBoxes, 300);
        
        System.out.println("РЕЗУЛЬТАТ РАЗДЕЛЕНИЯ (порог 300 гр):");
        
        System.out.println("\n--- ЛЕГКИЕ КОРОБКИ (вес <= 300 гр) ---");
        printBoxes(lightBoxes, "  ");
        
        System.out.println("\n--- ТЯЖЕЛЫЕ КОРОБКИ (вес > 300 гр) ---");
        printBoxes(heavyBoxes, "  ");
        
        System.out.println("СТАТИСТИКА:");
        System.out.println("Всего коробок: " + allBoxes.size());
        System.out.println("Легких коробок (<=300 гр): " + lightBoxes.size());
        System.out.println("Тяжелых коробок (>300 гр): " + heavyBoxes.size());
    }
    
    public static void splitByWeight(List<HeavyBox> source, 
                                     List<HeavyBox> light, 
                                     List<HeavyBox> heavy, 
                                     int threshold) {
        
        // Перебираем элементы исходной коллекции
        for (HeavyBox box : source) {
            if (box.getWeight() > threshold) {
                heavy.add(box);  // тяжелые коробки
            } else {
                light.add(box);  // легкие коробки
            }
        }
    }
    
    // Вспомогательный метод для печати коллекции
    public static void printBoxes(List<HeavyBox> boxes, String indent) {
        if (boxes.isEmpty()) {
            System.out.println(indent + "(пусто)");
            return;
        }
        
        for (HeavyBox box : boxes) {
            System.out.println(indent + box);
        }
        System.out.println(indent + "Всего: " + boxes.size() + " шт.");
    }
}

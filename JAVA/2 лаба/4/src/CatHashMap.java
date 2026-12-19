import java.util.HashMap;
import java.util.Map;

public class CatHashMap {
    
    public static void main(String[] args) {
        HashMap<String, Cat> catMap = new HashMap<>();
        
        catMap.put("Барсик", new Cat("Барсик"));
        catMap.put("Мурка", new Cat("Мурка"));
        catMap.put("Васька", new Cat("Васька"));
        catMap.put("Рыжик", new Cat("Рыжик"));
        catMap.put("Снежок", new Cat("Снежок"));
        catMap.put("Пушок", new Cat("Пушок"));
        catMap.put("Матроскин", new Cat("Матроскин"));
        catMap.put("Леопольд", new Cat("Леопольд"));
        catMap.put("Гарфилд", new Cat("Гарфилд"));
        catMap.put("Симба", new Cat("Симба"));

        System.out.println("Содержимое коллекции HashMap<String, Cat>:");
        
        for (Map.Entry<String, Cat> entry : catMap.entrySet()) {
            System.out.println("Ключ: " + entry.getKey() + "  Значение: " + entry.getValue());
        }
    }
}
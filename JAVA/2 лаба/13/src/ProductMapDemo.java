import java.util.HashMap;
import java.util.Map;

public class ProductMapDemo {
    
    public static void main(String[] args) {
        Map<String, Product> productMap = new HashMap<>();
        
        productMap.put("Плюшевый мишка", new Product("Плюшевый мишка", 1500.0, "Мягкие игрушки", 3));
        productMap.put("Конструктор LEGO", new Product("Конструктор LEGO", 3500.0, "Конструкторы", 6));
        productMap.put("Радиоуправляемая машина", new Product("Радиоуправляемая машина", 2800.0, "Электронные игрушки", 8));
        productMap.put("Кукла Барби", new Product("Кукла Барби", 2200.0, "Куклы", 5));
        productMap.put("Настольная игра 'Монополия'", new Product("Настольная игра 'Монополия'", 1800.0, "Настольные игры", 10));
        productMap.put("Мяч футбольный", new Product("Мяч футбольный", 900.0, "Спортивные товары", 5));
        productMap.put("Пазл 'Космос'", new Product("Пазл 'Космос'", 650.0, "Пазлы", 7));
        productMap.put("Железная дорога", new Product("Железная дорога", 4200.0, "Электронные игрушки", 4));
        productMap.put("Плюшевый зайка", new Product("Плюшевый зайка", 1300.0, "Мягкие игрушки", 2));
        productMap.put("Детский планшет", new Product("Детский планшет", 2900.0, "Электронные игрушки", 5));
        
        System.out.println("РАБОТА С HashMap<Product>");
        
        printEntrySet(productMap);
        System.out.println();
        
        printKeySet(productMap);
        System.out.println();
        
        printValues(productMap);
    }
    
    public static void printEntrySet(Map<String, Product> map) {
        System.out.println("--- ПЕРЕБОР ПО entrySet() (пары ключ-значение) ---");
        System.out.println("Всего игрушек: " + map.size());
        System.out.println();
        
        int count = 1;
        for (Map.Entry<String, Product> entry : map.entrySet()) {
            System.out.println("Запись #" + count++);
            System.out.println("  Ключ (имя): " + entry.getKey());
            System.out.println("  Значение (объект): " + entry.getValue());
            System.out.println();
        }
    }
    
    public static void printKeySet(Map<String, Product> map) {
        System.out.println("--- ПЕРЕБОР ПО keySet() (только имена игрушек) ---");
        System.out.println("Всего игрушек: " + map.size());
        System.out.println();
        
        int count = 1;
        for (String key : map.keySet()) {
            System.out.println(count++ + ". " + key);
        }
        
        System.out.println("\nАльтернативный вывод с forEach:");
        map.keySet().forEach(key -> System.out.println("  - " + key));
    }
    
    public static void printValues(Map<String, Product> map) {
        System.out.println("--- ПЕРЕБОР ПО values() (только объекты Product) ---");
        System.out.println("Всего игрушек: " + map.size());
        System.out.println();
        
        int count = 1;
        for (Product product : map.values()) {
            System.out.println("Игрушка #" + count++);
            System.out.println("  " + product);
            
            // Детальный вывод полей объекта
            System.out.println("    Название: " + product.getName());
            System.out.println("    Цена: " + product.getPrice() + " руб.");
            System.out.println("    Категория: " + product.getCategory());
            System.out.println("    Возрастное ограничение: " + product.getAgeRating() + "+");
            System.out.println();
        }
    }
}
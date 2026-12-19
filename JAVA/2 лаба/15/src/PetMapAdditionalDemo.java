import java.util.*;
class PetMapAdditionalDemo {
    
    public static void main(String[] args) {
        Map<String, Pet> pets = new LinkedHashMap<>(); // сохраняет порядок вставки
        
        // Добавляем животных
        pets.put("Рыжик", new Cat("Рыжик", 2, "рыжий", true));
        pets.put("Тузик", new Dog("Тузик", 3, "серый", "такса"));
        pets.put("Попугай", new Parrot("Попугай", 1, "разноцветный", true));
        
        // Различные способы получения ключей
        System.out.println("=== РАЗЛИЧНЫЕ СПОСОБЫ ПОЛУЧЕНИЯ КЛЮЧЕЙ ===\n");
        
        // 1. Обычный keySet()
        System.out.println("1. keySet():");
        Set<String> keys = pets.keySet();
        System.out.println("   Набор ключей: " + keys);
        
        // 2. Преобразование в массив
        System.out.println("\n2. Массив ключей:");
        String[] keyArray = pets.keySet().toArray(new String[0]);
        System.out.println("   " + Arrays.toString(keyArray));
        
        // 3. С сортировкой
        System.out.println("\n3. Отсортированные ключи:");
        pets.keySet().stream()
                .sorted()
                .forEach(key -> System.out.println("   - " + key));
        
        // 4. С фильтрацией
        System.out.println("\n4. Ключи, начинающиеся на 'Р':");
        pets.keySet().stream()
                .filter(key -> key.startsWith("Р"))
                .forEach(key -> System.out.println("   - " + key));
        
        // 5. Вызов метода printAllKeys из основного класса
        System.out.println("\n=== ВЫЗОВ МЕТОДА printAllKeys() ===");
        PetMapDemo.printAllKeys(pets);
    }
}


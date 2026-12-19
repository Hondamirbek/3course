import java.util.*;
public class PetMapDemo {
    
    public static void main(String[] args) {
        // Создаем отображение: имя животного -> объект Pet
        Map<String, Pet> petMap = new HashMap<>();
        
        // Добавляем разных животных
        addPets(petMap);
        
        System.out.println("==========================================");
        System.out.println("ДОМАШНИЕ ЖИВОТНЫЕ");
        System.out.println("==========================================");
        
        // Выводим всех животных
        printAllPets(petMap);
        
        // Выводим все ключи (имена животных) - ТРЕБУЕМЫЙ МЕТОД
        printAllKeys(petMap);
        
        // Дополнительно: демонстрация работы с животными
        System.out.println("\n==========================================");
        System.out.println("ДЕМОНСТРАЦИЯ РАБОТЫ С ЖИВОТНЫМИ");
        System.out.println("==========================================");
        demonstratePetActions(petMap);
    }
    
    /**
     * Метод для добавления животных в отображение
     */
    public static void addPets(Map<String, Pet> petMap) {
        // Добавляем кошек
        petMap.put("Барсик", new Cat("Барсик", 3, "рыжий", true));
        petMap.put("Мурка", new Cat("Мурка", 5, "серая", true));
        petMap.put("Васька", new Cat("Васька", 2, "черный", false));
        
        // Добавляем собак
        petMap.put("Рекс", new Dog("Рекс", 4, "коричневый", "овчарка"));
        petMap.put("Шарик", new Dog("Шарик", 6, "белый", "двортерьер"));
        petMap.put("Бобик", new Dog("Бобик", 1, "рыжий", "такса"));
        
        // Добавляем попугаев
        petMap.put("Кеша", new Parrot("Кеша", 2, "зеленый", true));
        petMap.put("Гоша", new Parrot("Гоша", 3, "синий", true));
        petMap.put("Петруша", new Parrot("Петруша", 1, "желтый", false));
        
        // Добавляем еще одного кота для разнообразия
        petMap.put("Снежок", new Cat("Снежок", 1, "белый", true));
    }
    
    /**
     * Метод для вывода всех ключей (имен животных) на консоль
     * @param petMap отображение с животными
     */
    public static void printAllKeys(Map<String, Pet> petMap) {
        System.out.println("\n--- ВСЕ КЛЮЧИ (ИМЕНА ЖИВОТНЫХ) ---");
        System.out.println("Всего животных: " + petMap.size());
        System.out.println();
        
        // Способ 1: через keySet() и цикл for-each
        System.out.println("Способ 1 (for-each):");
        int count = 1;
        for (String key : petMap.keySet()) {
            System.out.println("  " + count++ + ". " + key);
        }
        
        // Способ 2: через forEach с лямбдой
        System.out.println("\nСпособ 2 (forEach с лямбдой):");
        petMap.keySet().forEach(key -> System.out.println("  - " + key));
        
        // Способ 3: с сортировкой по алфавиту
        System.out.println("\nСпособ 3 (в алфавитном порядке):");
        petMap.keySet().stream()
                .sorted()
                .forEach(key -> System.out.println("  * " + key));
        
        // Статистика по типам животных
        System.out.println("\nСтатистика:");
        long cats = petMap.values().stream().filter(p -> p instanceof Cat).count();
        long dogs = petMap.values().stream().filter(p -> p instanceof Dog).count();
        long parrots = petMap.values().stream().filter(p -> p instanceof Parrot).count();
        
        System.out.println("  Кошки: " + cats);
        System.out.println("  Собаки: " + dogs);
        System.out.println("  Попугаи: " + parrots);
    }
    
    /**
     * Метод для вывода всех животных с деталями
     */
    public static void printAllPets(Map<String, Pet> petMap) {
        System.out.println("--- ВСЕ ЖИВОТНЫЕ (ключ -> значение) ---");
        System.out.println();
        
        // Группируем по типам для наглядности
        Map<String, List<Map.Entry<String, Pet>>> byType = new TreeMap<>();
        
        for (Map.Entry<String, Pet> entry : petMap.entrySet()) {
            String type = entry.getValue().getClass().getSimpleName();
            byType.computeIfAbsent(type, k -> new ArrayList<>()).add(entry);
        }
        
        // Выводим сгруппированные данные
        for (Map.Entry<String, List<Map.Entry<String, Pet>>> typeEntry : byType.entrySet()) {
            System.out.println("--- " + typeEntry.getKey() + " ---");
            for (Map.Entry<String, Pet> petEntry : typeEntry.getValue()) {
                System.out.println("  " + petEntry.getKey() + " -> " + petEntry.getValue());
            }
            System.out.println();
        }
    }
    
    /**
     * Метод для демонстрации работы с животными
     */
    public static void demonstratePetActions(Map<String, Pet> petMap) {
        // Получаем животных по имени
        System.out.println("Достаем животных по имени:");
        
        Pet barsik = petMap.get("Барсик");
        if (barsik != null && barsik instanceof Cat) {
            Cat cat = (Cat) barsik;
            System.out.println("  Найден кот: " + cat.getName());
            System.out.println("  Он говорит: " + cat.makeSound());
            cat.purr();
        }
        
        Pet rex = petMap.get("Рекс");
        if (rex != null && rex instanceof Dog) {
            Dog dog = (Dog) rex;
            System.out.println("\n  Найдена собака: " + dog.getName() + " (порода: " + dog.getBreed() + ")");
            System.out.println("  Она говорит: " + dog.makeSound());
            dog.wagTail();
        }
        
        Pet kesha = petMap.get("Кеша");
        if (kesha != null && kesha instanceof Parrot) {
            Parrot parrot = (Parrot) kesha;
            System.out.println("\n  Найден попугай: " + parrot.getName());
            System.out.println("  Он говорит: " + parrot.makeSound());
            parrot.repeat("Попка дурак!");
        }
    }
}
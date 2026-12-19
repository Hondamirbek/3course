import java.util.*;

public class SetOperations {
    
    @SafeVarargs
    public static <T> Set<T> union(Set<? extends T>... sets) {
        Set<T> result = new HashSet<>();
        
        for (Set<? extends T> set : sets) {
            result.addAll(set);
        }
        
        return result;
    }

    @SafeVarargs
    public static <T> Set<T> intersect(Set<? extends T>... sets) {
        if (sets.length == 0) {
            return new HashSet<>();
        }
        Set<T> result = new HashSet<>(sets[0]);
        
        for (int i = 1; i < sets.length; i++) {
            result.retainAll(sets[i]);
        }
        
        return result;
    }
    
    public static void main(String[] args) {
        Set<Integer> set1 = new HashSet<>(Arrays.asList(1, 2, 3, 4, 5));
        Set<Integer> set2 = new HashSet<>(Arrays.asList(4, 5, 6, 7, 8));
        Set<Integer> set3 = new HashSet<>(Arrays.asList(5, 6, 9, 10));
        
        Set<String> setA = new HashSet<>(Arrays.asList("A", "B", "C", "D"));
        Set<String> setB = new HashSet<>(Arrays.asList("C", "D", "E", "F"));
        Set<String> setC = new HashSet<>(Arrays.asList("D", "E", "G", "H"));
        
        System.out.println("ТЕСТИРОВАНИЕ МЕТОДОВ UNION И INTERSECT");        
        System.out.println("ТЕСТ 1: Объединение двух множеств чисел");
        System.out.println("set1: " + set1);
        System.out.println("set2: " + set2);
        System.out.println("union(set1, set2): " + union(set1, set2));
        System.out.println();
        
        System.out.println("ТЕСТ 2: Пересечение двух множеств чисел");
        System.out.println("set1: " + set1);
        System.out.println("set2: " + set2);
        System.out.println("intersect(set1, set2): " + intersect(set1, set2));
        System.out.println();
        
        System.out.println("ТЕСТ 3: Объединение трех множеств чисел");
        System.out.println("set1: " + set1);
        System.out.println("set2: " + set2);
        System.out.println("set3: " + set3);
        System.out.println("union(set1, set2, set3): " + union(set1, set2, set3));
        System.out.println();
        
        System.out.println("ТЕСТ 4: Пересечение трех множеств чисел");
        System.out.println("set1: " + set1);
        System.out.println("set2: " + set2);
        System.out.println("set3: " + set3);
        System.out.println("intersect(set1, set2, set3): " + intersect(set1, set2, set3));
        System.out.println();
        
        System.out.println("ТЕСТ 5: Объединение двух множеств строк");
        System.out.println("setA: " + setA);
        System.out.println("setB: " + setB);
        System.out.println("union(setA, setB): " + union(setA, setB));
        System.out.println();
        
        System.out.println("ТЕСТ 6: Пересечение двух множеств строк");
        System.out.println("setA: " + setA);
        System.out.println("setB: " + setB);
        System.out.println("intersect(setA, setB): " + intersect(setA, setB));
        System.out.println();
        
        System.out.println("ТЕСТ 7: Пересечение трех множеств строк");
        System.out.println("setA: " + setA);
        System.out.println("setB: " + setB);
        System.out.println("setC: " + setC);
        System.out.println("intersect(setA, setB, setC): " + intersect(setA, setB, setC));
        System.out.println();
        
        System.out.println("ТЕСТ 8: Работа с пустыми множествами");
        Set<Integer> emptySet = new HashSet<>();
        System.out.println("set1: " + set1);
        System.out.println("emptySet: " + emptySet);
        System.out.println("union(set1, emptySet): " + union(set1, emptySet));
        System.out.println("intersect(set1, emptySet): " + intersect(set1, emptySet));
        System.out.println();
        
        System.out.println("ТЕСТ 9: Работа с одним множеством");
        System.out.println("set1: " + set1);
        System.out.println("union(set1): " + union(set1));
        System.out.println("intersect(set1): " + intersect(set1));
        System.out.println();
        
        System.out.println("ТЕСТ 10: Работа без аргументов");
        System.out.println("union(): " + union());
        System.out.println("intersect(): " + intersect());
    }
}
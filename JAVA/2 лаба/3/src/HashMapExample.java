import java.util.HashMap;
import java.util.Map;
import java.util.HashSet;

public class HashMapExample {
    public static void main(String[] args) {
        // HashMap<Fruit, String> map = new HashMap<>();
        // map.put(new Fruit("арбуз",1), "ягода");
        // map.put(new Fruit("банан",2), "трава");
        // map.put(new Fruit("вишня",2), "ягода");
        // map.put(new Fruit("вишня",5), "Овощи");
        // map.put(new Fruit("вишня",5), "Овощи2");
        // for (Map.Entry<Fruit, String> entry : map.entrySet()) {
        //     System.out.println(entry.getKey() + " - " + entry.getValue());
        // }

        HashSet<Fruit> set = new HashSet<>();
        set.add(new Fruit("арбуз3",4));
        set.add(new Fruit("арбуз3",4));
        set.add(new Fruit("арбуз1",4));


        HashSet<Fruit> set1 = new HashSet<>();
        set1.add(new Fruit("арбуз5",5));
        set1.add(new Fruit("арбуз6",6));
        set1.add(new Fruit("арбуз1",4));

        set.addAll(set1);
        //set.retainAll(set1);
        //set.removeAll(set1);

        for (Fruit f : set) {
            System.out.println(f);
        }
    }
}

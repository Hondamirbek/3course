import java.util.ArrayList;
import java.util.Collections;
import java.util.Comparator;
import java.util.List;
import java.util.function.Function;

public class App {

    public static <T, R, V> Function<T, V> composeFunctions(
            Function<T, R> f,
            Function<R, V> g) {
        
        return x -> g.apply(f.apply(x));
    }

    public static void main(String[] args) {

         Function<Integer, Integer> f = x -> x + 20;
         Function<Integer, Integer> g = x -> x * 30;

         Function<Integer, Integer> result = composeFunctions(f, g);
         Function<Integer, Integer> result1 = f.andThen(g);
         Function<Integer, Integer> result2 = f.compose(g);
        
         System.out.println(result.apply(5));
         System.out.println(result1.apply(5));
         System.out.println(result2.apply(5));
 //_______________________________________________

         Function<HeavyBox, Integer> G = weight -> weight.getWeight() + 100;
         Function<Integer, Integer> Y = weight -> weight * 10;

         Function<HeavyBox, Integer> result3 = G.andThen(Y);

         System.out.println(result3.apply(new HeavyBox(null, 50)));
//_________________________________________________

        List<HeavyBox> boxes = new ArrayList<>();
        boxes.add(new HeavyBox("Box1", 250));
        boxes.add(new HeavyBox("Box2", 400));
        boxes.add(new HeavyBox("Box3", 150));
        boxes.add(new HeavyBox("Box4", 350));
        boxes.add(new HeavyBox("Box5", 1000));

        Function<HeavyBox, List<HeavyBox>> resultt = (box) -> {
            boxes.add(box);
            return boxes;
        };
        Function<List<HeavyBox>, HeavyBox> res = list -> {
            return Collections.max(list, Comparator.comparing(HeavyBox::getWeight));
        };
        Function<HeavyBox, HeavyBox> ress = resultt.andThen(res);

        HeavyBox maxbox = ress.apply(new HeavyBox("Box6", 100));
        System.out.println(maxbox);
        System.out.println(boxes.get(4)); 

        List<HeavyBox> heavyBoxes = new ArrayList<>();

        boxes.forEach(box -> {
            if (box.getWeight() > 300) {
                heavyBoxes.add(box); 
            }
        });

        System.out.println("Все коробки: " + boxes);
        System.out.println("Тяжелые коробки (>300g): " + heavyBoxes);
    }
}
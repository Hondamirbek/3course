public class App {
    public static <T> void printItems(T[] a) {
        for (T item : a) {
            System.out.println(item);
        }
    }
    public static void main(String[] args) throws Exception {

    ArrToys<Integer> arrInt = new ArrToys<>(new Integer[]{1, 2, 3, 4});
    ArrToys<Toys> toysAr = new ArrToys<>(new Toys[]{new Toys("Мишка1", 1), new Toys("Мишка2", 2)});
    ArrToys<String> arrStr = new ArrToys<>(new String[]{"Hello", "World","!!!"});
    
    App.printItems(arrInt.getA());
    App.printItems(arrStr.getA());
    App.printItems(toysAr.getA());

    }
}
     
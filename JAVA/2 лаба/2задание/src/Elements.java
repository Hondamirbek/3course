public class Elements {
    public static <T> void printElements(T[] array){
        for (T elemenT : array) {
            System.out.println(elemenT);
        }
    }
    public static void main(String[] args) throws Exception {

        String[] arr1 = {"Cat", "Dog", "Mouse"};
        Integer[] arr2 = {1,2,3};

        printElements(arr1);
        printElements(arr2);

    }
}

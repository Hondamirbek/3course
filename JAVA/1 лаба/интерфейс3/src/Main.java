public class Main {

    public static void main(String[] args) {
        
        Season favorite = Season.SUMMER;

        System.out.println("Любимая время года" + favorite);
        System.out.println("Средняя температура" + favorite.getAverageTemp());
        System.out.println("Описание" + favorite.getDescription());

        favorite.setAverageTemp(25);
        System.out.println("Средняя температура после изменения: " + favorite.getAverageTemp());

        printLove(favorite);
        System.out.println();

        for (Season s : Season.values()) {
            System.out.println("Время года: " + s);
            System.out.println("Средняя температура: " + s.getAverageTemp());
            System.out.println("Описание: " + s.getDescription());
        }
    }

    public static void printLove(Season season) {
        switch (season) {
            case WINTER:
                System.out.println("Я люблю зиму");
                break;
            case SPRING:
                System.out.println("Я люблю весну");
                break;
            case SUMMER:
                System.out.println("Я люблю лето");
                break;
            case AUTUMN:
                System.out.println("Я люблю осень");
                break;
        }
    }
}

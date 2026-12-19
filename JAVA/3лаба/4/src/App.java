import java.util.*;

public class App {

    private static Scanner sc = new Scanner(System.in);

    public static void main(String[] args) {

        AuthService auth = new AuthService();
        ProductService productService = new ProductService();
        CartService cartService = new CartService();
        OrderService orderService = new OrderService();

        System.out.print("Логин: ");
        String login = sc.next();

        System.out.print("Пароль: ");
        String pass = sc.next();

        if (!auth.login(login, pass)) {
            System.out.println("Ошибка входа");
            return;
        }

        while (true) {
            System.out.println("\n1. Каталог");
            System.out.println("2. Сортировка");
            System.out.println("3. В корзину");
            System.out.println("4. Корзина");
            System.out.println("5. Заказать");
            System.out.println("0. Выход");

            int choice = sc.nextInt();

            switch (choice) {

                case 1 -> productService.showAll();

                case 2 -> {
                    System.out.println("1. Имя");
                    System.out.println("2. Цена");
                    System.out.println("3. Рейтинг");

                    int type = sc.nextInt();

                    System.out.println("Обратный порядок? 1-да");
                    boolean rev = sc.nextInt() == 1;

                    Comparator<Product> comp = switch (type) {
                        case 1 -> ProductService.BY_NAME;
                        case 2 -> ProductService.BY_PRICE;
                        case 3 -> ProductService.BY_RATING;
                        default -> null;
                    };

                    if (rev) comp = comp.reversed();

                    productService.sort(comp);
                    productService.showAll();
                }

                case 3 -> {
                    productService.showAll();

                    System.out.print("Выбери индекс: ");
                    int i = sc.nextInt();

                    List<Product> list = productService.getProducts();

                    if (i < 0 || i >= list.size()) break;

                    Product p = list.get(i);

                    System.out.print("Количество: ");
                    int amount = sc.nextInt();

                    if (p.getQuantity() < amount) {
                        System.out.println("Недостаточно товара!");
                        break;
                    }

                    p.decreaseQuantity(amount);
                    cartService.add(p, amount);
                }

                case 4 -> cartService.show();

                case 5 -> orderService.makeOrder(cartService.getCart());

                case 0 -> { return; }
            }
        }
    }
}